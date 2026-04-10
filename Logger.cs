using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ObsHelper
{
    public static class Logger
    {
        private static readonly string LogPath =
            Path.Combine(Application.StartupPath, "obshelper.log");

        private static readonly object _lock = new object();

        // ── API pública ───────────────────────────────────────────────────────

        public static void Info (string msg) => Write("INFO ", msg);
        public static void Warn (string msg) => Write("WARN ", msg);
        public static void Error(string msg) => Write("ERROR", msg);
        public static void Error(string msg, Exception ex) =>
            Write("ERROR", msg + Environment.NewLine
                + "  " + ex.GetType().Name + ": " + ex.Message
                + (ex.InnerException != null ? " → " + ex.InnerException.Message : string.Empty)
                + Environment.NewLine
                + "  StackTrace: " + ex.StackTrace?.Replace(Environment.NewLine, Environment.NewLine + "  "));

        public static void Debug(string msg) => Write("DEBUG", msg);

        /// <summary>Marca el inicio de sesión con una línea de separación.</summary>
        public static void SessionStart()
        {
            lock (_lock)
            {
                // Rotar el log si supera 2 MB para que no crezca indefinidamente
                try
                {
                    var info = new FileInfo(LogPath);
                    if (info.Exists && info.Length > 2 * 1024 * 1024)
                    {
                        string backup = Path.ChangeExtension(LogPath, ".old.log");
                        if (File.Exists(backup)) File.Delete(backup);
                        File.Move(LogPath, backup);
                    }
                }
                catch { }

                File.AppendAllText(LogPath,
                    Environment.NewLine
                    + "══════════════════════════════════════════════════" + Environment.NewLine
                    + $"  Sesión iniciada: {DateTime.Now:yyyy-MM-dd HH:mm:ss}" + Environment.NewLine
                    + "══════════════════════════════════════════════════" + Environment.NewLine,
                    Encoding.UTF8);
            }
        }

        // ── Privado ───────────────────────────────────────────────────────────

        private static void Write(string level, string msg)
        {
            string line = $"[{DateTime.Now:HH:mm:ss.fff}] [{level}] {msg}";
            lock (_lock)
            {
                try { File.AppendAllText(LogPath, line + Environment.NewLine, Encoding.UTF8); }
                catch { /* no bloquear la app si falla el log */ }
            }
        }
    }
}
