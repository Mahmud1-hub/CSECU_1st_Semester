using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Versioning;
using System.Windows;
using System.Windows.Markup;

[assembly: AssemblyTitle("MD Reader")]
[assembly: AssemblyProduct("MD Reader")]
[assembly: AssemblyDescription("Lightweight native Markdown reader")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: TargetFramework(".NETFramework,Version=v4.8", FrameworkDisplayName = ".NET Framework 4.8")]

namespace MdReader
{
    static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            // Developer checks (no window): which formulas WpfMath can draw.
            if (args.Length >= 3 && args[0] == "--tex-check") return Tex.CheckFile(args[1], args[2]);

            var app = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("MdReader.Styles.xaml"))
                app.Resources = (ResourceDictionary)XamlReader.Load(s);
            app.DispatcherUnhandledException += (o, e) =>
            {
                e.Handled = true;
                MessageBox.Show(e.Exception.Message + "\n\n" + e.Exception.GetType().Name, "MD Reader", MessageBoxButton.OK, MessageBoxImage.Warning);
            };

            // --snapshot <file.md> <out.png> [light|dark] [width height] [anchor] [find]
            if (args.Length >= 3 && args[0] == "--snapshot")
            {
                var st = Settings.InMemory();
                if (args.Length > 3) st.Set("theme", args[3]);
                st.Set("zoom", 100);
                var w = new MainWindow(st, args[1], true);
                w.WindowStartupLocation = WindowStartupLocation.Manual;
                w.Left = -30000; w.Top = 0;
                w.ShowInTaskbar = false; w.ShowActivated = false;
                if (args.Length > 5) { w.Width = double.Parse(args[4], CultureInfo.InvariantCulture); w.Height = double.Parse(args[5], CultureInfo.InvariantCulture); }
                w.WindowState = WindowState.Normal;
                w.Snapshot(args[2], args.Length > 6 ? args[6] : null, args.Length > 7 ? args[7] : null);
                return app.Run(w);
            }

            string path = args.Length > 0 ? args[0] : null;
            return app.Run(new MainWindow(Settings.Load(), path, false));
        }
    }

    /// <summary>key=value settings in %APPDATA%\MdReader\settings.ini.</summary>
    sealed class Settings
    {
        readonly Dictionary<string, string> d = new Dictionary<string, string>();
        string path;

        public static Settings InMemory() { return new Settings(); }

        public static Settings Load()
        {
            var s = new Settings();
            s.path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MdReader", "settings.ini");
            try
            {
                foreach (string line in File.ReadAllLines(s.path))
                {
                    int i = line.IndexOf('=');
                    if (i > 0) s.d[line.Substring(0, i)] = line.Substring(i + 1);
                }
            }
            catch { }
            return s;
        }

        public string Get(string key, string def)
        {
            string v;
            return d.TryGetValue(key, out v) ? v : def;
        }

        public double GetD(string key, double def)
        {
            double v;
            return double.TryParse(Get(key, ""), NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v : def;
        }

        public void Set(string key, object value)
        {
            d[key] = Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        public void Save()
        {
            if (path == null) return;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllLines(path, d.Select(kv => kv.Key + "=" + kv.Value));
            }
            catch { }
        }
    }
}
