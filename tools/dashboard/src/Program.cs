// Dashboard.exe: greets you when you open the programme folder, closes the day after /inbox, writes stats.html.
//   --watch              stay in the background; the first time each day that E:\1st_Semester is opened in
//                        File Explorer, show the morning flyout (started at logon by install.ps1)
//   --morning [--once]   show the morning flyout (--once: only if it has not been shown today)
//   --evening            show the closing flyout (the inbox run calls this after the attendance verdict)
//   --stats              write stats.html at the repo root and open it in the default browser
//   --json               print the computed numbers (for checking)
//   --detach             start a copy of itself with the other arguments and return at once (for hooks)
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Threading;

namespace Dashboard
{
    public static class Program
    {
        static string Exe { get { return Assembly.GetExecutingAssembly().Location; } }
        static string BinDir { get { return Path.GetDirectoryName(Exe); } }
        static string ToolDir { get { return Path.GetFullPath(Path.Combine(BinDir, "..")); } }
        public static string Root { get { return Path.GetFullPath(Path.Combine(BinDir, "..", "..", "..")); } }
        static string StateFile { get { return Path.Combine(BinDir, "state.txt"); } }

        [STAThread]
        public static int Main(string[] args)
        {
            var a = new HashSet<string>(args.Select(x => x.ToLowerInvariant()));
            if (a.Contains("--detach"))
            {
                var rest = string.Join(" ", args.Where(x => !x.Equals("--detach", StringComparison.OrdinalIgnoreCase)));
                Process.Start(new ProcessStartInfo(Exe, rest) { UseShellExecute = false, WorkingDirectory = Root });
                return 0;
            }
            if (!File.Exists(Path.Combine(Root, "SYLLABUS.md"))) { MessageBox.Show("Programme folder not found from " + Exe); return 1; }

            if (a.Contains("--json")) { Console.WriteLine(Json(RepoData.Load(Root))); return 0; }
            if (a.Contains("--stats")) { OpenStats(RepoData.Load(Root)); return 0; }

            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            if (a.Contains("--watch")) return Watch(app);
            if (a.Contains("--evening")) { ShowOne(app, true); return 0; }
            if (a.Contains("--once") && ReadState("morning") == RepoData.StudyToday().ToString("yyyy-MM-dd")) return 0;
            ShowOne(app, false);
            return 0;
        }

        // ---------------- flyouts ----------------
        static void ShowOne(Application app, bool evening)
        {
            var w = MakeFlyout(evening);
            w.Closed += (s, e) => app.Shutdown();
            w.Show();
            app.Run();
        }

        static Flyout MakeFlyout(bool evening)
        {
            var d = RepoData.Load(Root);
            string today = d.TodayIso;
            if (evening) WriteState("evening", today);
            else
            {
                WriteState("morning", today);
                // Snapshot the week's ticks, so the evening flyout can say how many were ticked today.
                if (d.CurrentWeek != null) WriteState("ticks", today + "|" + d.CurrentWeek.Number + "|" + d.CurrentWeek.Done);
            }
            var q = PickQuote(evening);
            try { WriteStats(d); } catch { }
            return new Flyout(d, evening, q[0], q[1], () => OpenStats(RepoData.Load(Root)));
        }

        public static int TickedToday(RepoData d)
        {
            var s = ReadState("ticks");
            if (s == null || d.CurrentWeek == null) return -1;
            var p = s.Split('|');
            int week, done;
            if (p.Length != 3 || p[0] != d.TodayIso || !int.TryParse(p[1], out week) || week != d.CurrentWeek.Number
                || !int.TryParse(p[2], out done)) return -1;
            return Math.Max(0, d.CurrentWeek.Done - done);
        }

        // ---------------- the folder watcher ----------------
        static int Watch(Application app)
        {
            bool fresh;
            var mutex = new Mutex(true, "Local\\FirstSemesterDashboardWatcher", out fresh);
            if (!fresh) return 0;                       // already running
            string want = "file:///" + Root.Replace('\\', '/').TrimEnd('/');
            Flyout open = null;
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            timer.Tick += (s, e) => {
                if (open != null) return;
                string today = RepoData.StudyToday().ToString("yyyy-MM-dd");
                if (ReadState("morning") == today) return;
                if (!ExplorerShows(want)) return;
                try
                {
                    open = MakeFlyout(false);
                    open.Closed += (x, y) => { open = null; };
                    open.Show();
                }
                catch { open = null; }
            };
            timer.Start();
            app.Run();
            GC.KeepAlive(mutex);
            return 0;
        }

        static bool ExplorerShows(string wantUrl)
        {
            try
            {
                var t = Type.GetTypeFromProgID("Shell.Application");
                dynamic shell = Activator.CreateInstance(t);
                foreach (dynamic w in shell.Windows())
                {
                    string url = "";
                    try { url = (string)w.LocationURL; } catch { }
                    if (string.IsNullOrEmpty(url)) continue;
                    url = Uri.UnescapeDataString(url).Replace('\\', '/');
                    if (url.Equals(wantUrl, StringComparison.OrdinalIgnoreCase)
                        || url.StartsWith(wantUrl + "/", StringComparison.OrdinalIgnoreCase)) return true;
                }
            }
            catch { }
            return false;
        }

