using System;
using System.IO;

namespace ObsHelper
{
    public class SettingsManager
    {
        private readonly string _iniPath;

        public string ObsFolder      { get; set; }
        public string VlcPath        { get; set; }
        public string ObsWsHost      { get; set; }
        public int    ObsWsPort      { get; set; }
        public string ObsWsPassword  { get; set; }
        public int    WebServerPort  { get; set; }

        public SettingsManager(string iniPath)
        {
            _iniPath      = iniPath;
            ObsFolder     = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
            VlcPath       = DetectVlc() ?? @"C:\Program Files\VideoLAN\VLC\vlc.exe";
            ObsWsHost     = "localhost";
            ObsWsPort     = 4455;
            ObsWsPassword = string.Empty;
            WebServerPort = 8080;
        }

        public void Load()
        {
            if (!File.Exists(_iniPath)) return;

            foreach (var line in File.ReadAllLines(_iniPath))
            {
                int idx = line.IndexOf('=');
                if (idx < 1) continue;
                string key = line.Substring(0, idx).Trim();
                string val = line.Substring(idx + 1).Trim();

                if      (key == "obs-folder")     ObsFolder     = val;
                else if (key == "vlc-path")       VlcPath       = val;
                else if (key == "obs-ws-host")    ObsWsHost     = val;
                else if (key == "obs-ws-port")    { if (int.TryParse(val, out int p)) ObsWsPort = p; }
                else if (key == "obs-ws-password") ObsWsPassword = val;
                else if (key == "web-server-port") { if (int.TryParse(val, out int wp)) WebServerPort = wp; }
            }
        }

        public void Save()
        {
            File.WriteAllLines(_iniPath, new[]
            {
                "obs-folder="      + ObsFolder,
                "vlc-path="        + VlcPath,
                "obs-ws-host="     + ObsWsHost,
                "obs-ws-port="     + ObsWsPort,
                "obs-ws-password=" + ObsWsPassword,
                "web-server-port=" + WebServerPort
            });
        }

        public static string DetectVlc()
        {
            string[] candidates =
            {
                @"C:\Program Files\VideoLAN\VLC\vlc.exe",
                @"C:\Program Files (x86)\VideoLAN\VLC\vlc.exe"
            };
            foreach (var p in candidates)
                if (File.Exists(p)) return p;
            return null;
        }
    }
}
