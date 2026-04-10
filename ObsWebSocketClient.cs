using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace ObsHelper
{
    public enum ObsConnectionState { Disconnected, Connecting, Connected }

    /// <summary>
    /// Cliente ligero para OBS WebSocket v5 (OBS 28+).
    /// Soporta iniciar/detener grabación y notificaciones de estado en tiempo real.
    /// </summary>
    public class ObsWebSocketClient : IDisposable
    {
        private ClientWebSocket _ws;
        private CancellationTokenSource _cts;
        private Task _receiveTask;
        private readonly Dictionary<string, TaskCompletionSource<JObject>> _pending
            = new Dictionary<string, TaskCompletionSource<JObject>>();
        private readonly SynchronizationContext _syncCtx;
        private bool _disposed;

        public ObsConnectionState State       { get; private set; } = ObsConnectionState.Disconnected;
        public bool               IsRecording { get; private set; }

        /// <summary>Disparado en el hilo UI cuando cambia el estado de conexión.</summary>
        public event EventHandler<ObsConnectionState> ConnectionStateChanged;
        /// <summary>Disparado en el hilo UI cuando OBS inicia o detiene la grabación.</summary>
        public event EventHandler<bool>               RecordingStateChanged;
        /// <summary>Disparado en el hilo UI cuando ocurre un error inesperado.</summary>
        public event EventHandler<string>             ErrorOccurred;

        public ObsWebSocketClient()
        {
            // Capturar el SynchronizationContext de WinForms para despachar eventos en el hilo UI
            _syncCtx = SynchronizationContext.Current;
        }

        // ─────────────────────────────────────────────────────────────────────
        // API pública
        // ─────────────────────────────────────────────────────────────────────

        public async Task ConnectAsync(string host, int port, string password)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(ObsWebSocketClient));
            if (State != ObsConnectionState.Disconnected)
                throw new InvalidOperationException("Ya está conectado o conectando.");

            SetState(ObsConnectionState.Connecting);

            _cts = new CancellationTokenSource();
            _ws  = new ClientWebSocket();

            await _ws.ConnectAsync(new Uri("ws://" + host + ":" + port), _cts.Token);

            // Paso 1: Recibir Hello (op=0)
            var hello     = await ReceiveMessageAsync(_cts.Token);
            var helloData = hello?["d"] as JObject;

            // Paso 2: Calcular autenticación si es necesaria
            string authString = null;
            if (helloData?["authentication"] != null)
            {
                if (string.IsNullOrEmpty(password))
                    throw new Exception("OBS requiere contraseña pero no se proporcionó ninguna.");

                string salt      = helloData["authentication"]["salt"].Value<string>();
                string challenge = helloData["authentication"]["challenge"].Value<string>();
                authString = ComputeAuth(password, salt, challenge);
            }

            // Paso 3: Enviar Identify (op=1)
            var identifyPayload = new JObject
            {
                ["rpcVersion"]         = 1,
                ["eventSubscriptions"] = 65  // General(1) | Outputs(64) — para RecordStateChanged
            };
            if (authString != null) identifyPayload["authentication"] = authString;

            await SendRawAsync(
                new JObject { ["op"] = 1, ["d"] = identifyPayload }.ToString(),
                _cts.Token);

            // Paso 4: Esperar Identified (op=2)
            var identified = await ReceiveMessageAsync(_cts.Token);
            if (identified?["op"]?.Value<int>() != 2)
                throw new Exception("Handshake fallido. Verifica la contraseña de OBS WebSocket.");

            SetState(ObsConnectionState.Connected);

            // Iniciar bucle de recepción en background
            _receiveTask = Task.Run(() => ReceiveLoopAsync(_cts.Token));

            // Consultar estado actual de grabación
            await RefreshRecordingStateAsync();
        }

        public async Task DisconnectAsync()
        {
            if (State == ObsConnectionState.Disconnected) return;

            _cts?.Cancel();

            if (_ws?.State == WebSocketState.Open)
            {
                try
                {
                    using (var t = new CancellationTokenSource(2000))
                        await _ws.CloseAsync(WebSocketCloseStatus.NormalClosure, string.Empty, t.Token);
                }
                catch { }
            }

            if (_receiveTask != null)
            {
                try { await _receiveTask; } catch { }
                _receiveTask = null;
            }

            _ws?.Dispose();
            _ws = null;

            // El finally del receive loop puede haberlo seteado ya; solo forzar si no
            if (State != ObsConnectionState.Disconnected)
                SetState(ObsConnectionState.Disconnected);
        }

        public Task StartRecordingAsync() => SendRequestAsync("StartRecord");
        public Task StopRecordingAsync()  => SendRequestAsync("StopRecord");

        public async Task RefreshRecordingStateAsync()
        {
            var resp = await SendRequestAsync("GetRecordStatus");
            bool active = resp?["outputActive"]?.Value<bool>() ?? false;
            IsRecording = active;
            RaiseEvent(RecordingStateChanged, IsRecording);
        }

        // ─────────────────────────────────────────────────────────────────────
        // Internos
        // ─────────────────────────────────────────────────────────────────────

        private async Task<JObject> SendRequestAsync(string requestType)
        {
            if (_ws?.State != WebSocketState.Open)
                throw new InvalidOperationException("No hay conexión activa con OBS.");

            string id  = Guid.NewGuid().ToString("N");
            var    tcs = new TaskCompletionSource<JObject>();
            lock (_pending) _pending[id] = tcs;

            await SendRawAsync(new JObject
            {
                ["op"] = 6,
                ["d"]  = new JObject { ["requestType"] = requestType, ["requestId"] = id }
            }.ToString(), _cts.Token);

            // Esperar respuesta con timeout de 5 segundos
            var timeout = Task.Delay(5000);
            if (await Task.WhenAny(tcs.Task, timeout) == timeout)
            {
                lock (_pending) _pending.Remove(id);
                throw new TimeoutException("OBS no respondió a tiempo.");
            }

            return await tcs.Task;
        }

        private async Task ReceiveLoopAsync(CancellationToken ct)
        {
            try
            {
                while (!ct.IsCancellationRequested && _ws?.State == WebSocketState.Open)
                {
                    var msg = await ReceiveMessageAsync(ct);
                    if (msg == null) break;
                    HandleMessage(msg);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                RaiseEvent(ErrorOccurred, "Conexión perdida: " + ex.Message);
            }
            finally
            {
                lock (_pending)
                {
                    foreach (var kv in _pending) kv.Value.TrySetCanceled();
                    _pending.Clear();
                }
                if (State == ObsConnectionState.Connected)
                    SetState(ObsConnectionState.Disconnected);
            }
        }

        private void HandleMessage(JObject msg)
        {
            int op = msg["op"]?.Value<int>() ?? -1;
            switch (op)
            {
                case 7: // RequestResponse
                {
                    string reqId = msg["d"]?["requestId"]?.Value<string>();
                    if (reqId == null) break;

                    TaskCompletionSource<JObject> tcs;
                    lock (_pending)
                    {
                        if (!_pending.TryGetValue(reqId, out tcs)) break;
                        _pending.Remove(reqId);
                    }
                    tcs.TrySetResult(msg["d"]?["responseData"] as JObject ?? new JObject());
                    break;
                }
                case 5: // Event
                {
                    if (msg["d"]?["eventType"]?.Value<string>() == "RecordStateChanged")
                    {
                        bool active = msg["d"]?["eventData"]?["outputActive"]?.Value<bool>() ?? false;
                        IsRecording = active;
                        RaiseEvent(RecordingStateChanged, IsRecording);
                    }
                    break;
                }
            }
        }

        private async Task<JObject> ReceiveMessageAsync(CancellationToken ct)
        {
            var buffer = new byte[65536];
            var sb     = new StringBuilder();
            WebSocketReceiveResult result;
            do
            {
                result = await _ws.ReceiveAsync(new ArraySegment<byte>(buffer), ct);
                if (result.MessageType == WebSocketMessageType.Close) return null;
                sb.Append(Encoding.UTF8.GetString(buffer, 0, result.Count));
            } while (!result.EndOfMessage);

            return JObject.Parse(sb.ToString());
        }

        private Task SendRawAsync(string text, CancellationToken ct)
        {
            var bytes = Encoding.UTF8.GetBytes(text);
            return _ws.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, ct);
        }

        private void SetState(ObsConnectionState state)
        {
            State = state;
            RaiseEvent(ConnectionStateChanged, state);
        }

        private void RaiseEvent<T>(EventHandler<T> handler, T arg)
        {
            if (handler == null) return;
            if (_syncCtx != null)
                _syncCtx.Post(_ => handler(this, arg), null);
            else
                handler(this, arg);
        }

        private static string ComputeAuth(string password, string salt, string challenge)
        {
            using (var sha = SHA256.Create())
            {
                // secret = base64( SHA256(password + salt) )
                byte[] s1     = sha.ComputeHash(Encoding.UTF8.GetBytes(password + salt));
                string secret = Convert.ToBase64String(s1);
                // auth   = base64( SHA256(secret + challenge) )
                byte[] s2     = sha.ComputeHash(Encoding.UTF8.GetBytes(secret + challenge));
                return Convert.ToBase64String(s2);
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _cts?.Cancel();
            _ws?.Dispose();
        }
    }
}
