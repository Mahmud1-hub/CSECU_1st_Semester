// Reads the programme's own Markdown files (ATTENDANCE, schedule/week-NN, SYLLABUS §3, error logs,
// GRADEBOOK, the day plan) and turns them into numbers. Nothing here writes to the repo.
// C# 5 only: this is compiled by the csc.exe that ships with .NET Framework 4.8.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Dashboard
{
    public class Subject
    {
        public string Key, Name, Sub, Dark, Light, HeadingPrefix;
        public string[] Folders;
        public char[] UnitPrefixes;
        public int WeekDone, WeekTotal, UnitsDone, UnitsTotal, Mistakes;
    }

    public class DayRec
    {
        public int Day, Block, FocusMin;
        public string Date, Weekday, Subjects, Goal, Status, Why;
        public double Credit;
        public bool Reported;
    }

    public class GradeRec { public string Date, Item, Course, Score; }

    public class WeekInfo
    {
        public string Name, File;
        public string Due;
        public int Number, Done, Total, ExtrasDone, ExtrasTotal;
    }

    public class RepoData
    {
        public string Root;
        public DateTime Today;
        public string TodayIso;
        public DayRec TodayRec;
        public List<DayRec> Days = new List<DayRec>();
        public List<Subject> Subjects = new List<Subject>();
        public List<WeekInfo> Weeks = new List<WeekInfo>();
        public WeekInfo CurrentWeek;
        public List<GradeRec> Grades = new List<GradeRec>();
        public Dictionary<string, string> Running = new Dictionary<string, string>();
        public int Streak, BestStreak, FocusWeekMin, FocusTotalMin, DaysHeld, DaysToDue;
        public double PresentEq;
        public string PlanTitle, PlanSubjects, PlanPdf, Purpose;
        public List<string> PlanGoals = new List<string>();
        public string BlockNote;

        static readonly Regex DateRx = new Regex(@"\d{4}-\d{2}-\d{2}");
        static readonly Regex UnitRx = new Regex(@"\b([ICTEDML])-(\d+)\.(\d+)\b");

        public static List<Subject> SubjectList()
        {
            // Display order and colours are a validated categorical palette (dataviz validator: all checks pass,
            // dark surface #14161c). Folder icons use the same hues.
            return new List<Subject> {
                S("CSE111", "CSE 111", "Intro CS",  "#338ced", "#257de0", "CSE 111", new[]{"CSE_111"}, new[]{'I'}),
                S("EEE",    "EEE",     "121 + 122", "#e76624", "#f47230", "EEE",     new[]{"EEE_121","EEE_122"}, new[]{'E','L'}),
                S("CSE116", "CSE 116", "Tools",     "#00a888", "#00b894", "CSE 116", new[]{"CSE_116"}, new[]{'T'}),
                S("MAT133", "MAT 133", "Discrete",  "#d28e05", "#f2a600", "MAT 133", new[]{"MAT_133"}, new[]{'D'}),
                S("C",      "C",       "113 + 114", "#e24d8b", "#ee7fac", "C (",     new[]{"CSE_113","CSE_114"}, new[]{'C'}),
                S("MAT135", "MAT 135", "Calculus",  "#0aac23", "#008a17", "MAT 135", new[]{"MAT_135"}, new[]{'M'}),
            };
        }

        static Subject S(string k, string n, string sub, string d, string l, string h, string[] f, char[] u)
        {
            return new Subject { Key = k, Name = n, Sub = sub, Dark = d, Light = l, HeadingPrefix = h, Folders = f, UnitPrefixes = u };
        }

        public static DateTime StudyToday()
        {
            // A study day runs 04:00 → 03:59, so a late-night report still belongs to "today".
            return DateTime.Now.AddHours(-4).Date;
        }

        public static RepoData Load(string root)
        {
            var d = new RepoData();
            d.Root = root;
            d.Today = StudyToday();
            d.TodayIso = d.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            d.Subjects = SubjectList();
            d.ReadAttendance();
            d.ReadWeeks();
            d.ReadUnits();
            d.ReadMistakes();
            d.ReadGrades();
            d.ReadPlan();
            d.ReadPurpose();
            d.Compute();
            return d;
        }

        string Read(string rel)
        {
            string p = Path.Combine(Root, rel);
            return File.Exists(p) ? File.ReadAllText(p, Encoding.UTF8) : "";
        }

        static string[] Cells(string line)
        {
            var parts = line.Trim().Trim('|').Split('|');
            for (int i = 0; i < parts.Length; i++) parts[i] = parts[i].Trim();
            return parts;
        }

        // ---------- ATTENDANCE.md ----------
        void ReadAttendance()
        {
            var lines = Read("ATTENDANCE.md").Replace("\r", "").Split('\n');
            Dictionary<string, int> map = null;
            for (int i = 0; i < lines.Length; i++)
            {
                string ln = lines[i];
                if (!ln.StartsWith("|")) { continue; }
                if (i + 1 < lines.Length && lines[i + 1].StartsWith("|---"))
                {
                    var h = Cells(ln);
                    map = new Dictionary<string, int>();
                    for (int c = 0; c < h.Length; c++)
                    {
                        string key = h[c].ToLowerInvariant();
                        if (key.StartsWith("day")) map["day"] = c;
                        else if (key.StartsWith("date")) map["date"] = c;
                        else if (key.StartsWith("subject")) map["subj"] = c;
                        else if (key.StartsWith("mini")) map["goal"] = c;
                        else if (key.StartsWith("focus")) map["focus"] = c;
                        else if (key.StartsWith("status")) map["status"] = c;
                        else if (key.StartsWith("why") || key.StartsWith("note")) map["why"] = c;
                    }
                    if (!(map.ContainsKey("day") && map.ContainsKey("date") && map.ContainsKey("status"))) map = null;
                    i++; // skip the |---| row
                    continue;
                }
                if (map == null) continue;
                var cells = Cells(ln);
                int day;
                if (cells.Length <= map["status"] || !int.TryParse(cells[map["day"]], out day)) continue;
                var dm = DateRx.Match(cells[map["date"]]);
                if (!dm.Success) continue;
                var r = new DayRec();
                r.Day = day;
                r.Date = dm.Value;
                DateTime dt = DateTime.ParseExact(r.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                r.Weekday = dt.ToString("ddd", CultureInfo.InvariantCulture);
                r.Block = day <= 21 ? 1 : day <= 42 ? 2 : 3;
                r.Subjects = Get(cells, map, "subj");
                r.Goal = Get(cells, map, "goal");
                r.Why = Get(cells, map, "why");
                r.FocusMin = ParseMinutes(Get(cells, map, "focus"));
                string st = cells[map["status"]];
                r.Status = "";
                if (st.IndexOf("Present", StringComparison.OrdinalIgnoreCase) >= 0) { r.Status = "Present"; r.Credit = 1; }
                else if (st.IndexOf("Partial", StringComparison.OrdinalIgnoreCase) >= 0) { r.Status = "Partial"; r.Credit = 0.5; }
                else if (st.IndexOf("Absent", StringComparison.OrdinalIgnoreCase) >= 0) { r.Status = "Absent"; r.Credit = 0; }
                r.Reported = r.Status != "";
                Days.Add(r);
            }
            Days = Days.OrderBy(x => x.Day).ToList();
            TodayRec = Days.FirstOrDefault(x => x.Date == TodayIso);
        }

        static string Get(string[] cells, Dictionary<string, int> map, string k)
        {
            int c;
            if (!map.TryGetValue(k, out c) || c >= cells.Length) return "";
            return cells[c];
        }

        public static int ParseMinutes(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0;
            double total = 0; bool unit = false;
            foreach (Match m in Regex.Matches(s, @"(\d+(?:\.\d+)?)\s*(h|hr|hrs|hours?)\b", RegexOptions.IgnoreCase))
            { total += double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) * 60; unit = true; }
            foreach (Match m in Regex.Matches(s, @"(\d+)\s*(min|mins|minutes|m)\b", RegexOptions.IgnoreCase))
            { total += int.Parse(m.Groups[1].Value); unit = true; }
            if (!unit)
                foreach (Match m in Regex.Matches(s, @"\d+")) total += int.Parse(m.Value);
            return (int)Math.Round(total);
        }

        // ---------- schedule/week-NN.md ----------
        void ReadWeeks()
        {
            string dir = Path.Combine(Root, "schedule", "src");
            if (!Directory.Exists(dir)) return;
            foreach (var f in Directory.GetFiles(dir, "week-*.md").OrderBy(x => x))
            {
                var w = new WeekInfo();
                w.File = f;
                var nm = Regex.Match(Path.GetFileName(f), @"week-(\d+)");
                w.Number = nm.Success ? int.Parse(nm.Groups[1].Value) : 0;
                w.Name = "Week " + w.Number;
                string text = File.ReadAllText(f, Encoding.UTF8).Replace("\r", "");
                var lines = text.Split('\n');
                var due = Regex.Match(text, @"^duedate:\s*(\d{4}-\d{2}-\d{2})", RegexOptions.Multiline);
                w.Due = due.Success ? due.Groups[1].Value : "";
                Weeks.Add(w);
            }
            // The current week: the first one whose due date has not passed.
            CurrentWeek = Weeks.FirstOrDefault(x => x.Due != "" && string.CompareOrdinal(x.Due, TodayIso) >= 0)
                          ?? Weeks.LastOrDefault();
            if (CurrentWeek == null) return;
            Subject cur = null; bool extras = false;
            foreach (var raw in File.ReadAllText(CurrentWeek.File, Encoding.UTF8).Replace("\r", "").Split('\n'))
            {
                if (raw.StartsWith("## "))
                {
                    string h = raw.Substring(3);
                    cur = Subjects.FirstOrDefault(s => h.StartsWith(s.HeadingPrefix));
                    extras = cur == null;
                    continue;
                }
                bool row = raw.StartsWith("| ✅") || raw.StartsWith("| ⬜") || raw.StartsWith("- ✅") || raw.StartsWith("- ⬜");
                if (!row) continue;
                bool done = raw.IndexOf('✅') >= 0 && (raw.IndexOf('⬜') < 0 || raw.IndexOf('✅') < raw.IndexOf('⬜'));
                if (cur != null) { cur.WeekTotal++; if (done) cur.WeekDone++; }
                else if (extras) { CurrentWeek.ExtrasTotal++; if (done) CurrentWeek.ExtrasDone++; }
            }
            CurrentWeek.Total = Subjects.Sum(s => s.WeekTotal) + CurrentWeek.ExtrasTotal;
            CurrentWeek.Done = Subjects.Sum(s => s.WeekDone) + CurrentWeek.ExtrasDone;
        }

        // ---------- syllabus units (SYLLABUS §3) vs. ticks in all week lists ----------
        void ReadUnits()
        {
            var all = new HashSet<string>();
            foreach (var ln in Read("SYLLABUS.md").Replace("\r", "").Split('\n'))
            {
                var m = Regex.Match(ln, @"^\|\s*\d\s*\|\s*([ICTEDM]-\d+\.\d+)\s*\|");
                if (m.Success) all.Add(m.Groups[1].Value);
            }
            var seenDone = new HashSet<string>(); var seenOpen = new HashSet<string>();
            foreach (var w in Weeks)
                foreach (var raw in File.ReadAllText(w.File, Encoding.UTF8).Replace("\r", "").Split('\n'))
                {
                    if (!(raw.StartsWith("| ✅") || raw.StartsWith("| ⬜"))) continue;
                    var cells = Cells(raw);
                    if (cells.Length < 2) continue;
                    bool done = cells[0].Contains("✅");
                    foreach (Match m in UnitRx.Matches(cells[1]))
                        (done ? seenDone : seenOpen).Add(m.Value);
                }
            foreach (var s in Subjects)
            {
                s.UnitsTotal = all.Count(u => s.UnitPrefixes.Contains(u[0]));
                s.UnitsDone = all.Count(u => s.UnitPrefixes.Contains(u[0]) && seenDone.Contains(u) && !seenOpen.Contains(u));
            }
        }

        void ReadMistakes()
        {
            foreach (var s in Subjects)
                foreach (var f in s.Folders)
                    foreach (var ln in Read(Path.Combine(f, "sessions", "error-log.md")).Replace("\r", "").Split('\n'))
                        if (Regex.IsMatch(ln, @"^\|\s*\d{4}-\d{2}-\d{2}")) s.Mistakes++;
        }

        void ReadGrades()
        {
            var lines = Read("GRADEBOOK.md").Replace("\r", "").Split('\n');
            bool log = false;
            Dictionary<string, int> map = null;
            for (int i = 0; i < lines.Length; i++)
            {
                string ln = lines[i];
                if (ln.StartsWith("## ")) { log = ln.StartsWith("## Item log"); map = null; continue; }
                if (!ln.StartsWith("|")) continue;
                if (i + 1 < lines.Length && lines[i + 1].StartsWith("|---"))
                {
                    var h = Cells(ln); map = new Dictionary<string, int>();
                    for (int c = 0; c < h.Length; c++) map[h[c].ToLowerInvariant()] = c;
                    i++; continue;
                }
                if (map == null) continue;
                var cells = Cells(ln);
                if (log)
                {
                    int ci; string score = map.TryGetValue("score", out ci) && ci < cells.Length ? cells[ci] : "";
                    if (!Regex.IsMatch(score, @"\d")) continue;
                    Grades.Add(new GradeRec {
                        Date = cells[0], Item = cells.Length > 1 ? cells[1] : "",
                        Course = cells.Length > 2 ? cells[2] : "", Score = score });
                }
                else
                {
                    int rc;
                    if (map.TryGetValue("running %", out rc) && rc < cells.Length && Regex.IsMatch(cells[rc], @"\d"))
                        Running[cells[0]] = cells[rc];
                }
            }
        }

        void ReadPlan()
        {
            if (TodayRec == null) return;
            string rel = Path.Combine("schedule", "src", string.Format("day-{0:00}.md", TodayRec.Day));
            string text = Read(rel);
            if (text == "") return;
            string pdf = Path.Combine(Root, "schedule", string.Format("day-{0:00}.pdf", TodayRec.Day));
            PlanPdf = File.Exists(pdf) ? pdf : Path.Combine(Root, rel);
            var lines = text.Replace("\r", "").Split('\n');
            var ttl = Regex.Match(text, @"^title:\s*(.+)$", RegexOptions.Multiline);
            var when = Regex.Match(text, @"^left:\s*(.+)$", RegexOptions.Multiline);
            PlanTitle = ttl.Success ? ttl.Groups[1].Value.Trim() + (when.Success ? " · " + when.Groups[1].Value.Trim() : "") : lines[0].TrimStart('#', ' ');
            // Layout since 2026-12-14: "**Today: C, then MAT 135**" and an "At a glance" table whose
            // "By tonight you can" row holds one goal per subject column.
            var today = Regex.Match(text, @"\*\*Today:\s*(.+?)\*\*");
            if (today.Success) PlanSubjects = today.Groups[1].Value.Trim();
            string[] head = null;
            foreach (var ln in lines)
            {
                if (!ln.StartsWith("|")) continue;
                var cells = Cells(ln);
                if (head == null && cells.Length > 1 && cells[0] == "" && cells[1].Length > 0) { head = cells; continue; }
                if (head != null && cells.Length > 1 && cells[0].StartsWith("By tonight", StringComparison.OrdinalIgnoreCase))
                {
                    for (int c = 1; c < cells.Length && c < head.Length; c++)
                    {
                        string name = head[c];
                        int dot = name.IndexOf('·'); if (dot >= 0) name = name.Substring(dot + 1);
                        int par = name.IndexOf('('); if (par > 0) name = name.Substring(0, par);
                        PlanGoals.Add(name.Trim() + ": " + cells[c].Replace("*", ""));
                    }
                    break;
                }
            }
            if (PlanSubjects == null)
            {   // older layout: subjects after the last "·" of the title, goals as bold numbered items
                var parts = PlanTitle.Split('·');
                PlanSubjects = parts[parts.Length - 1].Trim();
            }
            if (PlanGoals.Count == 0)
            {
                bool inGoal = false;
                foreach (var ln in lines)
                {
                    if (ln.StartsWith("## ")) { inGoal = ln.IndexOf("mini-goal", StringComparison.OrdinalIgnoreCase) >= 0; continue; }
                    if (!inGoal) continue;
                    var m = Regex.Match(ln, @"^\d+\.\s+\*\*(.+?)\*\*");
                    if (m.Success) PlanGoals.Add(m.Groups[1].Value.Replace("*", "").Trim());
                }
            }
        }

        void ReadPurpose()
        {
            foreach (var ln in Read("PURPOSE.md").Replace("\r", "").Split('\n'))
                if (ln.StartsWith("> ")) { Purpose = ln.Substring(2).Replace("*", "").Trim(); return; }
        }

        void Compute()
        {
            var past = Days.Where(x => string.CompareOrdinal(x.Date, TodayIso) <= 0).ToList();
            int cur = 0;
            foreach (var r in past)
            {
                if (r.Date == TodayIso && !r.Reported) break;           // today is not over yet
                if (r.Reported && r.Credit > 0) { cur++; BestStreak = Math.Max(BestStreak, cur); }
                else cur = 0;                                           // absent, or a past day nobody reported
            }
            Streak = cur;
            DaysHeld = Days.Count(x => x.Reported);
            PresentEq = Days.Where(x => x.Reported).Sum(x => x.Credit);
            FocusTotalMin = Days.Sum(x => x.FocusMin);
            if (CurrentWeek != null && CurrentWeek.Due != "")
            {
                int i = Weeks.IndexOf(CurrentWeek);
                string from = i > 0 && Weeks[i - 1].Due != "" ? Weeks[i - 1].Due : "0000";
                FocusWeekMin = Days.Where(x => string.CompareOrdinal(x.Date, from) > 0
                                            && string.CompareOrdinal(x.Date, CurrentWeek.Due) <= 0).Sum(x => x.FocusMin);
                DaysToDue = (int)(DateTime.ParseExact(CurrentWeek.Due, "yyyy-MM-dd", CultureInfo.InvariantCulture) - Today).TotalDays;
            }
            int block = TodayRec != null ? TodayRec.Block : 1;
            var inBlock = Days.Where(x => x.Block == block).ToList();
            if (inBlock.Count > 0)
            {
                double need = 0.75 * inBlock.Count - inBlock.Where(x => x.Reported).Sum(x => x.Credit);
                int left = inBlock.Count(x => !x.Reported);
                BlockNote = need <= 0
                    ? string.Format("Block {0}: the 75% line is already safe.", block)
                    : string.Format(CultureInfo.InvariantCulture, "Block {0}: {1:0.##} more present days needed out of the {2} left.", block, need, left);
            }
        }

        public static string Hm(int min)
        {
            if (min <= 0) return "0m";
            if (min < 60) return min + "m";
            return string.Format("{0}h {1:00}m", min / 60, min % 60);
        }
    }
}
