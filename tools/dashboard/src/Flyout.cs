// The morning and evening flyouts: a borderless, rounded, dark card that grows in at the centre of the screen.
using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace Dashboard
{
    public class Flyout : Window
    {
        static readonly FontFamily Display = new FontFamily("Segoe UI Variable Display, Segoe UI");
        static readonly FontFamily TextFont = new FontFamily("Segoe UI Variable Text, Segoe UI");
        static readonly FontFamily Icons = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets");
        const string Ink = "#F2F4F8", Ink2 = "#A3AABB", Ink3 = "#6E7587", Card = "#1D212B", Line = "#2C3240";
        // status palette (reserved; always shown with an icon and a label)
        const string Good = "#0aac23", Warn = "#fbb315", Crit = "#dc3c3d";

        readonly RepoData d;
        readonly bool evening;
        readonly Action openStats;
        readonly TranslateTransform slide = new TranslateTransform(0, 14);
        readonly ScaleTransform grow = new ScaleTransform(0.94, 0.94);

        public Flyout(RepoData data, bool isEvening, string quote, string author, Action onStats)
        {
            d = data; evening = isEvening; openStats = onStats;
            Title = evening ? "Day wrapped" : "Good morning";
            WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent;
            ResizeMode = ResizeMode.NoResize; ShowInTaskbar = true; Topmost = true;
            Width = 448; SizeToContent = SizeToContent.Height;
            FontFamily = TextFont; UseLayoutRounding = true;
            TextOptions.SetTextFormattingMode(this, TextFormattingMode.Ideal);

            var card = new Border {
                Margin = new Thickness(22), CornerRadius = new CornerRadius(20), Padding = new Thickness(24, 20, 24, 20),
                BorderThickness = new Thickness(1), BorderBrush = Brush("#323848"),
                Background = new LinearGradientBrush(C("#1E2330"), C("#12141B"), new Point(0, 0), new Point(0.4, 1)),
                Effect = new DropShadowEffect { BlurRadius = 34, ShadowDepth = 8, Direction = 270, Opacity = 0.55, Color = Colors.Black },
                RenderTransform = new TransformGroup { Children = { grow, slide } }, RenderTransformOrigin = new Point(0.5, 0.5), Opacity = 0
            };
            var stack = new StackPanel();
            card.Child = stack;
            Content = card;

            stack.Children.Add(TopRow());
            if (evening) BuildEvening(stack, quote, author); else BuildMorning(stack, quote, author);
            stack.Children.Add(Buttons());

            MouseLeftButtonDown += (s, e) => { if (e.ButtonState == MouseButtonState.Pressed) try { DragMove(); } catch { } };
            KeyDown += (s, e) => { if (e.Key == Key.Escape) CloseAnimated(); };
            Loaded += (s, e) => {
                // Centre of the screen (work area, so the taskbar never covers it).
                var wa = SystemParameters.WorkArea;
                Left = wa.Left + (wa.Width - ActualWidth) / 2;
                Top = wa.Top + Math.Max(0, (wa.Height - ActualHeight) / 2);
                var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
                var pop = new BackEase { EasingMode = EasingMode.EaseOut, Amplitude = 0.35 };
                var dur = TimeSpan.FromMilliseconds(460);
                card.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300)) { EasingFunction = ease });
                grow.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.94, 1, dur) { EasingFunction = pop });
                grow.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.94, 1, dur) { EasingFunction = pop });
                slide.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(14, 0, dur) { EasingFunction = ease });
                Activate();
                // Stay readable, but stop sitting above everything after a few seconds.
                var t = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(4) };
                t.Tick += (a, b) => { t.Stop(); Topmost = false; };
                t.Start();
            };
            cardRef = card;
        }
        readonly Border cardRef;

        // ---------------- sections ----------------
        UIElement TopRow()
        {
            var g = new Grid { Margin = new Thickness(0, 0, 0, 14) };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var brand = Txt("1ST SEMESTER  ·  REBUILD", 10.5, Ink3, FontWeights.SemiBold);
            brand.VerticalAlignment = VerticalAlignment.Center;
            g.Children.Add(brand);
            string pillText = d.TodayRec != null
                ? string.Format("Day {0}  ·  W{1:00}", d.TodayRec.Day, d.CurrentWeek != null ? d.CurrentWeek.Number : 0)
                : (d.CurrentWeek != null ? string.Format("W{0:00}", d.CurrentWeek.Number) : "Rest day");
            var pill = new Border { CornerRadius = new CornerRadius(10), Background = Brush("#262C3A"), Padding = new Thickness(10, 3, 10, 4),
                Child = Txt(pillText, 11, Ink2, FontWeights.SemiBold), VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(pill, 1); g.Children.Add(pill);
            var close = IconButton("", "Close (Esc)");
            close.Margin = new Thickness(8, 0, -6, 0);
            close.Click += (s, e) => CloseAnimated();
            Grid.SetColumn(close, 2); g.Children.Add(close);
            return g;
        }

        void BuildMorning(StackPanel p, string quote, string author)
        {
            int h = DateTime.Now.Hour;
            string hello = h < 4 ? "Still up?" : h < 12 ? "Good morning" : h < 17 ? "Good afternoon" : "Good evening";
            p.Children.Add(Txt(hello, 30, Ink, FontWeights.SemiBold, Display));
            p.Children.Add(Mg(Txt(DateTime.Now.ToString("dddd, d MMMM yyyy", CultureInfo.InvariantCulture), 13, Ink2), 0, 2, 0, 16));
            p.Children.Add(QuoteBlock(quote, author));
            if (!string.IsNullOrEmpty(d.Purpose))
            {
                p.Children.Add(Label("YOUR WHY"));
                p.Children.Add(Mg(Wrap(d.Purpose, 13.5, Ink), 0, 2, 0, 14));
            }
            p.Children.Add(Tiles(
                Tile(d.Streak.ToString(), d.Streak == 1 ? "day streak" : "day streak", "best " + d.BestStreak, ""),
                Tile(AttendancePct(), "attendance", string.Format(CultureInfo.InvariantCulture, "{0:0.#} of {1} days", d.PresentEq, d.DaysHeld), ""),
                Tile(RepoData.Hm(d.FocusWeekMin), "week focus", "total " + RepoData.Hm(d.FocusTotalMin), "")));
            p.Children.Add(WeekCard());
            p.Children.Add(TodayCard());
        }

        void BuildEvening(StackPanel p, string quote, string author)
        {
            var r = d.TodayRec;
            p.Children.Add(Txt(r != null ? string.Format("Day {0}, wrapped", r.Day) : "Day wrapped", 30, Ink, FontWeights.SemiBold, Display));
            p.Children.Add(Mg(Txt(DateTime.Now.ToString("dddd, d MMMM yyyy", CultureInfo.InvariantCulture), 13, Ink2), 0, 2, 0, 16));
            p.Children.Add(Verdict(r));
            int ticked = Program.TickedToday(d);
            p.Children.Add(Tiles(
                Tile(RepoData.Hm(r != null ? r.FocusMin : 0), "focus today", "week " + RepoData.Hm(d.FocusWeekMin), ""),
                Tile(d.Streak.ToString(), "day streak", "best " + d.BestStreak, ""),
                Tile(ticked >= 0 ? "+" + ticked : "—", "ticked today", d.CurrentWeek != null ? string.Format("{0}/{1} this week", d.CurrentWeek.Done, d.CurrentWeek.Total) : "", "")));
            p.Children.Add(WeekCard());
            p.Children.Add(QuoteBlock(quote, author));
            p.Children.Add(Mg(Wrap("Rest well. Tomorrow, ask Claude: “what’s on today’s plate?”", 12.5, Ink3), 0, 0, 0, 14));
        }

        UIElement QuoteBlock(string quote, string author)
        {
            var g = new Grid { Margin = new Thickness(0, 0, 0, 16) };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(3) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var bar = new Border { CornerRadius = new CornerRadius(2),
                Background = new LinearGradientBrush(C("#338ced"), C("#e24d8b"), 90) };
            g.Children.Add(bar);
            var s = new StackPanel { Margin = new Thickness(14, 2, 0, 2) };
            var q = Wrap("“" + quote + "”", 14.5, "#E4E7EF");
            q.FontStyle = FontStyles.Italic; q.LineHeight = 21;
            s.Children.Add(q);
            s.Children.Add(Mg(Txt("— " + author, 12, Ink2), 0, 6, 0, 0));
            Grid.SetColumn(s, 1); g.Children.Add(s);
            return g;
        }

        UIElement Verdict(DayRec r)
        {
            string status = r != null && r.Reported ? r.Status : "";
            string col = status == "Present" ? Good : status == "Partial" ? Warn : status == "Absent" ? Crit : Ink3;
            string icon = status == "Present" ? "" : status == "Partial" ? "" : status == "Absent" ? "" : "";
            string label = status == "" ? "Not reported yet" : status;
            var b = new Border { CornerRadius = new CornerRadius(14), Background = Brush(Card), BorderBrush = Brush(Line),
                BorderThickness = new Thickness(1), Padding = new Thickness(14, 12, 14, 12), Margin = new Thickness(0, 0, 0, 12) };
            var s = new StackPanel();
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            var badge = new Border { Width = 28, Height = 28, CornerRadius = new CornerRadius(14), Background = Brush(col) };
            badge.Child = new TextBlock { Text = icon, FontFamily = Icons, FontSize = 13, Foreground = Brush("#0E1015"),
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            row.Children.Add(badge);
            var lt = Txt(label, 18, Ink, FontWeights.SemiBold, Display); lt.Margin = new Thickness(10, 0, 0, 0);
            lt.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(lt);
            if (r != null && r.Credit > 0 && status != "")
            {
                var cr = Txt(r.Credit == 1 ? "  counts 1" : "  counts ½", 12, Ink2); cr.VerticalAlignment = VerticalAlignment.Center;
                row.Children.Add(cr);
            }
            s.Children.Add(row);
            string why = r != null && status != "" ? r.Why : "Drop your work and your case in inbox/, then type /inbox.";
            if (!string.IsNullOrEmpty(why)) s.Children.Add(Mg(Wrap(Trim(why, 220), 12.5, Ink2), 0, 8, 0, 0));
            b.Child = s;
            return b;
        }

        UIElement Tiles(params UIElement[] tiles)
        {
            var g = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            for (int i = 0; i < tiles.Length; i++)
            {
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                var t = (FrameworkElement)tiles[i];
                t.Margin = new Thickness(i == 0 ? 0 : 5, 0, i == tiles.Length - 1 ? 0 : 5, 0);
                Grid.SetColumn(t, i); g.Children.Add(t);
            }
            return g;
        }

        UIElement Tile(string big, string label, string sub, string icon)
        {
            var b = new Border { CornerRadius = new CornerRadius(14), Background = Brush(Card), BorderBrush = Brush(Line),
                BorderThickness = new Thickness(1), Padding = new Thickness(12, 10, 12, 10) };
            var s = new StackPanel();
            var top = new DockPanel();
            var ic = new TextBlock { Text = icon, FontFamily = Icons, FontSize = 12, Foreground = Brush(Ink3), VerticalAlignment = VerticalAlignment.Center };
            DockPanel.SetDock(ic, Dock.Right); top.Children.Add(ic);
            top.Children.Add(Txt(label, 11, Ink2));
            s.Children.Add(top);
            s.Children.Add(Mg(Txt(big, 24, Ink, FontWeights.SemiBold, Display), 0, 2, 0, 0));
            s.Children.Add(Txt(sub, 11, Ink3));
            b.Child = s;
            return b;
        }

        UIElement WeekCard()
        {
            var b = new Border { CornerRadius = new CornerRadius(14), Background = Brush(Card), BorderBrush = Brush(Line),
                BorderThickness = new Thickness(1), Padding = new Thickness(14, 12, 14, 12), Margin = new Thickness(0, 0, 0, 12) };
            var s = new StackPanel();
            var w = d.CurrentWeek;
            if (w == null) { s.Children.Add(Txt("No week list yet.", 13, Ink2)); b.Child = s; return b; }
            var head = new DockPanel();
            string dueText = DueText(w);
            var right = Txt(dueText, 11.5, d.DaysToDue <= 1 ? Warn : Ink2);
            DockPanel.SetDock(right, Dock.Right); head.Children.Add(right);
            head.Children.Add(Txt(w.Name.ToUpperInvariant(), 11, Ink2, FontWeights.SemiBold));
            s.Children.Add(head);
            double pct = w.Total > 0 ? (double)w.Done / w.Total : 0;
            var big = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 4, 0, 6) };
            big.Children.Add(Txt(Math.Round(pct * 100) + "%", 22, Ink, FontWeights.SemiBold, Display));
            var cnt = Txt(string.Format("  {0} of {1} items", w.Done, w.Total), 12, Ink2); cnt.VerticalAlignment = VerticalAlignment.Bottom;
            cnt.Margin = new Thickness(0, 0, 0, 4);
            big.Children.Add(cnt);
            s.Children.Add(big);
            s.Children.Add(Bar(pct, new LinearGradientBrush(C("#338ced"), C("#9887ef"), 0), 6));
            var grid = new Grid { Margin = new Thickness(0, 10, 0, 0) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var subs = d.Subjects;
            for (int i = 0; i < subs.Count; i++)
            {
                if (i % 2 == 0) grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                var row = SubjectRow(subs[i]);
                Grid.SetRow(row, i / 2); Grid.SetColumn(row, i % 2 == 0 ? 0 : 2);
                grid.Children.Add(row);
            }
            s.Children.Add(grid);
            b.Child = s;
            return b;
        }

        FrameworkElement SubjectRow(Subject sub)
        {
            var s = new StackPanel { Margin = new Thickness(0, 4, 0, 4) };
            var head = new DockPanel();
            var c = Txt(string.Format("{0}/{1}", sub.WeekDone, sub.WeekTotal), 11, Ink2);
            DockPanel.SetDock(c, Dock.Right); head.Children.Add(c);
            var name = new StackPanel { Orientation = Orientation.Horizontal };
            name.Children.Add(new Ellipse { Width = 7, Height = 7, Fill = Brush(sub.Dark), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 1, 6, 0) });
            name.Children.Add(Txt(sub.Name, 12, Ink));
            head.Children.Add(name);
            s.Children.Add(head);
            s.Children.Add(Mg(Bar(sub.WeekTotal > 0 ? (double)sub.WeekDone / sub.WeekTotal : 0, Brush(sub.Dark), 4), 0, 4, 0, 0));
            return s;
        }

        UIElement TodayCard()
        {
            var b = new Border { CornerRadius = new CornerRadius(14), Padding = new Thickness(14, 12, 14, 12), Margin = new Thickness(0, 0, 0, 14),
                Background = new LinearGradientBrush(C("#22283A"), C("#1B1F2B"), 0), BorderBrush = Brush("#343C55"), BorderThickness = new Thickness(1) };
            var s = new StackPanel();
            s.Children.Add(Label("TODAY'S PLATE"));
            if (!string.IsNullOrEmpty(d.PlanSubjects))
            {
                s.Children.Add(Mg(Txt(d.PlanSubjects, 16, Ink, FontWeights.SemiBold, Display), 0, 0, 0, 4));
                foreach (var gl in d.PlanGoals.Take(2))
                {
                    var row = new DockPanel { Margin = new Thickness(0, 3, 0, 0) };
                    var dot = Txt("•", 12.5, Ink3); dot.Margin = new Thickness(0, 0, 8, 0); dot.VerticalAlignment = VerticalAlignment.Top;
                    row.Children.Add(dot); row.Children.Add(Wrap(Trim(gl, 120), 12.5, Ink2));
                    s.Children.Add(row);
                }
            }
            else
            {
                s.Children.Add(Wrap("Not planned yet. Ask Claude: “what’s on today’s plate?”", 13, Ink2));
            }
            if (!string.IsNullOrEmpty(d.BlockNote)) s.Children.Add(Mg(Txt(d.BlockNote, 11, Ink3), 0, 8, 0, 0));
            b.Child = s;
            return b;
        }

        UIElement Buttons()
        {
            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Button first;
            if (!evening && !string.IsNullOrEmpty(d.PlanPdf))
            {
                first = Btn("Open today's plan", false);
                first.Click += (s, e) => Open(d.PlanPdf);
            }
            else
            {
                first = Btn("Open the folder", false);
                first.Click += (s, e) => Open(d.Root);
            }
            g.Children.Add(first);
            var stats = Btn("Detailed stats", true);
            stats.Click += (s, e) => { if (openStats != null) openStats(); };
            Grid.SetColumn(stats, 2); g.Children.Add(stats);
            return g;
        }

        // ---------------- helpers ----------------
        string AttendancePct()
        {
            return d.DaysHeld > 0 ? Math.Round(100 * d.PresentEq / d.DaysHeld) + "%" : "—";
        }

        string DueText(WeekInfo w)
        {
            if (w.Due == "") return "";
            var due = DateTime.ParseExact(w.Due, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            string left = d.DaysToDue == 0 ? "due tonight" : d.DaysToDue == 1 ? "1 day left" : d.DaysToDue < 0 ? "overdue" : d.DaysToDue + " days left";
            return "due " + due.ToString("ddd d MMM", CultureInfo.InvariantCulture) + "  ·  " + left;
        }

        static void Open(string path)
        {
            try { Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); } catch { }
        }

        void CloseAnimated()
        {
            var ease = new CubicEase { EasingMode = EasingMode.EaseIn };
            var a = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(180)) { EasingFunction = ease };
            a.Completed += (s, e) => Close();
            cardRef.BeginAnimation(OpacityProperty, a);
            grow.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(1, 0.96, TimeSpan.FromMilliseconds(180)) { EasingFunction = ease });
            grow.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(1, 0.96, TimeSpan.FromMilliseconds(180)) { EasingFunction = ease });
        }

        static string Trim(string s, int n) { return s.Length <= n ? s : s.Substring(0, n - 1).TrimEnd() + "…"; }
        static Color C(string hex) { return (Color)ColorConverter.ConvertFromString(hex); }
        static SolidColorBrush Brush(string hex) { var b = new SolidColorBrush(C(hex)); b.Freeze(); return b; }

        static TextBlock Txt(string text, double size, string color, FontWeight? weight = null, FontFamily family = null)
        {
            var t = new TextBlock { Text = text, FontSize = size, Foreground = Brush(color) };
            if (weight.HasValue) t.FontWeight = weight.Value;
            if (family != null) t.FontFamily = family;
            return t;
        }
        static TextBlock Wrap(string text, double size, string color)
        {
            var t = Txt(text, size, color); t.TextWrapping = TextWrapping.Wrap; return t;
        }
        static TextBlock Label(string text)
        {
            var t = Txt(text, 10.5, Ink3, FontWeights.SemiBold); t.Margin = new Thickness(0, 0, 0, 4); return t;
        }
        static T Mg<T>(T e, double l, double t, double r, double b) where T : FrameworkElement
        {
            e.Margin = new Thickness(l, t, r, b); return e;
        }

        static FrameworkElement Bar(double frac, Brush fill, double h)
        {
            frac = Math.Max(0, Math.Min(1, frac));
            var g = new Grid { Height = h };
            g.Children.Add(new Border { CornerRadius = new CornerRadius(h / 2), Background = Brush("#2A3040") });
            if (frac > 0)
            {
                var inner = new Grid();
                inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(frac, GridUnitType.Star) });
                inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1 - frac, GridUnitType.Star) });
                inner.Children.Add(new Border { CornerRadius = new CornerRadius(h / 2), Background = fill, MinWidth = h });
                g.Children.Add(inner);
            }
            return g;
        }

        Button IconButton(string glyph, string tip)
        {
            var b = Btn(glyph, false);
            b.FontFamily = Icons; b.FontSize = 10; b.Width = 28; b.Height = 28; b.Padding = new Thickness(0); b.ToolTip = tip;
            b.Tag = "round";
            return b;
        }

        static Button Btn(string text, bool primary)
        {
            var b = new Button { Content = text, Cursor = Cursors.Hand, Height = 40, FontSize = 13, FontWeight = FontWeights.SemiBold,
                Foreground = Brush(primary ? "#FFFFFF" : Ink), Focusable = false };
            Brush normal = primary ? (Brush)new LinearGradientBrush(C("#2F7BE0"), C("#7A5CE6"), 0) : Brush("#262B38");
            Brush hover = primary ? (Brush)new LinearGradientBrush(C("#3C89EE"), C("#8A6EF0"), 0) : Brush("#313748");
            var tpl = new ControlTemplate(typeof(Button));
            var bd = new FrameworkElementFactory(typeof(Border), "bd");
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(12));
            bd.SetValue(Border.BackgroundProperty, normal);
            var cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;
            var trig = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            trig.Setters.Add(new Setter(Border.BackgroundProperty, hover, "bd"));
            tpl.Triggers.Add(trig);
            b.Template = tpl;
            return b;
        }
    }
}
