using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ObsHelper
{
    /// <summary>
    /// Servidor HTTP ligero basado en TcpListener.
    /// No necesita privilegios de administrador (a diferencia de HttpListener con http://+).
    /// </summary>
    internal sealed class WebServer : IDisposable
    {
        public readonly int Port;

        private TcpListener            _listener;
        private CancellationTokenSource _cts;

        private readonly Func<string>  _getStatusJson;
        private readonly Func<Task>    _startRecording;
        private readonly Func<Task>    _stopRecording;
        private readonly Func<Task>    _connectObs;
        private readonly Func<Task>    _disconnectObs;

        public bool IsRunning => _listener != null && _cts != null && !_cts.IsCancellationRequested;

        public WebServer(int port,
                         Func<string> getStatusJson,
                         Func<Task>   startRecording,
                         Func<Task>   stopRecording,
                         Func<Task>   connectObs,
                         Func<Task>   disconnectObs)
        {
            Port            = port;
            _getStatusJson  = getStatusJson;
            _startRecording = startRecording;
            _stopRecording  = stopRecording;
            _connectObs     = connectObs;
            _disconnectObs  = disconnectObs;
        }

        // ── Ciclo de vida ─────────────────────────────────────────────────────

        public void Start()
        {
            _cts      = new CancellationTokenSource();
            _listener = new TcpListener(IPAddress.Any, Port);
            _listener.Start();
            Task.Run(() => AcceptLoopAsync(_cts.Token));
        }

        public void Stop()
        {
            _cts?.Cancel();
            try { _listener?.Stop(); } catch { }
            _listener = null;
        }

        // ── Bucle de aceptación ───────────────────────────────────────────────

        private async Task AcceptLoopAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    TcpClient client = await _listener.AcceptTcpClientAsync();
                    // Procesar cada conexión en background sin bloquear el bucle
                    _ = Task.Run(() => HandleClientAsync(client, ct), ct);
                }
                catch (ObjectDisposedException) { break; }
                catch (SocketException)         { break; }
                catch { /* ignorar errores transitorios */ }
            }
        }

        // ── Procesado de petición ─────────────────────────────────────────────

        private async Task HandleClientAsync(TcpClient client, CancellationToken ct)
        {
            using (client)
            {
                client.ReceiveTimeout = 5000;
                NetworkStream stream = client.GetStream();

                try
                {
                    // Leer cabeceras HTTP hasta \r\n\r\n
                    string raw = await ReadHeadersAsync(stream, ct);
                    if (string.IsNullOrEmpty(raw)) return;

                    // Parsear primera línea: "METHOD /path HTTP/1.1"
                    string firstLine = raw.Split('\n')[0].Trim();
                    string[] parts   = firstLine.Split(' ');
                    if (parts.Length < 2) return;

                    string method = parts[0].ToUpperInvariant();
                    string path   = parts[1].Split('?')[0].TrimEnd('/').ToLowerInvariant();
                    if (path == "") path = "/";

                    // Preflight CORS
                    if (method == "OPTIONS")
                    {
                        await WriteResponseAsync(stream, 204, "", "", ct);
                        return;
                    }

                    // Enrutamiento
                    if ((path == "/" || path == "/index.html") && method == "GET")
                    {
                        await WriteResponseAsync(stream, 200, MobileHtml.Content, "text/html; charset=utf-8", ct);
                    }
                    else if (path == "/api/status" && method == "GET")
                    {
                        await WriteResponseAsync(stream, 200, _getStatusJson(), "application/json", ct);
                    }
                    else if (path == "/api/start" && method == "POST")
                    {
                        await _startRecording();
                        await WriteResponseAsync(stream, 204, "", "", ct);
                    }
                    else if (path == "/api/stop" && method == "POST")
                    {
                        await _stopRecording();
                        await WriteResponseAsync(stream, 204, "", "", ct);
                    }
                    else if (path == "/api/connect" && method == "POST")
                    {
                        await _connectObs();
                        await WriteResponseAsync(stream, 204, "", "", ct);
                    }
                    else if (path == "/api/disconnect" && method == "POST")
                    {
                        await _disconnectObs();
                        await WriteResponseAsync(stream, 204, "", "", ct);
                    }
                    else
                    {
                        await WriteResponseAsync(stream, 404, "Not found", "text/plain", ct);
                    }
                }
                catch (OperationCanceledException) { }
                catch { /* conexión cerrada por el cliente */ }
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private static async Task<string> ReadHeadersAsync(NetworkStream stream, CancellationToken ct)
        {
            var    buf = new byte[4096];
            var    sb  = new StringBuilder();

            while (true)
            {
                int n;
                try { n = await stream.ReadAsync(buf, 0, buf.Length, ct); }
                catch { return null; }

                if (n == 0) break;
                sb.Append(Encoding.UTF8.GetString(buf, 0, n));

                // Fin de cabeceras HTTP
                if (sb.ToString().Contains("\r\n\r\n")) break;
                if (sb.Length > 16_384) break; // protección contra cabeceras enormes
            }

            return sb.ToString();
        }

        private static async Task WriteResponseAsync(NetworkStream stream, int status, string body, string contentType, CancellationToken ct)
        {
            byte[] bodyBytes   = string.IsNullOrEmpty(body) ? Array.Empty<byte>() : Encoding.UTF8.GetBytes(body);
            string statusText  = status == 200 ? "OK" : status == 204 ? "No Content" : status == 404 ? "Not Found" : "OK";
            string headers     =
                $"HTTP/1.1 {status} {statusText}\r\n" +
                $"Content-Type: {contentType}\r\n" +
                $"Content-Length: {bodyBytes.Length}\r\n" +
                "Access-Control-Allow-Origin: *\r\n" +
                "Access-Control-Allow-Methods: GET, POST, OPTIONS\r\n" +
                "Connection: close\r\n" +
                "\r\n";

            byte[] headerBytes = Encoding.ASCII.GetBytes(headers);
            await stream.WriteAsync(headerBytes, 0, headerBytes.Length, ct);
            if (bodyBytes.Length > 0)
                await stream.WriteAsync(bodyBytes, 0, bodyBytes.Length, ct);
        }

        // ── IP local ─────────────────────────────────────────────────────────

        /// <summary>Devuelve la IP de la interfaz de red activa (WiFi/LAN).</summary>
        public static string GetLocalIp()
        {
            try
            {
                using (var sock = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp))
                {
                    sock.Connect("8.8.8.8", 65530);
                    return ((IPEndPoint)sock.LocalEndPoint).Address.ToString();
                }
            }
            catch { return "127.0.0.1"; }
        }

        public void Dispose() => Stop();
    }
}
