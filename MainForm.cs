using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ObsHelper
{
    public class MainForm : Form
    {
        private SettingsManager        _settings;
        private Label                  _lblLastFile;
        private TextBox                _txtObsFolder;
        private TextBox                _txtVlcPath;
        private TextBox                _txtObsWsHost;
        private TextBox                _txtObsWsPort;
        private TextBox                _txtObsWsPassword;
        private ToolStripStatusLabel   _statusLabel;
        private TabControl             _tabControl;

        // OBS WebSocket
        private ObsWebSocketClient     _obsClient;
        private Label                  _lblObsStatus;
        private Label                  _lblRecordStatus;
        private Button                 _btnConnect;
        private Button                 _btnDisconnect;
        private Button                 _btnStartRecord;
        private Button                 _btnStopRecord;

        public MainForm()
        {
            Logger.SessionStart();
            Logger.Info("Iniciando OBS Recording Helper...");

            string iniPath = Path.Combine(Application.StartupPath, "settings.ini");
            _settings = new SettingsManager(iniPath);
            _settings.Load();
            Logger.Info($"Configuración cargada — ObsFolder={_settings.ObsFolder} | WsHost={_settings.ObsWsHost}:{_settings.ObsWsPort}");

            BuildUI();
            RefreshLastFile();

            // Crear cliente OBS (debe hacerse tras BuildUI para capturar el SynchronizationContext)
            _obsClient = new ObsWebSocketClient();
            _obsClient.ConnectionStateChanged += OnObsConnectionStateChanged;
            _obsClient.RecordingStateChanged  += OnObsRecordingStateChanged;
            _obsClient.ErrorOccurred          += OnObsError;

            if (!Directory.Exists(_settings.ObsFolder))
            {
                _tabControl.SelectedIndex = 2;  // ir a Configuración
                SetStatus("Configura la carpeta de grabaciones de OBS para comenzar.", Color.DarkOrange);
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // Construcción de UI
        // ─────────────────────────────────────────────────────────────────────

        private void BuildUI()
        {
            Text            = "OBS Recording Helper";
            Size            = new Size(462, 540);
            MinimumSize     = new Size(462, 540);
            MaximumSize     = new Size(462, 540);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            StartPosition   = FormStartPosition.CenterScreen;
            Font            = new Font("Segoe UI", 9f);

            var strip = new StatusStrip { SizingGrip = false };
            _statusLabel = new ToolStripStatusLabel("Listo") { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
            strip.Items.Add(_statusLabel);
            Controls.Add(strip);

            _tabControl         = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9f) };
            var tabRecording    = new TabPage("  Grabación  ");
            var tabObs          = new TabPage("  OBS Control  ");
            var tabConfig       = new TabPage("  Configuración  ");

            BuildRecordingTab(tabRecording);
            BuildObsTab(tabObs);
            BuildConfigTab(tabConfig);

            _tabControl.TabPages.Add(tabRecording);
            _tabControl.TabPages.Add(tabObs);
            _tabControl.TabPages.Add(tabConfig);
            Controls.Add(_tabControl);
        }

        private void BuildRecordingTab(TabPage tab)
        {
            // ── Panel de info ─────────────────────────────────────────────────
            var pnlInfo = new Panel
            {
                Location    = new Point(14, 12),
                Size        = new Size(416, 52),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor   = Color.FromArgb(245, 245, 245)
            };
            pnlInfo.Controls.Add(new Label
            {
                Text      = "Último archivo detectado:",
                Location  = new Point(8, 5),
                Size      = new Size(260, 16),
                Font      = new Font("Segoe UI", 7.5f),
                ForeColor = Color.Gray,
                AutoSize  = false
            });
            _lblLastFile = new Label
            {
                Location  = new Point(8, 23),
                Size      = new Size(398, 18),
                Text      = "Sin archivos detectados",
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.Gray,
                AutoSize  = false
            };
            pnlInfo.Controls.Add(_lblLastFile);

            // ── Botones de acción ─────────────────────────────────────────────
            const int bw = 203, bh = 74, gap = 10, left = 14, top = 76;

            var btnPlay  = MakeButton("▶   Reproducir",         Color.FromArgb(0,   120, 215));
            var btnClose = MakeButton("■   Cerrar Reproductor",  Color.FromArgb(96,  96,  96));
            var btnKeep  = MakeButton("✓   Conservar",           Color.FromArgb(16,  124, 16));
            var btnDel   = MakeButton("✕   Eliminar",            Color.FromArgb(196, 43,  28));

            btnPlay .Location = new Point(left,            top);
            btnClose.Location = new Point(left + bw + gap, top);
            btnKeep .Location = new Point(left,            top + bh + gap);
            btnDel  .Location = new Point(left + bw + gap, top + bh + gap);

            foreach (var b in new[] { btnPlay, btnClose, btnKeep, btnDel })
                b.Size = new Size(bw, bh);

            btnPlay .Click += BtnPlay_Click;
            btnClose.Click += BtnClose_Click;
            btnKeep .Click += BtnKeep_Click;
            btnDel  .Click += BtnDelete_Click;

            // ── Botón Actualizar ──────────────────────────────────────────────
            var btnRefresh = new Button
            {
                Text      = "↻  Actualizar",
                Location  = new Point(left, top + (bh + gap) * 2),
                Size      = new Size(bw * 2 + gap, 28),
                FlatStyle = FlatStyle.System
            };
            btnRefresh.Click += (s, e) => RefreshLastFile();

            tab.Controls.AddRange(new Control[] { pnlInfo, btnPlay, btnClose, btnKeep, btnDel, btnRefresh });
        }

        private void BuildObsTab(TabPage tab)
        {
            const int left = 14;

            // ── Panel estado de conexión ──────────────────────────────────────
            var pnlConn = new Panel
            {
                Location    = new Point(left, 12),
                Size        = new Size(416, 50),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor   = Color.FromArgb(245, 245, 245)
            };
            pnlConn.Controls.Add(new Label
            {
                Text      = "Estado de conexión OBS:",
                Location  = new Point(8, 5),
                Size      = new Size(260, 16),
                Font      = new Font("Segoe UI", 7.5f),
                ForeColor = Color.Gray,
                AutoSize  = false
            });
            _lblObsStatus = new Label
            {
                Text      = "●  Desconectado",
                Location  = new Point(8, 24),
                Size      = new Size(398, 18),
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.Gray,
                AutoSize  = false
            };
            pnlConn.Controls.Add(_lblObsStatus);

            // ── Botones conectar / desconectar ────────────────────────────────
            const int bw = 203, gap = 10;

            _btnConnect = new Button
            {
                Text      = "Conectar",
                Location  = new Point(left, 72),
                Size      = new Size(bw, 36),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            _btnConnect.FlatAppearance.BorderSize = 0;
            _btnConnect.Click += BtnConnect_Click;

            _btnDisconnect = new Button
            {
                Text      = "Desconectar",
                Location  = new Point(left + bw + gap, 72),
                Size      = new Size(bw, 36),
                BackColor = Color.FromArgb(96, 96, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor    = Cursors.Hand,
                Enabled   = false
            };
            _btnDisconnect.FlatAppearance.BorderSize = 0;
            _btnDisconnect.Click += BtnDisconnect_Click;

            // ── Separador ─────────────────────────────────────────────────────
            var sep = new Panel
            {
                Location  = new Point(left, 118),
                Size      = new Size(416, 1),
                BackColor = Color.FromArgb(210, 210, 210)
            };

            // ── Panel estado de grabación ─────────────────────────────────────
            var pnlRec = new Panel
            {
                Location    = new Point(left, 129),
                Size        = new Size(416, 50),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor   = Color.FromArgb(245, 245, 245)
            };
            pnlRec.Controls.Add(new Label
            {
                Text      = "Estado de grabación:",
                Location  = new Point(8, 5),
                Size      = new Size(260, 16),
                Font      = new Font("Segoe UI", 7.5f),
                ForeColor = Color.Gray,
                AutoSize  = false
            });
            _lblRecordStatus = new Label
            {
                Text      = "●  Inactiva",
                Location  = new Point(8, 24),
                Size      = new Size(398, 18),
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.Gray,
                AutoSize  = false
            };
            pnlRec.Controls.Add(_lblRecordStatus);

            // ── Botones iniciar / detener grabación ───────────────────────────
            _btnStartRecord = MakeButton("⬤   Iniciar Grabación", Color.FromArgb(16, 124, 16));
            _btnStartRecord.Location = new Point(left, 189);
            _btnStartRecord.Size     = new Size(416, 80);
            _btnStartRecord.Enabled  = false;
            _btnStartRecord.Click   += BtnStartRecord_Click;

            _btnStopRecord = MakeButton("■   Detener Grabación", Color.FromArgb(196, 43, 28));
            _btnStopRecord.Location  = new Point(left, 279);
            _btnStopRecord.Size      = new Size(416, 80);
            _btnStopRecord.Enabled   = false;
            _btnStopRecord.Click    += BtnStopRecord_Click;

            tab.Controls.AddRange(new Control[]
            {
                pnlConn, _btnConnect, _btnDisconnect,
                sep,
                pnlRec, _btnStartRecord, _btnStopRecord
            });
        }

        private void BuildConfigTab(TabPage tab)
        {
            int y = 20;

            // ── Carpeta OBS ───────────────────────────────────────────────────
            tab.Controls.Add(MakeLabel("Carpeta de grabaciones OBS:", ref y));
            _txtObsFolder    = new TextBox { Location = new Point(14, y), Size = new Size(342, 22), Text = _settings.ObsFolder };
            var btnBrowseObs = new Button  { Text = "...", Location = new Point(360, y - 1), Size = new Size(70, 24) };
            btnBrowseObs.Click += BtnBrowseObs_Click;
            tab.Controls.AddRange(new Control[] { _txtObsFolder, btnBrowseObs });
            y += 40;

            // ── Ruta VLC ──────────────────────────────────────────────────────
            tab.Controls.Add(MakeLabel("Ruta del ejecutable de VLC:", ref y));
            _txtVlcPath      = new TextBox { Location = new Point(14, y), Size = new Size(342, 22), Text = _settings.VlcPath };
            var btnBrowseVlc = new Button  { Text = "...", Location = new Point(360, y - 1), Size = new Size(70, 24) };
            btnBrowseVlc.Click += BtnBrowseVlc_Click;
            tab.Controls.AddRange(new Control[] { _txtVlcPath, btnBrowseVlc });
            y += 40;

            var btnDetect = new Button { Text = "Detectar VLC automáticamente", Location = new Point(14, y), Size = new Size(230, 28), FlatStyle = FlatStyle.System };
            btnDetect.Click += BtnDetectVlc_Click;
            tab.Controls.Add(btnDetect);
            y += 46;

            // ── Separador ─────────────────────────────────────────────────────
            tab.Controls.Add(new Panel { Location = new Point(14, y), Size = new Size(416, 1), BackColor = Color.FromArgb(210, 210, 210) });
            y += 14;

            // ── Sección WebSocket OBS ─────────────────────────────────────────
            tab.Controls.Add(new Label
            {
                Text      = "WebSocket OBS",
                Location  = new Point(14, y),
                Size      = new Size(416, 18),
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 90, 170),
                AutoSize  = false
            });
            y += 24;

            // Host + Puerto en la misma línea
            tab.Controls.Add(new Label { Text = "Host:", Location = new Point(14, y), Size = new Size(32, 18), AutoSize = false });
            _txtObsWsHost = new TextBox { Location = new Point(50, y - 2), Size = new Size(220, 22), Text = _settings.ObsWsHost };
            tab.Controls.Add(new Label { Text = "Puerto:", Location = new Point(280, y), Size = new Size(46, 18), AutoSize = false });
            _txtObsWsPort = new TextBox { Location = new Point(330, y - 2), Size = new Size(100, 22), Text = _settings.ObsWsPort.ToString() };
            tab.Controls.AddRange(new Control[] { _txtObsWsHost, _txtObsWsPort });
            y += 34;

            tab.Controls.Add(MakeLabel("Contraseña WebSocket (si la tienes):", ref y));
            _txtObsWsPassword = new TextBox
            {
                Location      = new Point(14, y),
                Size          = new Size(416, 22),
                Text          = _settings.ObsWsPassword,
                PasswordChar  = '●'
            };
            tab.Controls.Add(_txtObsWsPassword);
            y += 40;

            // ── Separador ─────────────────────────────────────────────────────
            tab.Controls.Add(new Panel { Location = new Point(14, y), Size = new Size(416, 1), BackColor = Color.FromArgb(210, 210, 210) });
            y += 14;

            // ── Guardar ───────────────────────────────────────────────────────
            var btnSave = new Button
            {
                Text      = "Guardar configuración",
                Location  = new Point(14, y),
                Size      = new Size(416, 36),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            tab.Controls.Add(btnSave);
        }

        // ─────────────────────────────────────────────────────────────────────
        // Helpers de UI
        // ─────────────────────────────────────────────────────────────────────

        private Button MakeButton(string text, Color back)
        {
            var btn = new Button
            {
                Text      = text,
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                BackColor = back,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private Label MakeLabel(string text, ref int y)
        {
            var lbl = new Label
            {
                Text     = text,
                Location = new Point(14, y),
                Size     = new Size(350, 18),
                Font     = new Font("Segoe UI", 9f, FontStyle.Bold),
                AutoSize = false
            };
            y += 22;
            return lbl;
        }

        private void SetStatus(string msg, Color? color = null)
        {
            _statusLabel.Text      = msg;
            _statusLabel.ForeColor = color.HasValue ? color.Value : SystemColors.ControlText;
        }

        // ─────────────────────────────────────────────────────────────────────
        // Lógica de archivos
        // ─────────────────────────────────────────────────────────────────────

        private string GetNewestFile()
        {
            if (string.IsNullOrEmpty(_settings.ObsFolder) || !Directory.Exists(_settings.ObsFolder))
                return null;

            return new DirectoryInfo(_settings.ObsFolder)
                .GetFiles()
                .Where(f => (f.Attributes & FileAttributes.Hidden) == 0)
                .OrderByDescending(f => f.LastWriteTime)
                .Select(f => f.FullName)
                .FirstOrDefault();
        }

        private void RefreshLastFile()
        {
            string file = GetNewestFile();
            if (file != null)
            {
                _lblLastFile.Text      = Path.GetFileName(file);
                _lblLastFile.ForeColor = Color.Black;
            }
            else
            {
                _lblLastFile.Text      = "Sin archivos detectados";
                _lblLastFile.ForeColor = Color.Gray;
            }
        }

        private void MoveFile(string subfolder, string successMsg)
        {
            string file = GetNewestFile();
            if (file == null) { SetStatus("No se encontró ningún archivo.", Color.OrangeRed); return; }

            try
            {
                string destDir  = Path.Combine(_settings.ObsFolder, subfolder);
                Directory.CreateDirectory(destDir);
                string destFile = Path.Combine(destDir, Path.GetFileName(file));

                if (File.Exists(destFile))
                    destFile = Path.Combine(destDir,
                        Path.GetFileNameWithoutExtension(file)
                        + "_" + DateTime.Now.ToString("yyyyMMddHHmmss")
                        + Path.GetExtension(file));

                File.Move(file, destFile);
                SetStatus(successMsg + ": " + Path.GetFileName(file), Color.FromArgb(16, 124, 16));
                RefreshLastFile();
            }
            catch (Exception ex)
            {
                SetStatus("Error: " + ex.Message, Color.OrangeRed);
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // Eventos de OBS WebSocket
        // ─────────────────────────────────────────────────────────────────────

        private void OnObsConnectionStateChanged(object sender, ObsConnectionState state)
        {
            switch (state)
            {
                case ObsConnectionState.Connecting:
                    _lblObsStatus.Text      = "●  Conectando…";
                    _lblObsStatus.ForeColor = Color.DarkOrange;
                    _btnConnect.Enabled     = false;
                    _btnDisconnect.Enabled  = false;
                    SetStatus("Conectando a OBS…", Color.DarkOrange);
                    break;

                case ObsConnectionState.Connected:
                    _lblObsStatus.Text      = "●  Conectado";
                    _lblObsStatus.ForeColor = Color.FromArgb(16, 124, 16);
                    _btnConnect.Enabled     = false;
                    _btnDisconnect.Enabled  = true;
                    _btnStartRecord.Enabled = true;
                    _btnStopRecord.Enabled  = true;
                    SetStatus("Conectado a OBS WebSocket.", Color.FromArgb(16, 124, 16));
                    break;

                case ObsConnectionState.Disconnected:
                    _lblObsStatus.Text      = "●  Desconectado";
                    _lblObsStatus.ForeColor = Color.Gray;
                    _btnConnect.Enabled     = true;
                    _btnDisconnect.Enabled  = false;
                    _btnStartRecord.Enabled = false;
                    _btnStopRecord.Enabled  = false;
                    _lblRecordStatus.Text      = "●  Inactiva";
                    _lblRecordStatus.ForeColor = Color.Gray;
                    SetStatus("Desconectado de OBS.");
                    break;
            }
        }

        private void OnObsRecordingStateChanged(object sender, bool isRecording)
        {
            if (isRecording)
            {
                _lblRecordStatus.Text      = "●  Grabando";
                _lblRecordStatus.ForeColor = Color.FromArgb(196, 43, 28);
                SetStatus("OBS grabando.", Color.FromArgb(196, 43, 28));
            }
            else
            {
                _lblRecordStatus.Text      = "●  Inactiva";
                _lblRecordStatus.ForeColor = Color.Gray;
                SetStatus("Grabación detenida.");
                RefreshLastFile();
            }
        }

        private void OnObsError(object sender, string message)
        {
            SetStatus(message, Color.OrangeRed);
        }

        // ─────────────────────────────────────────────────────────────────────
        // Handlers – pestaña OBS
        // ─────────────────────────────────────────────────────────────────────

        private async void BtnConnect_Click(object sender, EventArgs e)
        {
            string host     = _settings.ObsWsHost;
            int    port     = _settings.ObsWsPort;
            string password = _settings.ObsWsPassword;

            try
            {
                await _obsClient.ConnectAsync(host, port, password);
            }
            catch (Exception ex)
            {
                Logger.Error("Fallo al conectar con OBS.", ex);
                SetStatus("Error al conectar: " + ex.Message, Color.OrangeRed);
                _btnConnect.Enabled     = true;
                _btnDisconnect.Enabled  = false;
                _lblObsStatus.Text      = "●  Desconectado";
                _lblObsStatus.ForeColor = Color.Gray;
            }
        }

        private async void BtnDisconnect_Click(object sender, EventArgs e)
        {
            try
            {
                await _obsClient.DisconnectAsync();
            }
            catch (Exception ex)
            {
                Logger.Error("Fallo al desconectar de OBS.", ex);
                SetStatus("Error al desconectar: " + ex.Message, Color.OrangeRed);
            }
        }

        private async void BtnStartRecord_Click(object sender, EventArgs e)
        {
            Logger.Info("Usuario pulsó Iniciar Grabación.");
            try
            {
                await _obsClient.StartRecordingAsync();
            }
            catch (Exception ex)
            {
                Logger.Error("Fallo al iniciar grabación.", ex);
                SetStatus("Error al iniciar grabación: " + ex.Message, Color.OrangeRed);
            }
        }

        private async void BtnStopRecord_Click(object sender, EventArgs e)
        {
            Logger.Info("Usuario pulsó Detener Grabación.");
            try
            {
                await _obsClient.StopRecordingAsync();
            }
            catch (Exception ex)
            {
                Logger.Error("Fallo al detener grabación.", ex);
                SetStatus("Error al detener grabación: " + ex.Message, Color.OrangeRed);
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // Handlers – pestaña Grabación
        // ─────────────────────────────────────────────────────────────────────

        private void BtnPlay_Click(object sender, EventArgs e)
        {
            string file = GetNewestFile();
            if (file == null) { SetStatus("No se encontró ningún archivo.", Color.OrangeRed); return; }

            if (!File.Exists(_settings.VlcPath))
            {
                SetStatus("VLC no encontrado. Comprueba la configuración.", Color.OrangeRed);
                return;
            }

            try
            {
                Process.Start(_settings.VlcPath, "--play-and-exit --fullscreen \"" + file + "\"");
                SetStatus("Reproduciendo: " + Path.GetFileName(file));
            }
            catch (Exception ex)
            {
                SetStatus("Error al abrir VLC: " + ex.Message, Color.OrangeRed);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            var procs = Process.GetProcessesByName("vlc");
            foreach (var p in procs)
            {
                try { p.Kill(); } catch { }
                p.Dispose();
            }
            SetStatus(procs.Length > 0 ? "Reproductor cerrado." : "No había ningún reproductor abierto.");
        }

        private void BtnKeep_Click  (object sender, EventArgs e) => MoveFile(".keep",  "Archivo conservado");
        private void BtnDelete_Click(object sender, EventArgs e) => MoveFile(".trash", "Archivo eliminado");

        // ─────────────────────────────────────────────────────────────────────
        // Handlers – pestaña Configuración
        // ─────────────────────────────────────────────────────────────────────

        private void BtnBrowseObs_Click(object sender, EventArgs e)
        {
            using (var d = new FolderBrowserDialog { Description = "Selecciona la carpeta donde OBS guarda las grabaciones" })
            {
                if (Directory.Exists(_txtObsFolder.Text)) d.SelectedPath = _txtObsFolder.Text;
                if (d.ShowDialog() == DialogResult.OK) _txtObsFolder.Text = d.SelectedPath;
            }
        }

        private void BtnBrowseVlc_Click(object sender, EventArgs e)
        {
            using (var d = new OpenFileDialog
            {
                Title    = "Selecciona el ejecutable de VLC",
                Filter   = "Ejecutables (*.exe)|*.exe|Todos los archivos (*.*)|*.*",
                FileName = "vlc.exe"
            })
            {
                if (File.Exists(_txtVlcPath.Text)) d.InitialDirectory = Path.GetDirectoryName(_txtVlcPath.Text);
                if (d.ShowDialog() == DialogResult.OK) _txtVlcPath.Text = d.FileName;
            }
        }

        private void BtnDetectVlc_Click(object sender, EventArgs e)
        {
            string path = SettingsManager.DetectVlc();
            if (path != null)
            {
                _txtVlcPath.Text = path;
                SetStatus("VLC detectado en: " + path, Color.FromArgb(16, 124, 16));
            }
            else
            {
                SetStatus("VLC no encontrado automáticamente. Selecciónalo manualmente.", Color.OrangeRed);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            _settings.ObsFolder     = _txtObsFolder.Text.Trim();
            _settings.VlcPath       = _txtVlcPath.Text.Trim();
            _settings.ObsWsHost     = _txtObsWsHost.Text.Trim();
            _settings.ObsWsPassword = _txtObsWsPassword.Text;

            if (int.TryParse(_txtObsWsPort.Text.Trim(), out int port) && port > 0 && port < 65536)
                _settings.ObsWsPort = port;
            else
            {
                Logger.Warn("Puerto WebSocket inválido introducido: " + _txtObsWsPort.Text);
                SetStatus("Puerto WebSocket inválido. Usa un número entre 1 y 65535.", Color.OrangeRed);
                return;
            }

            _settings.Save();
            Logger.Info($"Configuración guardada — ObsFolder={_settings.ObsFolder} | WsHost={_settings.ObsWsHost}:{_settings.ObsWsPort}");
            SetStatus("Configuración guardada.", Color.FromArgb(16, 124, 16));
            RefreshLastFile();
        }

        // ─────────────────────────────────────────────────────────────────────
        // Ciclo de vida del formulario
        // ─────────────────────────────────────────────────────────────────────

        protected override async void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            Logger.Info("Cerrando aplicación...");
            if (_obsClient != null)
            {
                try { await _obsClient.DisconnectAsync(); } catch { }
                _obsClient.Dispose();
            }
            Logger.Info("Aplicación cerrada.");
        }
    }
}
