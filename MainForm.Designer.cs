using System.Drawing;
using System.Windows.Forms;

// Paleta Windows 11 Dark (Fluent Design)
// BG_FORM    = #202020  (32,32,32)
// BG_CARD    = #2C2C2C  (44,44,44)
// BG_ELEVATED= #383838  (56,56,56)
// BG_INPUT   = #313131  (49,49,49)
// BG_STRIP   = #1A1A1A  (26,26,26)
// ACCENT     = #0078D4  (0,120,212)  Windows blue
// ACCENT_DIM = #005A9E  (0,90,158)
// GREEN_1    = #3DB96E  (61,185,110) Inicio grabación
// GREEN_2    = #1A6B3A  (26,107,58)
// RED_1      = #EF5350  (239,83,80)  Detener grabación
// RED_2      = #B71C1C  (183,28,28)
// TEXT_PRI   = #FFFFFF
// TEXT_SEC   = #ABABAB  (171,171,171)
// SEP        = #404040  (64,64,64)

namespace ObsHelper
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                _iconFontLg?.Dispose();
                _iconFontMd?.Dispose();
                _tabIconFont?.Dispose();
                _tabLabelFont?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // Fuentes
            _tabIconFont  = new Font("Segoe UI", 12F, FontStyle.Regular);   // reservada, ya no usada en draw
            _tabLabelFont = new Font("Segoe UI", 10F, FontStyle.Bold);       // texto de pestañas
            _iconFontLg   = new Font("Segoe UI", 40F, FontStyle.Regular);   // iconos botones grandes
            _iconFontMd   = new Font("Segoe UI", 22F, FontStyle.Regular);   // iconos botones pequeños

            // ── Creación de controles ─────────────────────────────────────────
            this.strip             = new StatusStrip();
            this._statusLabel      = new ToolStripStatusLabel();
            this._tabControl       = new TabControl();
            this.tabRecording      = new TabPage();
            this.tabObs            = new TabPage();
            this.tabConfig         = new TabPage();

            // tabRecording
            this.pnlStatusCard     = new Panel();
            this.lblSessionCaption = new Label();
            this._lblRecordStatus  = new Label();
            this._btnStartRecord   = new GradientButton();
            this._btnStopRecord    = new GradientButton();
            this.pnlFileCard       = new Panel();
            this.pnlFileIcon       = new Panel();
            this.lblFileIcon       = new Label();
            this._lblLastFile      = new Label();
            this.lblFileSubtext    = new Label();
            this.btnPlay           = new GradientButton();
            this.btnClose          = new GradientButton();
            this.btnKeep           = new GradientButton();
            this.btnDel            = new GradientButton();
            this.pnlDiskFooter     = new Panel();
            this.lblDriveName      = new Label();
            this.pnlDiskBarBg      = new Panel();
            this.lblDiskFree       = new Label();
            this.btnOpenFolder     = new GradientButton();

            // tabObs
            this.pnlConn             = new Panel();
            this.lblObsStatusCaption = new Label();
            this._lblObsStatus       = new Label();
            this._btnConnect         = new GradientButton();
            this._btnDisconnect      = new GradientButton();
            this.sepRemote           = new Panel();
            this.lblRemoteSection    = new Label();
            this.btnToggleServer     = new GradientButton();
            this.pnlQrSection        = new Panel();
            this.picQr               = new System.Windows.Forms.PictureBox();
            this.lblQrPlaceholder    = new Label();
            this.lblQrTitle          = new Label();
            this.lblQrUrl            = new Label();
            this.lblQrDesc           = new Label();

            // tabConfig
            this.lblObsFolder      = new Label();
            this._txtObsFolder     = new TextBox();
            this.btnBrowseObs      = new GradientButton();
            this.lblVlcPath        = new Label();
            this._txtVlcPath       = new TextBox();
            this.btnBrowseVlc      = new GradientButton();
            this.btnDetect         = new GradientButton();
            this.sepConfig1        = new Panel();
            this.lblWsSection      = new Label();
            this.lblHost           = new Label();
            this._txtObsWsHost     = new TextBox();
            this.lblPort           = new Label();
            this._txtObsWsPort     = new TextBox();
            this.lblPassword       = new Label();
            this._txtObsWsPassword = new TextBox();
            this.sepConfig2        = new Panel();
            this.btnSave           = new GradientButton();

            this.strip.SuspendLayout();
            this._tabControl.SuspendLayout();
            this.tabRecording.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQr)).BeginInit();
            this.pnlStatusCard.SuspendLayout();
            this.pnlFileCard.SuspendLayout();
            this.pnlFileIcon.SuspendLayout();
            this.pnlDiskFooter.SuspendLayout();
            this.tabObs.SuspendLayout();
            this.pnlConn.SuspendLayout();
            this.tabConfig.SuspendLayout();
            this.SuspendLayout();

            // ── StatusStrip ───────────────────────────────────────────────────
            this.strip.BackColor = Color.FromArgb(26, 26, 26);
            this.strip.Items.AddRange(new ToolStripItem[] { this._statusLabel });
            this.strip.Name = "strip";
            this.strip.SizingGrip = false;
            this.strip.TabIndex = 1;

            this._statusLabel.ForeColor = Color.FromArgb(61, 185, 110);
            this._statusLabel.Name = "_statusLabel";
            this._statusLabel.Spring = true;
            this._statusLabel.Text = "Listo";
            this._statusLabel.TextAlign = ContentAlignment.MiddleLeft;

            // ── TabControl ────────────────────────────────────────────────────
            // ItemSize = (330, 44): 3 × 330 = 990 < 1008 → las 3 pestañas caben sin desplazamiento
            this._tabControl.Alignment  = TabAlignment.Bottom;
            this._tabControl.Dock       = DockStyle.Fill;
            this._tabControl.DrawMode   = TabDrawMode.OwnerDrawFixed;
            this._tabControl.ItemSize   = new Size(330, 44);
            this._tabControl.Name       = "_tabControl";
            this._tabControl.Padding    = new System.Drawing.Point(0, 0);
            this._tabControl.SelectedIndex = 0;
            this._tabControl.SizeMode   = TabSizeMode.Fixed;
            this._tabControl.TabIndex   = 0;
            this._tabControl.Controls.Add(this.tabRecording);
            this._tabControl.Controls.Add(this.tabObs);
            this._tabControl.Controls.Add(this.tabConfig);
            this._tabControl.DrawItem  += new DrawItemEventHandler(this.TabControl_DrawItem);

            // ─────────────────────────────────────────────────────────────────
            // TAB 0 — GRABACIÓN
            // ─────────────────────────────────────────────────────────────────
            this.tabRecording.BackColor = Color.FromArgb(32, 32, 32);
            this.tabRecording.Name      = "tabRecording";
            this.tabRecording.TabIndex  = 0;
            this.tabRecording.Text      = "Grabacion";
            this.tabRecording.Controls.Add(this.pnlStatusCard);
            this.tabRecording.Controls.Add(this._btnStartRecord);
            this.tabRecording.Controls.Add(this._btnStopRecord);
            this.tabRecording.Controls.Add(this.pnlFileCard);
            this.tabRecording.Controls.Add(this.btnPlay);
            this.tabRecording.Controls.Add(this.btnClose);
            this.tabRecording.Controls.Add(this.btnKeep);
            this.tabRecording.Controls.Add(this.btnDel);
            this.tabRecording.Controls.Add(this.pnlDiskFooter);

            // — Tarjeta de estado ——————————————————————————————————————————————
            this.pnlStatusCard.BackColor = Color.FromArgb(44, 44, 44);
            this.pnlStatusCard.Location  = new Point(24, 20);
            this.pnlStatusCard.Name      = "pnlStatusCard";
            this.pnlStatusCard.Size      = new Size(952, 160);
            this.pnlStatusCard.TabIndex  = 0;
            this.pnlStatusCard.Controls.Add(this.lblSessionCaption);
            this.pnlStatusCard.Controls.Add(this._lblRecordStatus);

            this.lblSessionCaption.AutoSize  = false;
            this.lblSessionCaption.Font      = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblSessionCaption.ForeColor = Color.FromArgb(171, 171, 171);
            this.lblSessionCaption.Location  = new Point(0, 28);
            this.lblSessionCaption.Name      = "lblSessionCaption";
            this.lblSessionCaption.Size      = new Size(952, 18);
            this.lblSessionCaption.TabIndex  = 0;
            this.lblSessionCaption.Text      = "ESTADO DE LA SESIÓN";
            this.lblSessionCaption.TextAlign = ContentAlignment.MiddleCenter;

            this._lblRecordStatus.AutoSize  = false;
            this._lblRecordStatus.Font      = new Font("Segoe UI", 26F, FontStyle.Bold);
            this._lblRecordStatus.ForeColor = Color.FromArgb(171, 171, 171);
            this._lblRecordStatus.Location  = new Point(0, 60);
            this._lblRecordStatus.Name      = "_lblRecordStatus";
            this._lblRecordStatus.Size      = new Size(952, 76);
            this._lblRecordStatus.TabIndex  = 1;
            this._lblRecordStatus.Text      = "●  Inactiva";
            this._lblRecordStatus.TextAlign = ContentAlignment.MiddleCenter;

            // — Botones Iniciar / Detener ——————————————————————————————————————
            // Dos columnas iguales: x=24 w=464 | x=512 w=464   (gap 24px)
            this._btnStartRecord.AccentColor  = Color.White;
            this._btnStartRecord.ColorStart   = Color.FromArgb(61, 185, 110);
            this._btnStartRecord.ColorEnd     = Color.FromArgb(26, 107, 58);
            this._btnStartRecord.CornerRadius = 8;
            this._btnStartRecord.Cursor       = Cursors.Hand;
            this._btnStartRecord.Enabled      = false;
            this._btnStartRecord.FlatStyle    = FlatStyle.Flat;
            this._btnStartRecord.Font         = new Font("Segoe UI", 14F, FontStyle.Bold);
            this._btnStartRecord.ForeColor    = Color.White;
            this._btnStartRecord.IconFont     = _iconFontLg;
            this._btnStartRecord.IconText     = "⏺";
            this._btnStartRecord.Location     = new Point(24, 204);
            this._btnStartRecord.Name         = "_btnStartRecord";
            this._btnStartRecord.Size         = new Size(464, 240);
            this._btnStartRecord.TabIndex     = 1;
            this._btnStartRecord.Text         = "Iniciar Grabacion";
            this._btnStartRecord.Click       += new System.EventHandler(this.BtnStartRecord_Click);

            this._btnStopRecord.AccentColor  = Color.White;
            this._btnStopRecord.ColorStart   = Color.FromArgb(239, 83, 80);
            this._btnStopRecord.ColorEnd     = Color.FromArgb(183, 28, 28);
            this._btnStopRecord.CornerRadius = 8;
            this._btnStopRecord.Cursor       = Cursors.Hand;
            this._btnStopRecord.Enabled      = false;
            this._btnStopRecord.FlatStyle    = FlatStyle.Flat;
            this._btnStopRecord.Font         = new Font("Segoe UI", 14F, FontStyle.Bold);
            this._btnStopRecord.ForeColor    = Color.White;
            this._btnStopRecord.IconFont     = _iconFontLg;
            this._btnStopRecord.IconText     = "⏹";
            this._btnStopRecord.Location     = new Point(512, 204);
            this._btnStopRecord.Name         = "_btnStopRecord";
            this._btnStopRecord.Size         = new Size(464, 240);
            this._btnStopRecord.TabIndex     = 2;
            this._btnStopRecord.Text         = "Detener Grabacion";
            this._btnStopRecord.Click       += new System.EventHandler(this.BtnStopRecord_Click);

            // — Tarjeta último archivo ————————————————————————————————————————
            this.pnlFileCard.BackColor = Color.FromArgb(44, 44, 44);
            this.pnlFileCard.Location  = new Point(24, 468);
            this.pnlFileCard.Name      = "pnlFileCard";
            this.pnlFileCard.Size      = new Size(952, 100);
            this.pnlFileCard.TabIndex  = 3;
            this.pnlFileCard.Controls.Add(this.pnlFileIcon);
            this.pnlFileCard.Controls.Add(this._lblLastFile);
            this.pnlFileCard.Controls.Add(this.lblFileSubtext);

            this.pnlFileIcon.BackColor = Color.FromArgb(24, 24, 24);
            this.pnlFileIcon.Location  = new Point(16, 18);
            this.pnlFileIcon.Name      = "pnlFileIcon";
            this.pnlFileIcon.Size      = new Size(64, 64);
            this.pnlFileIcon.TabIndex  = 0;
            this.pnlFileIcon.Controls.Add(this.lblFileIcon);

            this.lblFileIcon.Dock      = DockStyle.Fill;
            this.lblFileIcon.Font      = new Font("Segoe UI", 22F);
            this.lblFileIcon.ForeColor = Color.FromArgb(100, 100, 100);
            this.lblFileIcon.Location  = new Point(0, 0);
            this.lblFileIcon.Name      = "lblFileIcon";
            this.lblFileIcon.Size      = new Size(64, 64);
            this.lblFileIcon.TabIndex  = 0;
            this.lblFileIcon.Text      = "▶";
            this.lblFileIcon.TextAlign = ContentAlignment.MiddleCenter;

            this._lblLastFile.AutoSize  = false;
            this._lblLastFile.Font      = new Font("Segoe UI", 12F, FontStyle.Bold);
            this._lblLastFile.ForeColor = Color.FromArgb(171, 171, 171);
            this._lblLastFile.Location  = new Point(96, 18);
            this._lblLastFile.Name      = "_lblLastFile";
            this._lblLastFile.Size      = new Size(840, 28);
            this._lblLastFile.TabIndex  = 1;
            this._lblLastFile.Text      = "Sin archivos detectados";

            this.lblFileSubtext.AutoSize  = false;
            this.lblFileSubtext.Font      = new Font("Segoe UI", 9F);
            this.lblFileSubtext.ForeColor = Color.FromArgb(100, 100, 100);
            this.lblFileSubtext.Location  = new Point(96, 52);
            this.lblFileSubtext.Name      = "lblFileSubtext";
            this.lblFileSubtext.Size      = new Size(840, 20);
            this.lblFileSubtext.TabIndex  = 2;
            this.lblFileSubtext.Text      = "Inicia una grabacion para ver los resultados aqui";

            // — 4 botones de acción ————————————————————————————————————————————
            // 4 × 232 + 3 × 8 = 952px  →  x: 24 | 264 | 504 | 744
            this.btnPlay.AccentColor  = Color.FromArgb(0, 120, 212);
            this.btnPlay.ColorStart   = Color.FromArgb(44, 44, 44);
            this.btnPlay.ColorEnd     = Color.FromArgb(56, 56, 56);
            this.btnPlay.CornerRadius = 8;
            this.btnPlay.Cursor       = Cursors.Hand;
            this.btnPlay.FlatStyle    = FlatStyle.Flat;
            this.btnPlay.Font         = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnPlay.ForeColor    = Color.White;
            this.btnPlay.IconFont     = _iconFontMd;
            this.btnPlay.IconText     = "▶";
            this.btnPlay.Location     = new Point(24, 588);
            this.btnPlay.Name         = "btnPlay";
            this.btnPlay.Size         = new Size(232, 150);
            this.btnPlay.TabIndex     = 4;
            this.btnPlay.Text         = "REPRODUCIR";
            this.btnPlay.Click       += new System.EventHandler(this.BtnPlay_Click);

            this.btnClose.AccentColor  = Color.FromArgb(171, 171, 171);
            this.btnClose.ColorStart   = Color.FromArgb(44, 44, 44);
            this.btnClose.ColorEnd     = Color.FromArgb(56, 56, 56);
            this.btnClose.CornerRadius = 8;
            this.btnClose.Cursor       = Cursors.Hand;
            this.btnClose.FlatStyle    = FlatStyle.Flat;
            this.btnClose.Font         = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnClose.ForeColor    = Color.White;
            this.btnClose.IconFont     = _iconFontMd;
            this.btnClose.IconText     = "✕";
            this.btnClose.Location     = new Point(264, 588);
            this.btnClose.Name         = "btnClose";
            this.btnClose.Size         = new Size(232, 150);
            this.btnClose.TabIndex     = 5;
            this.btnClose.Text         = "CERRAR";
            this.btnClose.Click       += new System.EventHandler(this.BtnClose_Click);

            this.btnKeep.AccentColor  = Color.FromArgb(61, 185, 110);
            this.btnKeep.ColorStart   = Color.FromArgb(44, 44, 44);
            this.btnKeep.ColorEnd     = Color.FromArgb(56, 56, 56);
            this.btnKeep.CornerRadius = 8;
            this.btnKeep.Cursor       = Cursors.Hand;
            this.btnKeep.FlatStyle    = FlatStyle.Flat;
            this.btnKeep.Font         = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnKeep.ForeColor    = Color.White;
            this.btnKeep.IconFont     = _iconFontMd;
            this.btnKeep.IconText     = "✓";
            this.btnKeep.Location     = new Point(504, 588);
            this.btnKeep.Name         = "btnKeep";
            this.btnKeep.Size         = new Size(232, 150);
            this.btnKeep.TabIndex     = 6;
            this.btnKeep.Text         = "CONSERVAR";
            this.btnKeep.Click       += new System.EventHandler(this.BtnKeep_Click);

            this.btnDel.AccentColor  = Color.FromArgb(239, 83, 80);
            this.btnDel.ColorStart   = Color.FromArgb(44, 44, 44);
            this.btnDel.ColorEnd     = Color.FromArgb(56, 56, 56);
            this.btnDel.CornerRadius = 8;
            this.btnDel.Cursor       = Cursors.Hand;
            this.btnDel.FlatStyle    = FlatStyle.Flat;
            this.btnDel.Font         = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnDel.ForeColor    = Color.White;
            this.btnDel.IconFont     = _iconFontMd;
            this.btnDel.IconText     = "✗";
            this.btnDel.Location     = new Point(744, 588);
            this.btnDel.Name         = "btnDel";
            this.btnDel.Size         = new Size(232, 150);
            this.btnDel.TabIndex     = 7;
            this.btnDel.Text         = "ELIMINAR";
            this.btnDel.Click       += new System.EventHandler(this.BtnDelete_Click);

            // — Pie de página: espacio en disco ———————————————————————————————
            this.pnlDiskFooter.BackColor = Color.FromArgb(26, 26, 26);
            this.pnlDiskFooter.Location  = new Point(24, 762);
            this.pnlDiskFooter.Name      = "pnlDiskFooter";
            this.pnlDiskFooter.Size      = new Size(952, 100);
            this.pnlDiskFooter.TabIndex  = 8;
            this.pnlDiskFooter.Controls.Add(this.lblDriveName);
            this.pnlDiskFooter.Controls.Add(this.pnlDiskBarBg);
            this.pnlDiskFooter.Controls.Add(this.lblDiskFree);
            this.pnlDiskFooter.Controls.Add(this.btnOpenFolder);

            this.lblDriveName.AutoSize  = false;
            this.lblDriveName.Font      = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblDriveName.ForeColor = Color.FromArgb(171, 171, 171);
            this.lblDriveName.Location  = new Point(16, 24);
            this.lblDriveName.Name      = "lblDriveName";
            this.lblDriveName.Size      = new Size(120, 16);
            this.lblDriveName.TabIndex  = 0;
            this.lblDriveName.Text      = "DISCO";

            this.pnlDiskBarBg.BackColor = Color.FromArgb(48, 48, 48);
            this.pnlDiskBarBg.Location  = new Point(144, 27);
            this.pnlDiskBarBg.Name      = "pnlDiskBarBg";
            this.pnlDiskBarBg.Size      = new Size(652, 10);
            this.pnlDiskBarBg.TabIndex  = 1;
            this.pnlDiskBarBg.Paint    += new PaintEventHandler(this.PnlDiskBarBg_Paint);

            this.lblDiskFree.AutoSize  = false;
            this.lblDiskFree.Font      = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblDiskFree.ForeColor = Color.FromArgb(0, 120, 212);
            this.lblDiskFree.Location  = new Point(804, 22);
            this.lblDiskFree.Name      = "lblDiskFree";
            this.lblDiskFree.Size      = new Size(140, 20);
            this.lblDiskFree.TabIndex  = 2;
            this.lblDiskFree.Text      = "-- GB";
            this.lblDiskFree.TextAlign = ContentAlignment.MiddleRight;

            // — Acceso directo a la carpeta de grabaciones ————————————————————
            this.btnOpenFolder.AccentColor  = Color.FromArgb(0, 120, 212);
            this.btnOpenFolder.ColorStart   = Color.FromArgb(36, 36, 36);
            this.btnOpenFolder.ColorEnd     = Color.FromArgb(36, 36, 36);
            this.btnOpenFolder.CornerRadius = 6;
            this.btnOpenFolder.Cursor       = Cursors.Hand;
            this.btnOpenFolder.FlatStyle    = FlatStyle.Flat;
            this.btnOpenFolder.Font         = new Font("Segoe UI", 9F);
            this.btnOpenFolder.ForeColor    = Color.FromArgb(138, 138, 138);
            this.btnOpenFolder.IconFont     = null;
            this.btnOpenFolder.IconText     = "";
            this.btnOpenFolder.Location     = new Point(16, 52);
            this.btnOpenFolder.Name         = "btnOpenFolder";
            this.btnOpenFolder.Size         = new Size(920, 34);
            this.btnOpenFolder.TabIndex     = 3;
            this.btnOpenFolder.Text         = "→  Sin configurar";
            this.btnOpenFolder.Click       += new System.EventHandler(this.BtnOpenFolder_Click);

            // ─────────────────────────────────────────────────────────────────
            // TAB 1 — OBS CONTROL
            // ─────────────────────────────────────────────────────────────────
            this.tabObs.BackColor = Color.FromArgb(32, 32, 32);
            this.tabObs.Name      = "tabObs";
            this.tabObs.TabIndex  = 1;
            this.tabObs.Text      = "OBS Control";
            this.tabObs.Controls.Add(this.pnlConn);
            this.tabObs.Controls.Add(this._btnConnect);
            this.tabObs.Controls.Add(this._btnDisconnect);
            this.tabObs.Controls.Add(this.sepRemote);
            this.tabObs.Controls.Add(this.lblRemoteSection);
            this.tabObs.Controls.Add(this.btnToggleServer);
            this.tabObs.Controls.Add(this.pnlQrSection);

            this.pnlConn.BackColor = Color.FromArgb(44, 44, 44);
            this.pnlConn.Location  = new Point(24, 20);
            this.pnlConn.Name      = "pnlConn";
            this.pnlConn.Size      = new Size(952, 160);
            this.pnlConn.TabIndex  = 0;
            this.pnlConn.Controls.Add(this.lblObsStatusCaption);
            this.pnlConn.Controls.Add(this._lblObsStatus);

            this.lblObsStatusCaption.AutoSize  = false;
            this.lblObsStatusCaption.Font      = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblObsStatusCaption.ForeColor = Color.FromArgb(171, 171, 171);
            this.lblObsStatusCaption.Location  = new Point(0, 28);
            this.lblObsStatusCaption.Name      = "lblObsStatusCaption";
            this.lblObsStatusCaption.Size      = new Size(952, 18);
            this.lblObsStatusCaption.TabIndex  = 0;
            this.lblObsStatusCaption.Text      = "ESTADO DE CONEXIÓN OBS";
            this.lblObsStatusCaption.TextAlign = ContentAlignment.MiddleCenter;

            this._lblObsStatus.AutoSize  = false;
            this._lblObsStatus.Font      = new Font("Segoe UI", 28F, FontStyle.Bold);
            this._lblObsStatus.ForeColor = Color.FromArgb(171, 171, 171);
            this._lblObsStatus.Location  = new Point(0, 60);
            this._lblObsStatus.Name      = "_lblObsStatus";
            this._lblObsStatus.Size      = new Size(952, 80);
            this._lblObsStatus.TabIndex  = 1;
            this._lblObsStatus.Text      = "Desconectado";
            this._lblObsStatus.TextAlign = ContentAlignment.MiddleCenter;

            // — Conectar / Desconectar —————————————————————————————————————————
            this._btnConnect.AccentColor  = Color.White;
            this._btnConnect.ColorStart   = Color.FromArgb(0, 120, 212);
            this._btnConnect.ColorEnd     = Color.FromArgb(0, 90, 158);
            this._btnConnect.CornerRadius = 8;
            this._btnConnect.Cursor       = Cursors.Hand;
            this._btnConnect.FlatStyle    = FlatStyle.Flat;
            this._btnConnect.Font         = new Font("Segoe UI", 13F, FontStyle.Bold);
            this._btnConnect.ForeColor    = Color.White;
            this._btnConnect.IconFont     = null;
            this._btnConnect.IconText     = "";
            this._btnConnect.Location     = new Point(24, 204);
            this._btnConnect.Name         = "_btnConnect";
            this._btnConnect.Size         = new Size(464, 64);
            this._btnConnect.TabIndex     = 1;
            this._btnConnect.Text         = "Conectar";
            this._btnConnect.Click       += new System.EventHandler(this.BtnConnect_Click);

            this._btnDisconnect.AccentColor  = Color.FromArgb(171, 171, 171);
            this._btnDisconnect.ColorStart   = Color.FromArgb(56, 56, 56);
            this._btnDisconnect.ColorEnd     = Color.FromArgb(48, 48, 48);
            this._btnDisconnect.CornerRadius = 8;
            this._btnDisconnect.Cursor       = Cursors.Hand;
            this._btnDisconnect.Enabled      = false;
            this._btnDisconnect.FlatStyle    = FlatStyle.Flat;
            this._btnDisconnect.Font         = new Font("Segoe UI", 13F, FontStyle.Bold);
            this._btnDisconnect.ForeColor    = Color.FromArgb(171, 171, 171);
            this._btnDisconnect.IconFont     = null;
            this._btnDisconnect.IconText     = "";
            this._btnDisconnect.Location     = new Point(512, 204);
            this._btnDisconnect.Name         = "_btnDisconnect";
            this._btnDisconnect.Size         = new Size(464, 64);
            this._btnDisconnect.TabIndex     = 2;
            this._btnDisconnect.Text         = "Desconectar";
            this._btnDisconnect.Click       += new System.EventHandler(this.BtnDisconnect_Click);

            // — Sección Acceso Remoto ——————————————————————————————————————————
            this.sepRemote.BackColor = Color.FromArgb(64, 64, 64);
            this.sepRemote.Location  = new Point(24, 290);
            this.sepRemote.Name      = "sepRemote";
            this.sepRemote.Size      = new Size(952, 1);
            this.sepRemote.TabIndex  = 3;

            this.lblRemoteSection.AutoSize  = false;
            this.lblRemoteSection.Font      = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblRemoteSection.ForeColor = Color.FromArgb(171, 171, 171);
            this.lblRemoteSection.Location  = new Point(24, 304);
            this.lblRemoteSection.Name      = "lblRemoteSection";
            this.lblRemoteSection.Size      = new Size(480, 16);
            this.lblRemoteSection.TabIndex  = 4;
            this.lblRemoteSection.Text      = "ACCESO REMOTO DESDE MÓVIL";

            this.btnToggleServer.AccentColor  = Color.White;
            this.btnToggleServer.ColorStart   = Color.FromArgb(0, 120, 212);
            this.btnToggleServer.ColorEnd     = Color.FromArgb(0, 90, 158);
            this.btnToggleServer.CornerRadius = 6;
            this.btnToggleServer.Cursor       = Cursors.Hand;
            this.btnToggleServer.FlatStyle    = FlatStyle.Flat;
            this.btnToggleServer.Font         = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnToggleServer.ForeColor    = Color.White;
            this.btnToggleServer.IconFont     = null;
            this.btnToggleServer.IconText     = "";
            this.btnToggleServer.Location     = new Point(732, 296);
            this.btnToggleServer.Name         = "btnToggleServer";
            this.btnToggleServer.Size         = new Size(244, 32);
            this.btnToggleServer.TabIndex     = 5;
            this.btnToggleServer.Text         = "Iniciar servidor";
            this.btnToggleServer.Click       += new System.EventHandler(this.BtnToggleServer_Click);

            // — Panel QR ———————————————————————————————————————————————————————
            // Layout: QR izquierda (228×228) | Info derecha (x=272)
            this.pnlQrSection.BackColor = Color.FromArgb(44, 44, 44);
            this.pnlQrSection.Location  = new Point(24, 342);
            this.pnlQrSection.Name      = "pnlQrSection";
            this.pnlQrSection.Size      = new Size(952, 276);
            this.pnlQrSection.TabIndex  = 6;
            this.pnlQrSection.Controls.Add(this.picQr);
            this.pnlQrSection.Controls.Add(this.lblQrPlaceholder);
            this.pnlQrSection.Controls.Add(this.lblQrTitle);
            this.pnlQrSection.Controls.Add(this.lblQrUrl);
            this.pnlQrSection.Controls.Add(this.lblQrDesc);

            this.picQr.BackColor  = Color.FromArgb(44, 44, 44);
            this.picQr.Location   = new Point(24, 24);
            this.picQr.Name       = "picQr";
            this.picQr.Size       = new Size(228, 228);
            this.picQr.SizeMode   = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picQr.TabIndex   = 0;
            this.picQr.TabStop    = false;
            this.picQr.Visible    = false;

            this.lblQrPlaceholder.AutoSize  = false;
            this.lblQrPlaceholder.Font      = new Font("Segoe UI", 10F);
            this.lblQrPlaceholder.ForeColor = Color.FromArgb(90, 90, 90);
            this.lblQrPlaceholder.Location  = new Point(24, 24);
            this.lblQrPlaceholder.Name      = "lblQrPlaceholder";
            this.lblQrPlaceholder.Size      = new Size(228, 228);
            this.lblQrPlaceholder.TabIndex  = 1;
            this.lblQrPlaceholder.Text      = "Inicia el servidor\npara generar\nel código QR";
            this.lblQrPlaceholder.TextAlign = ContentAlignment.MiddleCenter;

            this.lblQrTitle.AutoSize  = false;
            this.lblQrTitle.Font      = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblQrTitle.ForeColor = Color.White;
            this.lblQrTitle.Location  = new Point(272, 28);
            this.lblQrTitle.Name      = "lblQrTitle";
            this.lblQrTitle.Size      = new Size(660, 32);
            this.lblQrTitle.TabIndex  = 2;
            this.lblQrTitle.Text      = "Panel móvil de OBS Helper";

            this.lblQrUrl.AutoSize  = false;
            this.lblQrUrl.Font      = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblQrUrl.ForeColor = Color.FromArgb(0, 120, 212);
            this.lblQrUrl.Location  = new Point(272, 72);
            this.lblQrUrl.Name      = "lblQrUrl";
            this.lblQrUrl.Size      = new Size(660, 48);
            this.lblQrUrl.TabIndex  = 3;
            this.lblQrUrl.Text      = "Servidor detenido";
            this.lblQrUrl.TextAlign = ContentAlignment.MiddleLeft;

            this.lblQrDesc.AutoSize  = false;
            this.lblQrDesc.Font      = new Font("Segoe UI", 10F);
            this.lblQrDesc.ForeColor = Color.FromArgb(171, 171, 171);
            this.lblQrDesc.Location  = new Point(272, 132);
            this.lblQrDesc.Name      = "lblQrDesc";
            this.lblQrDesc.Size      = new Size(660, 60);
            this.lblQrDesc.TabIndex  = 4;
            this.lblQrDesc.Text      = "Escanea el código QR con tu móvil (misma red WiFi).\n" +
                                       "Podrás controlar OBS desde el navegador del teléfono.";

            // ─────────────────────────────────────────────────────────────────
            // TAB 2 — AJUSTES
            // ─────────────────────────────────────────────────────────────────
            this.tabConfig.BackColor = Color.FromArgb(32, 32, 32);
            this.tabConfig.Name      = "tabConfig";
            this.tabConfig.TabIndex  = 2;
            this.tabConfig.Text      = "Ajustes";
            this.tabConfig.Controls.Add(this.lblObsFolder);
            this.tabConfig.Controls.Add(this._txtObsFolder);
            this.tabConfig.Controls.Add(this.btnBrowseObs);
            this.tabConfig.Controls.Add(this.lblVlcPath);
            this.tabConfig.Controls.Add(this._txtVlcPath);
            this.tabConfig.Controls.Add(this.btnBrowseVlc);
            this.tabConfig.Controls.Add(this.btnDetect);
            this.tabConfig.Controls.Add(this.sepConfig1);
            this.tabConfig.Controls.Add(this.lblWsSection);
            this.tabConfig.Controls.Add(this.lblHost);
            this.tabConfig.Controls.Add(this._txtObsWsHost);
            this.tabConfig.Controls.Add(this.lblPort);
            this.tabConfig.Controls.Add(this._txtObsWsPort);
            this.tabConfig.Controls.Add(this.lblPassword);
            this.tabConfig.Controls.Add(this._txtObsWsPassword);
            this.tabConfig.Controls.Add(this.sepConfig2);
            this.tabConfig.Controls.Add(this.btnSave);

            // Carpeta OBS
            this.lblObsFolder.AutoSize  = false;
            this.lblObsFolder.Font      = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblObsFolder.ForeColor = Color.FromArgb(171, 171, 171);
            this.lblObsFolder.Location  = new Point(24, 24);
            this.lblObsFolder.Name      = "lblObsFolder";
            this.lblObsFolder.Size      = new Size(952, 16);
            this.lblObsFolder.TabIndex  = 0;
            this.lblObsFolder.Text      = "CARPETA DE GRABACIONES OBS";

            this._txtObsFolder.BackColor   = Color.FromArgb(49, 49, 49);
            this._txtObsFolder.BorderStyle = BorderStyle.FixedSingle;
            this._txtObsFolder.Font        = new Font("Segoe UI", 10F);
            this._txtObsFolder.ForeColor   = Color.White;
            this._txtObsFolder.Location    = new Point(24, 46);
            this._txtObsFolder.Name        = "_txtObsFolder";
            this._txtObsFolder.Size        = new Size(820, 28);
            this._txtObsFolder.TabIndex    = 1;

            this.btnBrowseObs.AccentColor  = Color.White;
            this.btnBrowseObs.ColorStart   = Color.FromArgb(56, 56, 56);
            this.btnBrowseObs.ColorEnd     = Color.FromArgb(48, 48, 48);
            this.btnBrowseObs.CornerRadius = 6;
            this.btnBrowseObs.Cursor       = Cursors.Hand;
            this.btnBrowseObs.FlatStyle    = FlatStyle.Flat;
            this.btnBrowseObs.Font         = new Font("Segoe UI", 10F);
            this.btnBrowseObs.ForeColor    = Color.FromArgb(171, 171, 171);
            this.btnBrowseObs.IconFont     = null;
            this.btnBrowseObs.IconText     = "";
            this.btnBrowseObs.Location     = new Point(852, 45);
            this.btnBrowseObs.Name         = "btnBrowseObs";
            this.btnBrowseObs.Size         = new Size(124, 30);
            this.btnBrowseObs.TabIndex     = 2;
            this.btnBrowseObs.Text         = "Examinar";
            this.btnBrowseObs.Click       += new System.EventHandler(this.BtnBrowseObs_Click);

            // Ruta VLC
            this.lblVlcPath.AutoSize  = false;
            this.lblVlcPath.Font      = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblVlcPath.ForeColor = Color.FromArgb(171, 171, 171);
            this.lblVlcPath.Location  = new Point(24, 90);
            this.lblVlcPath.Name      = "lblVlcPath";
            this.lblVlcPath.Size      = new Size(952, 16);
            this.lblVlcPath.TabIndex  = 3;
            this.lblVlcPath.Text      = "RUTA DEL EJECUTABLE DE VLC";

            this._txtVlcPath.BackColor   = Color.FromArgb(49, 49, 49);
            this._txtVlcPath.BorderStyle = BorderStyle.FixedSingle;
            this._txtVlcPath.Font        = new Font("Segoe UI", 10F);
            this._txtVlcPath.ForeColor   = Color.White;
            this._txtVlcPath.Location    = new Point(24, 112);
            this._txtVlcPath.Name        = "_txtVlcPath";
            this._txtVlcPath.Size        = new Size(820, 28);
            this._txtVlcPath.TabIndex    = 4;

            this.btnBrowseVlc.AccentColor  = Color.White;
            this.btnBrowseVlc.ColorStart   = Color.FromArgb(56, 56, 56);
            this.btnBrowseVlc.ColorEnd     = Color.FromArgb(48, 48, 48);
            this.btnBrowseVlc.CornerRadius = 6;
            this.btnBrowseVlc.Cursor       = Cursors.Hand;
            this.btnBrowseVlc.FlatStyle    = FlatStyle.Flat;
            this.btnBrowseVlc.Font         = new Font("Segoe UI", 10F);
            this.btnBrowseVlc.ForeColor    = Color.FromArgb(171, 171, 171);
            this.btnBrowseVlc.IconFont     = null;
            this.btnBrowseVlc.IconText     = "";
            this.btnBrowseVlc.Location     = new Point(852, 111);
            this.btnBrowseVlc.Name         = "btnBrowseVlc";
            this.btnBrowseVlc.Size         = new Size(124, 30);
            this.btnBrowseVlc.TabIndex     = 5;
            this.btnBrowseVlc.Text         = "Examinar";
            this.btnBrowseVlc.Click       += new System.EventHandler(this.BtnBrowseVlc_Click);

            this.btnDetect.AccentColor  = Color.FromArgb(0, 120, 212);
            this.btnDetect.ColorStart   = Color.FromArgb(44, 44, 44);
            this.btnDetect.ColorEnd     = Color.FromArgb(44, 44, 44);
            this.btnDetect.CornerRadius = 6;
            this.btnDetect.Cursor       = Cursors.Hand;
            this.btnDetect.FlatStyle    = FlatStyle.Flat;
            this.btnDetect.Font         = new Font("Segoe UI", 9F);
            this.btnDetect.ForeColor    = Color.FromArgb(171, 171, 171);
            this.btnDetect.IconFont     = null;
            this.btnDetect.IconText     = "";
            this.btnDetect.Location     = new Point(24, 150);
            this.btnDetect.Name         = "btnDetect";
            this.btnDetect.Size         = new Size(300, 32);
            this.btnDetect.TabIndex     = 6;
            this.btnDetect.Text         = "Detectar VLC automaticamente";
            this.btnDetect.Click       += new System.EventHandler(this.BtnDetectVlc_Click);

            // Sección WebSocket
            this.sepConfig1.BackColor = Color.FromArgb(64, 64, 64);
            this.sepConfig1.Location  = new Point(24, 200);
            this.sepConfig1.Name      = "sepConfig1";
            this.sepConfig1.Size      = new Size(952, 1);
            this.sepConfig1.TabIndex  = 7;

            this.lblWsSection.AutoSize  = false;
            this.lblWsSection.Font      = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblWsSection.ForeColor = Color.FromArgb(0, 120, 212);
            this.lblWsSection.Location  = new Point(24, 214);
            this.lblWsSection.Name      = "lblWsSection";
            this.lblWsSection.Size      = new Size(952, 16);
            this.lblWsSection.TabIndex  = 8;
            this.lblWsSection.Text      = "WEBSOCKET OBS";

            this.lblHost.AutoSize  = false;
            this.lblHost.Font      = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblHost.ForeColor = Color.FromArgb(171, 171, 171);
            this.lblHost.Location  = new Point(24, 240);
            this.lblHost.Name      = "lblHost";
            this.lblHost.Size      = new Size(60, 16);
            this.lblHost.TabIndex  = 9;
            this.lblHost.Text      = "HOST";

            this._txtObsWsHost.BackColor   = Color.FromArgb(49, 49, 49);
            this._txtObsWsHost.BorderStyle = BorderStyle.FixedSingle;
            this._txtObsWsHost.Font        = new Font("Segoe UI", 10F);
            this._txtObsWsHost.ForeColor   = Color.White;
            this._txtObsWsHost.Location    = new Point(24, 260);
            this._txtObsWsHost.Name        = "_txtObsWsHost";
            this._txtObsWsHost.Size        = new Size(460, 28);
            this._txtObsWsHost.TabIndex    = 10;

            this.lblPort.AutoSize  = false;
            this.lblPort.Font      = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblPort.ForeColor = Color.FromArgb(171, 171, 171);
            this.lblPort.Location  = new Point(500, 240);
            this.lblPort.Name      = "lblPort";
            this.lblPort.Size      = new Size(80, 16);
            this.lblPort.TabIndex  = 11;
            this.lblPort.Text      = "PUERTO";

            this._txtObsWsPort.BackColor   = Color.FromArgb(49, 49, 49);
            this._txtObsWsPort.BorderStyle = BorderStyle.FixedSingle;
            this._txtObsWsPort.Font        = new Font("Segoe UI", 10F);
            this._txtObsWsPort.ForeColor   = Color.White;
            this._txtObsWsPort.Location    = new Point(500, 260);
            this._txtObsWsPort.Name        = "_txtObsWsPort";
            this._txtObsWsPort.Size        = new Size(476, 28);
            this._txtObsWsPort.TabIndex    = 12;

            this.lblPassword.AutoSize  = false;
            this.lblPassword.Font      = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblPassword.ForeColor = Color.FromArgb(171, 171, 171);
            this.lblPassword.Location  = new Point(24, 304);
            this.lblPassword.Name      = "lblPassword";
            this.lblPassword.Size      = new Size(952, 16);
            this.lblPassword.TabIndex  = 13;
            this.lblPassword.Text      = "CONTRASEÑA WEBSOCKET";

            this._txtObsWsPassword.BackColor    = Color.FromArgb(49, 49, 49);
            this._txtObsWsPassword.BorderStyle  = BorderStyle.FixedSingle;
            this._txtObsWsPassword.Font         = new Font("Segoe UI", 10F);
            this._txtObsWsPassword.ForeColor    = Color.White;
            this._txtObsWsPassword.Location     = new Point(24, 324);
            this._txtObsWsPassword.Name         = "_txtObsWsPassword";
            this._txtObsWsPassword.PasswordChar = '*';
            this._txtObsWsPassword.Size         = new Size(952, 28);
            this._txtObsWsPassword.TabIndex     = 14;

            this.sepConfig2.BackColor = Color.FromArgb(64, 64, 64);
            this.sepConfig2.Location  = new Point(24, 370);
            this.sepConfig2.Name      = "sepConfig2";
            this.sepConfig2.Size      = new Size(952, 1);
            this.sepConfig2.TabIndex  = 15;

            this.btnSave.AccentColor  = Color.White;
            this.btnSave.ColorStart   = Color.FromArgb(0, 120, 212);
            this.btnSave.ColorEnd     = Color.FromArgb(0, 90, 158);
            this.btnSave.CornerRadius = 8;
            this.btnSave.Cursor       = Cursors.Hand;
            this.btnSave.FlatStyle    = FlatStyle.Flat;
            this.btnSave.Font         = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.btnSave.ForeColor    = Color.White;
            this.btnSave.IconFont     = null;
            this.btnSave.IconText     = "";
            this.btnSave.Location     = new Point(24, 386);
            this.btnSave.Name         = "btnSave";
            this.btnSave.Size         = new Size(952, 56);
            this.btnSave.TabIndex     = 16;
            this.btnSave.Text         = "Guardar configuracion";
            this.btnSave.Click       += new System.EventHandler(this.BtnSave_Click);

            // ── MainForm ──────────────────────────────────────────────────────
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode       = AutoScaleMode.Font;
            this.BackColor           = Color.FromArgb(32, 32, 32);
            this.ClientSize          = new Size(1008, 985);
            this.Font                = new Font("Segoe UI", 9F);
            this.FormBorderStyle     = FormBorderStyle.FixedSingle;
            this.MaximizeBox         = false;
            this.MaximumSize         = new Size(1024, 1024);
            this.MinimumSize         = new Size(1024, 1024);
            this.Name                = "MainForm";
            this.StartPosition       = FormStartPosition.CenterScreen;
            this.Text                = "OBS Helper";
            this.Controls.Add(this._tabControl);
            this.Controls.Add(this.strip);

            this.strip.ResumeLayout(false);
            this.strip.PerformLayout();
            this._tabControl.ResumeLayout(false);
            this.tabRecording.ResumeLayout(false);
            this.pnlStatusCard.ResumeLayout(false);
            this.pnlFileCard.ResumeLayout(false);
            this.pnlFileIcon.ResumeLayout(false);
            this.pnlDiskFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picQr)).EndInit();
            this.tabObs.ResumeLayout(false);
            this.pnlConn.ResumeLayout(false);
            this.tabConfig.ResumeLayout(false);
            this.tabConfig.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // ── Campos ────────────────────────────────────────────────────────────
        private Font _iconFontLg, _iconFontMd, _tabIconFont, _tabLabelFont;

        private StatusStrip          strip;
        private ToolStripStatusLabel _statusLabel;
        private TabControl           _tabControl;
        private TabPage              tabRecording, tabObs, tabConfig;

        // Grabacion
        private Panel          pnlStatusCard;
        private Label          lblSessionCaption;
        private Label          _lblRecordStatus;
        private GradientButton _btnStartRecord;
        private GradientButton _btnStopRecord;
        private Panel          pnlFileCard;
        private Panel          pnlFileIcon;
        private Label          lblFileIcon;
        private Label          _lblLastFile;
        private Label          lblFileSubtext;
        private GradientButton btnPlay, btnClose, btnKeep, btnDel;
        private Panel          pnlDiskFooter;
        private Panel          pnlDiskBarBg;
        private Label          lblDriveName;
        private Label          lblDiskFree;
        private GradientButton btnOpenFolder;

        // OBS Control
        private Panel                           pnlConn;
        private Label                           lblObsStatusCaption;
        private Label                           _lblObsStatus;
        private GradientButton                  _btnConnect;
        private GradientButton                  _btnDisconnect;
        private Panel                           sepRemote;
        private Label                           lblRemoteSection;
        private GradientButton                  btnToggleServer;
        private Panel                           pnlQrSection;
        private System.Windows.Forms.PictureBox picQr;
        private Label                           lblQrPlaceholder;
        private Label                           lblQrTitle;
        private Label                           lblQrUrl;
        private Label                           lblQrDesc;

        // Ajustes
        private Label          lblObsFolder;
        private TextBox        _txtObsFolder;
        private GradientButton btnBrowseObs;
        private Label          lblVlcPath;
        private TextBox        _txtVlcPath;
        private GradientButton btnBrowseVlc;
        private GradientButton btnDetect;
        private Panel          sepConfig1;
        private Label          lblWsSection;
        private Label          lblHost;
        private TextBox        _txtObsWsHost;
        private Label          lblPort;
        private TextBox        _txtObsWsPort;
        private Label          lblPassword;
        private TextBox        _txtObsWsPassword;
        private Panel          sepConfig2;
        private GradientButton btnSave;
    }
}