        // ---------------- quotes ----------------
        static string[] PickQuote(bool evening)
        {
            var list = new List<string[]>();
            string f = Path.Combine(ToolDir, "quotes.txt");
            if (File.Exists(f))
                foreach (var ln in File.ReadAllLines(f, Encoding.UTF8))
                {
                    var l = ln.Trim();
                    if (l == "" || l.StartsWith("#")) continue;
                    int i = l.LastIndexOf(" — ", StringComparison.Ordinal);
                    if (i > 0) list.Add(new[] { l.Substring(0, i).Trim(), l.Substring(i + 3).Trim() });
                }
            if (list.Count == 0) return new[] { "What I cannot create, I do not understand.", "Richard Feynman" };
            var day = RepoData.StudyToday();
            int n = (int)(day - new DateTime(2026, 1, 1)).TotalDays;
            int idx = ((n * 37 + (evening ? 11 : 0)) % list.Count + list.Count) % list.Count;
            return list[idx];
        }

        // ---------------- stats page ----------------
        static string StatsPath { get { return Path.Combine(Root, "stats.html"); } }

        static void OpenStats(RepoData d)
        {
            WriteStats(d);
            try { Process.Start(new ProcessStartInfo(StatsPath) { UseShellExecute = true }); } catch { }
        }

        static void WriteStats(RepoData d)
        {
            string tpl = File.ReadAllText(Path.Combine(ToolDir, "stats-template.html"), Encoding.UTF8);
            string json = Json(d).Replace("</", "<\\/");
            File.WriteAllText(StatsPath, tpl.Replace("/*__DATA__*/null", json), new UTF8Encoding(false));
        }

        static string Json(RepoData d)
        {
            var o = new Dictionary<string, object>();
            o["generated"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            o["today"] = d.TodayIso;
            o["todayDay"] = d.TodayRec != null ? (object)d.TodayRec.Day : null;
            o["streak"] = d.Streak; o["bestStreak"] = d.BestStreak;
            o["daysHeld"] = d.DaysHeld; o["presentEq"] = d.PresentEq;
            o["focusWeekMin"] = d.FocusWeekMin; o["focusTotalMin"] = d.FocusTotalMin;
            o["blockNote"] = d.BlockNote; o["purpose"] = d.Purpose;
            o["plan"] = new Dictionary<string, object> { { "title", d.PlanTitle }, { "subjects", d.PlanSubjects }, { "goals", d.PlanGoals } };
            if (d.CurrentWeek != null)
                o["week"] = new Dictionary<string, object> {
                    { "number", d.CurrentWeek.Number }, { "due", d.CurrentWeek.Due }, { "daysToDue", d.DaysToDue },
                    { "done", d.CurrentWeek.Done }, { "total", d.CurrentWeek.Total },
                    { "extrasDone", d.CurrentWeek.ExtrasDone }, { "extrasTotal", d.CurrentWeek.ExtrasTotal } };
            o["subjects"] = d.Subjects.Select(s => new Dictionary<string, object> {
                { "key", s.Key }, { "name", s.Name }, { "sub", s.Sub }, { "dark", s.Dark }, { "light", s.Light },
                { "weekDone", s.WeekDone }, { "weekTotal", s.WeekTotal }, { "unitsDone", s.UnitsDone },
                { "unitsTotal", s.UnitsTotal }, { "mistakes", s.Mistakes } }).ToList();
            o["days"] = d.Days.Select(r => new Dictionary<string, object> {
                { "day", r.Day }, { "date", r.Date }, { "wd", r.Weekday }, { "block", r.Block }, { "subjects", r.Subjects },
                { "goal", r.Goal }, { "focus", r.FocusMin }, { "status", r.Status }, { "credit", r.Credit },
                { "reported", r.Reported }, { "why", r.Why } }).ToList();
            o["grades"] = d.Grades.Select(g => new Dictionary<string, object> {
                { "date", g.Date }, { "item", g.Item }, { "course", g.Course }, { "score", g.Score } }).ToList();
            o["running"] = d.Running;
            return new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(o);
        }

        // ---------------- tiny state file (bin/state.txt, local only) ----------------
        static string ReadState(string key)
        {
            try
            {
                if (!File.Exists(StateFile)) return null;
                foreach (var ln in File.ReadAllLines(StateFile))
                    if (ln.StartsWith(key + "=")) return ln.Substring(key.Length + 1);
            }
            catch { }
            return null;
        }

        static void WriteState(string key, string value)
        {
            try
            {
                var lines = File.Exists(StateFile) ? File.ReadAllLines(StateFile).Where(l => !l.StartsWith(key + "=")).ToList() : new List<string>();
                lines.Add(key + "=" + value);
                File.WriteAllLines(StateFile, lines);
            }
            catch { }
        }
    }
}
