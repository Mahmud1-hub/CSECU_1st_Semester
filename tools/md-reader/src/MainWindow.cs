using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace MdReader
{
    sealed class MainWindow : Window
    {
        const double BaseFont = 16;
        static readonly string[] MdExt = { ".md", ".markdown", ".mdown", ".mkd" };
        static readonly HashSet<string> SkipDirs = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { ".git", "node_modules", "bin", "obj", "packages", ".vs", "__pycache__" };

        readonly Settings S;
        readonly bool snapshotMode;
        Theme theme;

        FlowDocumentScrollViewer viewer;
        TreeView fileTree;
        ListBox tocList, searchList;
        TextBox searchBox, findBox;
        TextBlock searchStatus, findCount, pathLabel, statusLabel;
        Button backBtn, fwdBtn, zoomBtn;
        Button[] sideTabs;
        FrameworkElement[] sidePanes;
        ColumnDefinition sideCol;
        GridSplitter splitter;
        Border sidebar, findBar;

        string rootDir, currentFile, currentText;
        MdRenderer renderer;
        FlowDocument doc;

        sealed class Loc { public string File; public double Offset; }
        readonly List<Loc> history = new List<Loc>();
        int hist = -1;

        FileSystemWatcher watcher;
        readonly DispatcherTimer reloadTimer, treeTimer, findTimer, searchTimer;
        readonly List<TextRange> matches = new List<TextRange>();
        int matchIdx = -1;
        bool suppressFindTimer, suppressTreeSelect;
        readonly Dictionary<string, TreeViewItem> treeIndex = new Dictionary<string, TreeViewItem>(StringComparer.OrdinalIgnoreCase);
        readonly List<string> allMd = new List<string>();
        CancellationTokenSource searchCts;
        double sideWidth;

        public MainWindow(Settings settings, string startPath, bool snapshot)
        {
            S = settings;
            snapshotMode = snapshot;
            theme = S.Get("theme", "light") == "dark" ? Theme.Dark() : Theme.Light();
            theme.Apply(Application.Current.Resources);

            Title = "MD Reader";
            Width = S.GetD("w", 1240); Height = S.GetD("h", 820);
            double left = S.GetD("x", double.NaN), top = S.GetD("y", double.NaN);
            if (!double.IsNaN(left) && !double.IsNaN(top) && left > SystemParameters.VirtualScreenLeft - 50
                && top > SystemParameters.VirtualScreenTop - 50 && left < SystemParameters.VirtualScreenWidth - 100)
            { WindowStartupLocation = WindowStartupLocation.Manual; Left = left; Top = top; }
            else WindowStartupLocation = WindowStartupLocation.CenterScreen;
            if (S.Get("max", "0") == "1") WindowState = WindowState.Maximized;
            MinWidth = 520; MinHeight = 360;
            UseLayoutRounding = true;
            AllowDrop = true;
            SetResourceReference(BackgroundProperty, "BgBrush");

            reloadTimer = Timer(250, () => { if (currentFile != null) { RenderCurrent(true); Status("Reloaded " + DateTime.Now.ToString("HH:mm:ss")); } });
            treeTimer = Timer(700, BuildTree);
            findTimer = Timer(250, () => FindApply(findBox.Text, 0, true));
            searchTimer = Timer(300, () => RunSearch(searchBox.Text));

            BuildUi();

            SourceInitialized += (s, e) => ApplyTitleBar();
            Closing += OnClosing;
            Drop += OnDrop;

            Loaded += (s, e) => Start(startPath);
        }

        DispatcherTimer Timer(int ms, Action a)
        {
            var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(ms) };
            t.Tick += (s, e) => { t.Stop(); a(); };
            return t;
        }

        // ================================================================ UI

        void BuildUi()
        {
            var dock = new DockPanel();
            dock.SetResourceReference(Panel.BackgroundProperty, "BgBrush");
            Content = dock;

            // ---- toolbar
            var bar = new Border { BorderThickness = new Thickness(0, 0, 0, 1), Padding = new Thickness(6, 4, 6, 4) };
            bar.SetResourceReference(Border.BackgroundProperty, "PanelBrush");
            bar.SetResourceReference(Border.BorderBrushProperty, "LineBrush");
            DockPanel.SetDock(bar, Dock.Top);
            dock.Children.Add(bar);
            var barDock = new DockPanel();
            bar.Child = barDock;

            var leftBtns = new StackPanel { Orientation = Orientation.Horizontal };
            DockPanel.SetDock(leftBtns, Dock.Left);
            barDock.Children.Add(leftBtns);
            leftBtns.Children.Add(Tool("", "Show or hide the sidebar (Ctrl+B)", ToggleSidebar));
            backBtn = Tool("", "Back (Alt+Left, mouse back button)", GoBack);
            fwdBtn = Tool("", "Forward (Alt+Right)", GoForward);
            leftBtns.Children.Add(backBtn);
            leftBtns.Children.Add(fwdBtn);
            leftBtns.Children.Add(Tool("", "Reload (F5)", () => RenderCurrent(true)));
            leftBtns.Children.Add(Tool("", "Open a Markdown file (Ctrl+O)", OpenFileDialog));
            leftBtns.Children.Add(Tool("", "Open a folder (Ctrl+Shift+O)", OpenFolderDialog));

            var rightBtns = new StackPanel { Orientation = Orientation.Horizontal };
            DockPanel.SetDock(rightBtns, Dock.Right);
            barDock.Children.Add(rightBtns);
            rightBtns.Children.Add(Tool("", "Find in this page (Ctrl+F)", () => ShowFind(null)));
            rightBtns.Children.Add(Tool("", "Zoom out (Ctrl+-)", () => Zoom(-10)));
            zoomBtn = new Button { Style = (Style)FindResource("ToolButton"), ToolTip = "Reset zoom (Ctrl+0)", MinWidth = 46 };
            zoomBtn.Click += (s, e) => viewer.Zoom = 100;
            rightBtns.Children.Add(zoomBtn);
            rightBtns.Children.Add(Tool("", "Zoom in (Ctrl+=)", () => Zoom(10)));
            rightBtns.Children.Add(Tool("", "Light or dark theme (Ctrl+D)", ToggleTheme));
            rightBtns.Children.Add(Tool("", "Print, or save as PDF with 'Microsoft Print to PDF' (Ctrl+P)", Print));
            rightBtns.Children.Add(Tool("", "Open this file in an editor (Ctrl+E)", EditCurrent));

            pathLabel = new TextBlock { VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(14, 0, 14, 0), FontSize = 13 };
            pathLabel.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush");
            barDock.Children.Add(pathLabel);

            // ---- status bar
            var status = new Border { BorderThickness = new Thickness(0, 1, 0, 0), Padding = new Thickness(12, 3, 12, 4) };
            status.SetResourceReference(Border.BackgroundProperty, "PanelBrush");
            status.SetResourceReference(Border.BorderBrushProperty, "LineBrush");
            DockPanel.SetDock(status, Dock.Bottom);
            dock.Children.Add(status);
            statusLabel = new TextBlock { FontSize = 12, TextTrimming = TextTrimming.CharacterEllipsis };
            statusLabel.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush");
            status.Child = statusLabel;

            // ---- body: sidebar | splitter | page
            var grid = new Grid();
            dock.Children.Add(grid);
            sideWidth = Math.Max(160, S.GetD("side", 290));
            sideCol = new ColumnDefinition { Width = new GridLength(sideWidth) };
            grid.ColumnDefinitions.Add(sideCol);
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            sidebar = BuildSidebar();
            grid.Children.Add(sidebar);
            splitter = new GridSplitter { Width = 4, HorizontalAlignment = HorizontalAlignment.Stretch, Background = Brushes.Transparent, ResizeBehavior = GridResizeBehavior.PreviousAndNext, Cursor = Cursors.SizeWE };
            Grid.SetColumn(splitter, 1);
            grid.Children.Add(splitter);

            var page = new DockPanel();
            Grid.SetColumn(page, 2);
            grid.Children.Add(page);
            findBar = BuildFindBar();
            DockPanel.SetDock(findBar, Dock.Top);
            page.Children.Add(findBar);

            viewer = new FlowDocumentScrollViewer
            {
                IsToolBarVisible = false,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                MinZoom = 50, MaxZoom = 300, ZoomIncrement = 10,
                Zoom = Math.Max(50, Math.Min(300, S.GetD("zoom", 100))),
                Focusable = true,
            };
            viewer.SetResourceReference(BackgroundProperty, "BgBrush");
            viewer.SizeChanged += (s, e) => ApplyPadding();
            DependencyPropertyDescriptor.FromProperty(FlowDocumentScrollViewer.ZoomProperty, typeof(FlowDocumentScrollViewer))
                .AddValueChanged(viewer, (s, e) => { ApplyPadding(); UpdateZoomLabel(); });
            page.Children.Add(viewer);
            UpdateZoomLabel();

            if (S.Get("sidebar", "1") == "0") ToggleSidebar();
        }

        Button Tool(string glyph, string tip, Action a)
        {
            var b = new Button { Style = (Style)FindResource("ToolButton"), ToolTip = tip };
            b.Content = new TextBlock { Text = glyph, FontFamily = (FontFamily)FindResource("IconFont"), FontSize = 15 };
            b.Click += (s, e) => a();
            return b;
        }

        Border BuildSidebar()
        {
            var b = new Border { BorderThickness = new Thickness(0, 0, 1, 0) };
            b.SetResourceReference(Border.BackgroundProperty, "PanelBrush");
            b.SetResourceReference(Border.BorderBrushProperty, "LineBrush");
            var dock = new DockPanel();
            b.Child = dock;

            var tabs = new UniformGrid { Rows = 1, Margin = new Thickness(6, 6, 6, 6) };
            DockPanel.SetDock(tabs, Dock.Top);
            dock.Children.Add(tabs);
            string[] names = { "Files", "Contents", "Search" };
            sideTabs = new Button[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                int k = i;
                var btn = new Button { Style = (Style)FindResource("ToolButton"), Content = names[i], Padding = new Thickness(6, 5, 6, 5) };
                btn.Click += (s, e) => SelectSideTab(k);
                sideTabs[i] = btn;
                tabs.Children.Add(btn);
            }

            var host = new Grid();
            dock.Children.Add(host);

            fileTree = new TreeView { Padding = new Thickness(4, 0, 4, 6) };
            tocList = new ListBox();
            tocList.KeyDown += ListEnter;

            var searchPane = new DockPanel();
            searchBox = new TextBox { Margin = new Thickness(8, 0, 8, 6), Tag = "Search all files  (Ctrl+Shift+F)" };
            searchBox.TextChanged += (s, e) => { searchTimer.Stop(); searchTimer.Start(); };
            DockPanel.SetDock(searchBox, Dock.Top);
            searchPane.Children.Add(searchBox);
            searchStatus = new TextBlock { Margin = new Thickness(12, 0, 12, 4), FontSize = 12, TextWrapping = TextWrapping.Wrap };
            searchStatus.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush");
            DockPanel.SetDock(searchStatus, Dock.Top);
            searchPane.Children.Add(searchStatus);
            searchList = new ListBox();
            searchList.KeyDown += ListEnter;
            searchBox.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Down && searchList.Items.Count > 0) { searchList.SelectedIndex = 0; ((ListBoxItem)searchList.Items[0]).Focus(); e.Handled = true; }
            };
            searchPane.Children.Add(searchList);

            sidePanes = new FrameworkElement[] { fileTree, tocList, searchPane };
            foreach (var p in sidePanes) host.Children.Add(p);
            SelectSideTab(Math.Max(0, Math.Min(1, (int)S.GetD("tab", 0))));
            return b;
        }

        /// <summary>A list row runs its action on click, or on Enter when selected.</summary>
        static void OnActivate(ListBoxItem item, Action a)
        {
            item.Tag = a;
            item.PreviewMouseLeftButtonUp += (s, e) => a();
        }

        static void ListEnter(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;
            var item = ((ListBox)sender).SelectedItem as ListBoxItem;
            var a = item != null ? item.Tag as Action : null;
            if (a != null) { a(); e.Handled = true; }
        }

        void SelectSideTab(int k)
        {
            for (int i = 0; i < sidePanes.Length; i++)
            {
                sidePanes[i].Visibility = i == k ? Visibility.Visible : Visibility.Collapsed;
                if (i == k) sideTabs[i].SetResourceReference(BackgroundProperty, "SelBrush");
                else sideTabs[i].Background = Brushes.Transparent;
                sideTabs[i].FontWeight = i == k ? FontWeights.SemiBold : FontWeights.Normal;
            }
            S.Set("tab", k);
        }

        Border BuildFindBar()
        {
            var b = new Border { BorderThickness = new Thickness(0, 0, 0, 1), Padding = new Thickness(10, 6, 10, 6), Visibility = Visibility.Collapsed };
            b.SetResourceReference(Border.BackgroundProperty, "PanelBrush");
            b.SetResourceReference(Border.BorderBrushProperty, "LineBrush");
            var row = new DockPanel();
            b.Child = row;
            var close = Tool("", "Close (Esc)", CloseFind);
            DockPanel.SetDock(close, Dock.Right);
            row.Children.Add(close);
            var next = Tool("", "Next match (Enter, F3)", () => FindStep(1));
            DockPanel.SetDock(next, Dock.Right);
            row.Children.Add(next);
            var prev = Tool("", "Previous match (Shift+Enter, Shift+F3)", () => FindStep(-1));
            DockPanel.SetDock(prev, Dock.Right);
            row.Children.Add(prev);
            findCount = new TextBlock { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 8, 0), FontSize = 12, MinWidth = 70 };
            findCount.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush");
            DockPanel.SetDock(findCount, Dock.Right);
            row.Children.Add(findCount);
            findBox = new TextBox { Tag = "Find in page", MaxWidth = 420, HorizontalAlignment = HorizontalAlignment.Left, MinWidth = 260 };
            findBox.TextChanged += (s, e) => { if (suppressFindTimer) return; findTimer.Stop(); findTimer.Start(); };
            findBox.PreviewKeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter) { findTimer.Stop(); if (matches.Count == 0) FindApply(findBox.Text, 0, true); else FindStep(Keyboard.Modifiers == ModifierKeys.Shift ? -1 : 1); e.Handled = true; }
            };
            row.Children.Add(findBox);
            return b;
        }

        // ================================================================ start, open, navigate

        void Start(string path)
        {
            if (snapshotMode && path == null) { ShowWelcome(); return; }
            if (!string.IsNullOrEmpty(path))
            {
                string full = SafeFull(path);
                if (full != null && Directory.Exists(full)) { OpenFolder(full); return; }
                if (full != null && File.Exists(full)) { Navigate(full, null); return; }
                Status("Not found: " + path);
            }
            string last = S.Get("last", null), root = S.Get("root", null);
            if (!snapshotMode && last != null && File.Exists(last)) { if (root != null && Directory.Exists(root) && IsUnder(last, root)) SetRoot(root); Navigate(last, null); return; }
            if (!snapshotMode && root != null && Directory.Exists(root)) { OpenFolder(root); return; }
            ShowWelcome();
        }

        void OpenFolder(string dir)
        {
            SetRoot(dir);
            string readme = Directory.EnumerateFiles(dir).FirstOrDefault(f => Path.GetFileName(f).Equals("README.md", StringComparison.OrdinalIgnoreCase));
            string first = readme ?? allMd.FirstOrDefault();
            if (first != null) Navigate(first, null);
            else { currentFile = null; ShowWelcome(); Status("No Markdown files in " + dir); }
        }

        void SetRoot(string dir)
        {
            rootDir = dir.TrimEnd('\\', '/');
            BuildTree();
            Watch(rootDir);
            if (!snapshotMode) S.Set("root", rootDir);
        }

        static string FindRoot(string file)
        {
            string dir = Path.GetDirectoryName(file);
            for (string cur = dir; cur != null; cur = Path.GetDirectoryName(cur))
                if (Directory.Exists(Path.Combine(cur, ".git"))) return cur;
            return dir;
        }

        static bool IsUnder(string path, string dir)
        {
            if (dir == null) return false;
            string d = dir.TrimEnd('\\', '/') + "\\";
            return path.StartsWith(d, StringComparison.OrdinalIgnoreCase);
        }

        static string SafeFull(string p) { try { return Path.GetFullPath(p.Trim('"')); } catch { return null; } }
        static bool IsMarkdown(string p) { return MdExt.Contains(Path.GetExtension(p).ToLowerInvariant()); }
        static bool Same(string a, string b) { return a != null && b != null && string.Equals(a, b, StringComparison.OrdinalIgnoreCase); }

        void Navigate(string file, string anchor)
        {
            if (hist >= 0 && hist < history.Count) history[hist].Offset = CurrentOffset();
            if (hist + 1 < history.Count) history.RemoveRange(hist + 1, history.Count - hist - 1);
            history.Add(new Loc { File = file });
            hist = history.Count - 1;
            bool newFile = !Same(file, currentFile);
            if (newFile) Load(file);
            if (anchor != null) After(() => ScrollToAnchor(anchor));
            else if (newFile) After(() => SetOffset(0));
            UpdateNav();
        }

        void GoBack()
        {
            if (hist <= 0) return;
            history[hist].Offset = CurrentOffset();
            hist--;
            Restore(history[hist]);
        }

        void GoForward()
        {
            if (hist + 1 >= history.Count) return;
            history[hist].Offset = CurrentOffset();
            hist++;
            Restore(history[hist]);
        }

        void Restore(Loc l)
        {
            if (!File.Exists(l.File)) { Status("File no longer exists: " + l.File); UpdateNav(); return; }
            if (!Same(l.File, currentFile)) Load(l.File);
            double off = l.Offset;
            After(() => SetOffset(off));
            UpdateNav();
        }

        void UpdateNav()
        {
            backBtn.IsEnabled = hist > 0;
            fwdBtn.IsEnabled = hist + 1 < history.Count;
        }

        void Load(string file)
        {
            if (rootDir == null || !IsUnder(file, rootDir)) SetRoot(FindRoot(file));
            currentFile = file;
            if (findBar.Visibility == Visibility.Visible) { suppressFindTimer = true; findBox.Text = ""; suppressFindTimer = false; findBar.Visibility = Visibility.Collapsed; }
            RenderCurrent(false);
            Title = Path.GetFileName(file) + " — MD Reader";
            pathLabel.Text = rootDir != null && IsUnder(file, rootDir) ? file.Substring(rootDir.Length + 1) : file;
            pathLabel.ToolTip = file;
            SelectInTree(file);
            if (!snapshotMode) S.Set("last", file);
        }

        void OnLink(string url)
        {
            if (string.IsNullOrEmpty(url)) return;
            if (url.StartsWith("#")) { JumpToAnchor(Uri.UnescapeDataString(url.Substring(1))); return; }
            bool hasScheme = System.Text.RegularExpressions.Regex.IsMatch(url, @"^[a-zA-Z][a-zA-Z0-9+.-]+:")
                             && !System.Text.RegularExpressions.Regex.IsMatch(url, @"^[a-zA-Z]:[\\/]");
            if (hasScheme && !url.StartsWith("file:", StringComparison.OrdinalIgnoreCase))
            {
                // Web and mail links go to the system's default (approved) browser or mail app.
                if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                    || url.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase))
                    ShellOpen(url);
                else Status("Unsupported link: " + url);
                return;
            }
            string anchor = null;
            int hash = url.IndexOf('#');
            if (hash >= 0) anchor = Uri.UnescapeDataString(url.Substring(hash + 1));
            string baseDir = currentFile != null ? Path.GetDirectoryName(currentFile) : (rootDir ?? Environment.CurrentDirectory);
            string full = MdRenderer.ResolveLocal(url, baseDir);
            if (full == null) { Status("Cannot resolve link: " + url); return; }
            if (Directory.Exists(full))
            {
                string readme = Path.Combine(full, "README.md");
                if (File.Exists(readme)) Navigate(readme, anchor); else ShellOpen(full);
                return;
            }
            if (!File.Exists(full)) { Status("Link target not found: " + full); return; }
            if (IsMarkdown(full)) Navigate(full, anchor);
            else ShellOpen(full);
        }

        void JumpToAnchor(string id)
        {
            if (currentFile != null) Navigate(currentFile, id);
            else ScrollToAnchor(id);
        }

        void ShellOpen(string target)
        {
            try { Process.Start(new ProcessStartInfo(target) { UseShellExecute = true }); Status("Opened " + target); }
            catch (Exception ex) { Status("Could not open " + target + ": " + ex.Message); }
        }

        // ================================================================ rendering

        void RenderCurrent(bool keepOffset)
        {
            if (currentFile == null) { ShowWelcome(); return; }
            double off = keepOffset ? CurrentOffset() : 0;
            string text;
            try { text = File.ReadAllText(currentFile); }
            catch (IOException) { reloadTimer.Stop(); reloadTimer.Start(); return; } // file busy while an editor saves
            catch (Exception ex) { Status("Could not read: " + ex.Message); return; }
            currentText = text;
            RenderText(text, Path.GetDirectoryName(currentFile));
            Status(string.Format("{0:N0} words  ·  about {1} min read  ·  {2} headings  ·  loaded {3:HH:mm:ss}",
                renderer.Words, Math.Max(1, (int)Math.Round(renderer.Words / 200.0)), renderer.Headings.Count, DateTime.Now));
            if (keepOffset) After(() => SetOffset(off));
            if (findBar.Visibility == Visibility.Visible && findBox.Text.Length > 0)
            {
                int idx = Math.Max(0, matchIdx);
                FindApply(findBox.Text, idx, false);
            }
        }

        void RenderText(string text, string dir)
        {
            var r = new MdRenderer(theme, dir, BaseFont, OnLink);
            FlowDocument d;
            try { d = r.Render(text); }
            catch (Exception ex)
            {
                r = new MdRenderer(theme, dir, BaseFont, OnLink);
                d = r.Render("# Could not render this file\n\n```\n" + ex + "\n```\n");
            }
            renderer = r;
            doc = d;
            matches.Clear();
            matchIdx = -1;
            viewer.Document = d;
            ApplyPadding();
            FillToc();
        }

        void ShowWelcome()
        {
            currentText = null;
            Title = "MD Reader";
            pathLabel.Text = "";
            RenderText(Welcome, AppDomain.CurrentDomain.BaseDirectory);
            Status("Open a file (Ctrl+O) or a folder (Ctrl+Shift+O), or drop one onto this window.");
        }

        const string Welcome =
@"# MD Reader

A light, native Markdown reader for the study repo. It opens `.md` files with tables, task lists,
footnotes, highlighted code and LaTeX maths such as $V = IR$ and

$$\int_0^1 x^2\,dx = \frac{1}{3}$$

| Do this | Keys |
|---|---|
| Open a file / a folder | `Ctrl+O` / `Ctrl+Shift+O` (or drag it onto the window) |
| Find in this page | `Ctrl+F`, then `Enter` / `Shift+Enter` |
| Search every file in the folder | `Ctrl+Shift+F` |
| Back / forward | `Alt+Left` / `Alt+Right`, or the mouse side buttons |
| Sidebar, theme | `Ctrl+B`, `Ctrl+D` |
| Zoom | `Ctrl+=`, `Ctrl+-`, `Ctrl+0`, or `Ctrl` + mouse wheel |
| Reload, print or save as PDF, edit | `F5`, `Ctrl+P`, `Ctrl+E` |

> [!TIP]
> The page reloads by itself whenever the file changes on disk, so you can keep it open beside your editor.
";

        void ApplyPadding()
        {
            if (doc == null || viewer == null || viewer.ActualWidth <= 0) return;
            double z = Math.Max(0.5, viewer.Zoom / 100.0);
            double avail = viewer.ActualWidth / z - 14;
            double pad = Math.Max(24, (avail - 900) / 2);
            doc.PagePadding = new Thickness(pad, 22, pad, 90);
        }

        void FillToc()
        {
            tocList.Items.Clear();
            if (renderer == null || renderer.Headings.Count == 0) { tocList.Items.Add(new ListBoxItem { Content = "(no headings)", IsEnabled = false }); return; }
            int min = renderer.Headings.Min(h => h.Level);
            foreach (var h in renderer.Headings)
            {
                int depth = h.Level - min;
                var tb = new TextBlock { Text = h.Text, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(depth * 14, 0, 0, 0), FontSize = 13 };
                if (depth == 0) tb.FontWeight = FontWeights.SemiBold;
                if (depth >= 2) tb.SetResourceReference(TextBlock.ForegroundProperty, "MutedBrush");
                var item = new ListBoxItem { Content = tb, ToolTip = h.Text };
                var el = h.Element;
                string id = h.Id;
                OnActivate(item, () =>
                {
                    if (currentFile != null && id != null) Navigate(currentFile, id);
                    else ScrollToElement(el);
                });
                tocList.Items.Add(item);
            }
        }

        // ================================================================ scrolling

        ScrollViewer FindScroll()
        {
            return FindChild<ScrollViewer>(viewer);
        }

        static T FindChild<T>(DependencyObject root) where T : DependencyObject
        {
            if (root == null) return null;
            int n = VisualTreeHelper.GetChildrenCount(root);
            for (int i = 0; i < n; i++)
            {
                var c = VisualTreeHelper.GetChild(root, i);
                var hit = c as T;
                if (hit != null) return hit;
                var deeper = FindChild<T>(c);
                if (deeper != null) return deeper;
            }
            return null;
        }

        double CurrentOffset()
        {
            var sv = FindScroll();
            return sv != null ? sv.VerticalOffset : 0;
        }

        void SetOffset(double off)
        {
            var sv = FindScroll();
            if (sv != null) sv.ScrollToVerticalOffset(off);
        }

        void ScrollToAnchor(string id)
        {
            if (renderer == null || string.IsNullOrEmpty(id)) return;
            TextElement el;
            if (renderer.Anchors.TryGetValue(id, out el) || renderer.Anchors.TryGetValue(id.ToLowerInvariant().Replace(' ', '-'), out el))
                ScrollToElement(el);
            else Status("No heading '#" + id + "' in this file");
        }

        void ScrollToElement(TextElement el)
        {
            // Scroll to the end first, so BringIntoView has to scroll *up* and leaves the target at the top.
            var sv = FindScroll();
            if (sv != null) { sv.ScrollToEnd(); sv.UpdateLayout(); }
            el.BringIntoView();
        }

        void After(Action a)
        {
            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, a);
        }

        // ================================================================ file tree

        void BuildTree()
        {
            var expanded = new HashSet<string>(treeIndex.Where(kv => kv.Value.IsExpanded).Select(kv => kv.Key), StringComparer.OrdinalIgnoreCase);
            fileTree.Items.Clear();
            treeIndex.Clear();
            allMd.Clear();
            if (rootDir == null || !Directory.Exists(rootDir)) return;
            var rootItems = DirItems(rootDir, 0, expanded);
            foreach (var it in rootItems) fileTree.Items.Add(it);
            if (currentFile != null) SelectInTree(currentFile);
        }

        List<TreeViewItem> DirItems(string dir, int depth, HashSet<string> expanded)
        {
            var list = new List<TreeViewItem>();
            if (depth > 10) return list;
            string[] dirs, files;
            try
            {
                dirs = Directory.GetDirectories(dir);
                files = Directory.GetFiles(dir);
            }
            catch { return list; }
            Array.Sort(dirs, StringComparer.OrdinalIgnoreCase);
            Array.Sort(files, StringComparer.OrdinalIgnoreCase);
            foreach (string d in dirs)
            {
                string name = Path.GetFileName(d);
                if (SkipDirs.Contains(name)) continue;
                try { if ((new DirectoryInfo(d).Attributes & FileAttributes.Hidden) != 0) continue; } catch { continue; }
                var kids = DirItems(d, depth + 1, expanded);
                if (kids.Count == 0) continue;
                var item = new TreeViewItem { Header = TreeHeader("", name, true), Tag = d, ToolTip = d };
                foreach (var k in kids) item.Items.Add(k);
                item.IsExpanded = expanded.Contains(d);
                treeIndex[d] = item;
                list.Add(item);
            }
            foreach (string f in files.Where(IsMarkdown).OrderBy(f => Path.GetFileName(f).Equals("README.md", StringComparison.OrdinalIgnoreCase) ? 0 : 1))
            {
                allMd.Add(f);
                string path = f;
                var item = new TreeViewItem { Header = TreeHeader("", Path.GetFileName(f), false), Tag = f };
                item.Selected += (s, e) =>
                {
                    e.Handled = true;
                    if (!suppressTreeSelect && !Same(path, currentFile)) Navigate(path, null);
                };
                var menu = new ContextMenu();
                var reveal = new MenuItem { Header = "Show in File Explorer" };
                reveal.Click += (s, e) => { try { Process.Start("explorer.exe", "/select,\"" + path + "\""); } catch { } };
                var edit = new MenuItem { Header = "Open in editor" };
                edit.Click += (s, e) => OpenInEditor(path);
                var copyPath = new MenuItem { Header = "Copy path" };
                copyPath.Click += (s, e) => { try { Clipboard.SetText(path); } catch { } };
                menu.Items.Add(reveal); menu.Items.Add(edit); menu.Items.Add(copyPath);
                item.ContextMenu = menu;
                treeIndex[f] = item;
                list.Add(item);
            }
            return list;
        }

        object TreeHeader(string glyph, string name, bool folder)
        {
            var sp = new StackPanel { Orientation = Orientation.Horizontal };
            var icon = new TextBlock { Text = glyph, FontFamily = (FontFamily)FindResource("IconFont"), FontSize = 13, Margin = new Thickness(0, 1, 7, 0), VerticalAlignment = VerticalAlignment.Center };
            icon.SetResourceReference(TextBlock.ForegroundProperty, folder ? "AccentBrush" : "MutedBrush");
            sp.Children.Add(icon);
            sp.Children.Add(new TextBlock { Text = name, FontSize = 13, VerticalAlignment = VerticalAlignment.Center });
            return sp;
        }

        void SelectInTree(string file)
        {
            TreeViewItem item;
            if (!treeIndex.TryGetValue(file, out item)) return;
            for (string d = Path.GetDirectoryName(file); d != null && rootDir != null && d.Length > rootDir.Length; d = Path.GetDirectoryName(d))
            {
                TreeViewItem parent;
                if (treeIndex.TryGetValue(d, out parent)) parent.IsExpanded = true;
            }
            suppressTreeSelect = true;
            item.IsSelected = true;
            suppressTreeSelect = false;
            After(() => item.BringIntoView());
        }

        // ================================================================ watching

        void Watch(string dir)
        {
            if (watcher != null) { watcher.EnableRaisingEvents = false; watcher.Dispose(); watcher = null; }
            if (snapshotMode) return;
            try
            {
                watcher = new FileSystemWatcher(dir)
                {
                    IncludeSubdirectories = true,
                    NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.Size,
                    InternalBufferSize = 64 * 1024,
                };
                watcher.Changed += OnFs; watcher.Created += OnFs; watcher.Deleted += OnFs; watcher.Renamed += OnFs;
                watcher.EnableRaisingEvents = true;
            }
            catch (Exception ex) { Status("Live reload unavailable: " + ex.Message); }
        }

        void OnFs(object sender, FileSystemEventArgs e)
        {
            string p = e.FullPath;
            if (p.IndexOf("\\.git\\", StringComparison.OrdinalIgnoreCase) >= 0 || p.EndsWith("\\.git", StringComparison.OrdinalIgnoreCase)) return;
            Dispatcher.BeginInvoke((Action)(() =>
            {
                if (Same(p, currentFile)) { reloadTimer.Stop(); reloadTimer.Start(); }
                var ren = e as RenamedEventArgs;
                bool structural = e.ChangeType != WatcherChangeTypes.Changed;
                if (structural && (IsMarkdown(p) || (ren != null && IsMarkdown(ren.OldFullPath)) || Path.GetExtension(p).Length == 0))
                { treeTimer.Stop(); treeTimer.Start(); }
            }));
        }

        // ================================================================ find in page

        void ShowFind(string text)
        {
            findBar.Visibility = Visibility.Visible;
            if (text != null) findBox.Text = text;
            findBox.Focus();
            findBox.SelectAll();
        }

        void CloseFind()
        {
            findBar.Visibility = Visibility.Collapsed;
            if (matches.Count > 0 && currentText != null)
            {
                double off = CurrentOffset();
                RenderText(currentText, Path.GetDirectoryName(currentFile));
                After(() => SetOffset(off));
            }
            findCount.Text = "";
            viewer.Focus();
        }

        void FindApply(string q, int target, bool rerender)
        {
            if (doc == null) return;
            double off = CurrentOffset();
            if (rerender && matches.Count > 0)
            {
                if (currentText != null) RenderText(currentText, Path.GetDirectoryName(currentFile));
                else RenderText(Welcome, AppDomain.CurrentDomain.BaseDirectory);
            }
            matches.Clear();
            matchIdx = -1;
            if (!string.IsNullOrEmpty(q))
            {
                matches.AddRange(FindAll(doc, q));
                foreach (var m in matches) m.ApplyPropertyValue(TextElement.BackgroundProperty, theme.Mark);
            }
            findCount.Text = string.IsNullOrEmpty(q) ? "" : matches.Count == 0 ? "No matches" : matches.Count + " matches";
            int t = Math.Max(0, Math.Min(target, matches.Count - 1));
            After(() =>
            {
                SetOffset(off);
                if (matches.Count > 0) GoMatch(t);
            });
        }

        void FindStep(int d)
        {
            if (matches.Count == 0) return;
            GoMatch(((matchIdx < 0 ? 0 : matchIdx + d) % matches.Count + matches.Count) % matches.Count);
        }

        void GoMatch(int i)
        {
            if (i < 0 || i >= matches.Count) return;
            if (matchIdx >= 0 && matchIdx < matches.Count) matches[matchIdx].ApplyPropertyValue(TextElement.BackgroundProperty, theme.Mark);
            matchIdx = i;
            matches[i].ApplyPropertyValue(TextElement.BackgroundProperty, theme.MarkCurrent);
            var fe = matches[i].Start.Parent as FrameworkContentElement;
            if (fe != null) fe.BringIntoView();
            findCount.Text = (i + 1) + " of " + matches.Count;
        }

        /// <summary>All case-insensitive matches of q in the document's text runs, as stable TextRanges.</summary>
        static List<TextRange> FindAll(FlowDocument d, string q)
        {
            var segs = new List<KeyValuePair<int, TextPointer>>();
            var sb = new System.Text.StringBuilder();
            Paragraph lastPara = null;
            for (TextPointer p = d.ContentStart; p != null; p = p.GetNextContextPosition(LogicalDirection.Forward))
            {
                if (p.GetPointerContext(LogicalDirection.Forward) != TextPointerContext.Text) continue;
                if (p.Paragraph != lastPara) { sb.Append('\n'); lastPara = p.Paragraph; }
                segs.Add(new KeyValuePair<int, TextPointer>(sb.Length, p));
                sb.Append(p.GetTextInRun(LogicalDirection.Forward));
            }
            string all = sb.ToString();
            var found = new List<KeyValuePair<int, int>>();
            for (int i = all.IndexOf(q, StringComparison.OrdinalIgnoreCase); i >= 0 && found.Count < 2000; i = all.IndexOf(q, i + Math.Max(1, q.Length), StringComparison.OrdinalIgnoreCase))
                found.Add(new KeyValuePair<int, int>(i, i + q.Length));
            var result = new List<TextRange>();
            foreach (var f in found)
            {
                TextPointer a = At(segs, f.Key, false), b = At(segs, f.Value, true);
                if (a != null && b != null && a.CompareTo(b) < 0) result.Add(new TextRange(a, b));
            }
            return result;
        }

        static TextPointer At(List<KeyValuePair<int, TextPointer>> segs, int offset, bool isEnd)
        {
            int ch = isEnd ? offset - 1 : offset; // the character this position belongs to
            int lo = 0, hi = segs.Count - 1, k = -1;
            while (lo <= hi)
            {
                int mid = (lo + hi) / 2;
                if (segs[mid].Key <= ch) { k = mid; lo = mid + 1; } else hi = mid - 1;
            }
            if (k < 0) return null;
            return segs[k].Value.GetPositionAtOffset(offset - segs[k].Key, isEnd ? LogicalDirection.Backward : LogicalDirection.Forward);
        }

        // ================================================================ search all files

        sealed class Hit { public string File; public int Line; public string Text; public int Occurrence; }

        async void RunSearch(string query)
        {
            if (searchCts != null) searchCts.Cancel();
            var cts = new CancellationTokenSource();
            searchCts = cts;
            searchList.Items.Clear();
            string q = (query ?? "").Trim();
            if (q.Length < 2) { searchStatus.Text = q.Length == 0 ? "" : "Type at least 2 characters."; return; }
            if (allMd.Count == 0) { searchStatus.Text = "Open a folder first."; return; }
            searchStatus.Text = "Searching…";
            var files = allMd.ToList();
            List<Hit> hits = await Task.Run<List<Hit>>(() =>
            {
                var res = new List<Hit>();
                foreach (string f in files)
                {
                    if (cts.IsCancellationRequested) return null;
                    string[] lines;
                    try { lines = File.ReadAllLines(f); } catch { continue; }
                    int occ = 0;
                    for (int n = 0; n < lines.Length && res.Count < 500; n++)
                    {
                        int idx = lines[n].IndexOf(q, StringComparison.OrdinalIgnoreCase);
                        if (idx >= 0)
                        {
                            string line = lines[n].Trim();
                            if (line.Length > 160) { int c = Math.Max(0, line.IndexOf(q, StringComparison.OrdinalIgnoreCase) - 50); line = (c > 0 ? "…" : "") + line.Substring(c, Math.Min(160, line.Length - c)); }
                            res.Add(new Hit { File = f, Line = n + 1, Text = line, Occurrence = occ });
                        }
                        while (idx >= 0) { occ++; idx = lines[n].IndexOf(q, idx + q.Length, StringComparison.OrdinalIgnoreCase); }
                    }
                    if (res.Count >= 500) break;
                }
                return res;
            });
            if (hits == null || cts != searchCts) return;
            int fileCount = hits.Select(h => h.File).Distinct().Count();
            searchStatus.Text = hits.Count == 0 ? "No matches." : hits.Count + (hits.Count >= 500 ? "+" : "") + " lines in " + fileCount + " files";
            foreach (var h in hits) searchList.Items.Add(HitItem(h, q));
        }

        ListBoxItem HitItem(Hit h, string q)
        {
            var sp = new StackPanel();
            string rel = rootDir != null && IsUnder(h.File, rootDir) ? h.File.Substring(rootDir.Length + 1) : h.File;
            var where = new TextBlock { Text = rel + " : " + h.Line, FontSize = 11, TextTrimming = TextTrimming.CharacterEllipsis };
            where.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
            sp.Children.Add(where);
            var text = new TextBlock { FontSize = 12.5, TextTrimming = TextTrimming.CharacterEllipsis };
            int i = h.Text.IndexOf(q, StringComparison.OrdinalIgnoreCase);
            if (i >= 0)
            {
                text.Inlines.Add(new Run(h.Text.Substring(0, i)));
                var hitRun = new Run(h.Text.Substring(i, q.Length)) { FontWeight = FontWeights.Bold };
                hitRun.Background = theme.Mark;
                text.Inlines.Add(hitRun);
                text.Inlines.Add(new Run(h.Text.Substring(i + q.Length)));
            }
            else text.Text = h.Text;
            sp.Children.Add(text);
            var item = new ListBoxItem { Content = sp, ToolTip = h.File + "  (line " + h.Line + ")" };
            OnActivate(item, () => OpenHit(h, q));
            return item;
        }

        void OpenHit(Hit h, string q)
        {
            Navigate(h.File, null);
            suppressFindTimer = true;
            findBox.Text = q;
            suppressFindTimer = false;
            findBar.Visibility = Visibility.Visible;
            int occ = h.Occurrence;
            After(() => FindApply(q, occ, false));
        }

        // ================================================================ commands

        void OpenFileDialog()
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Markdown (*.md;*.markdown)|*.md;*.markdown;*.mdown;*.mkd|Text (*.txt)|*.txt|All files (*.*)|*.*",
                InitialDirectory = currentFile != null ? Path.GetDirectoryName(currentFile) : (rootDir ?? ""),
            };
            if (dlg.ShowDialog(this) == true) Navigate(Path.GetFullPath(dlg.FileName), null);
        }

        void OpenFolderDialog()
        {
            using (var dlg = new System.Windows.Forms.FolderBrowserDialog())
            {
                dlg.Description = "Choose a folder of Markdown files";
                dlg.ShowNewFolderButton = false;
                if (rootDir != null) dlg.SelectedPath = rootDir;
                if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK) OpenFolder(dlg.SelectedPath);
            }
        }

        void OnDrop(object sender, DragEventArgs e)
        {
            var files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files == null || files.Length == 0) return;
            string p = files[0];
            if (Directory.Exists(p)) OpenFolder(p);
            else if (File.Exists(p)) Navigate(Path.GetFullPath(p), null);
        }

        void ToggleSidebar()
        {
            bool visible = sidebar.Visibility == Visibility.Visible;
            if (visible)
            {
                if (sideCol.ActualWidth > 0) sideWidth = sideCol.ActualWidth;
                sidebar.Visibility = Visibility.Collapsed;
                splitter.Visibility = Visibility.Collapsed;
                sideCol.Width = new GridLength(0);
            }
            else
            {
                sidebar.Visibility = Visibility.Visible;
                splitter.Visibility = Visibility.Visible;
                sideCol.Width = new GridLength(Math.Max(160, sideWidth));
            }
        }

        void ToggleTheme()
        {
            theme = theme.IsDark ? Theme.Light() : Theme.Dark();
            theme.Apply(Application.Current.Resources);
            ApplyTitleBar();
            S.Set("theme", theme.Name);
            double off = CurrentOffset();
            if (currentFile != null) RenderCurrent(true);
            else { ShowWelcome(); After(() => SetOffset(off)); }
            if (searchBox.Text.Trim().Length >= 2) RunSearch(searchBox.Text);
        }

        void Zoom(double d)
        {
            viewer.Zoom = Math.Max(viewer.MinZoom, Math.Min(viewer.MaxZoom, Math.Round((viewer.Zoom + d) / 10) * 10));
        }

        void UpdateZoomLabel()
        {
            zoomBtn.Content = new TextBlock { Text = Math.Round(viewer.Zoom) + "%", FontSize = 12 };
        }

        void Print()
        {
            if (currentText == null) { Status("Open a file to print it."); return; }
            var pd = new PrintDialog();
            if (pd.ShowDialog() != true) return;
            var r = new MdRenderer(Theme.Light(), Path.GetDirectoryName(currentFile), 13, null);
            var d = r.Render(currentText);
            d.Background = Brushes.White;
            d.PageWidth = pd.PrintableAreaWidth;
            d.PageHeight = pd.PrintableAreaHeight;
            d.PagePadding = new Thickness(60, 56, 60, 56);
            d.ColumnGap = 0;
            d.ColumnWidth = pd.PrintableAreaWidth;
            try
            {
                pd.PrintDocument(((IDocumentPaginatorSource)d).DocumentPaginator, Path.GetFileName(currentFile));
                Status("Sent to printer: " + pd.PrintQueue.FullName);
            }
            catch (Exception ex) { Status("Printing failed: " + ex.Message); }
        }

        void EditCurrent()
        {
            if (currentFile != null) OpenInEditor(currentFile);
        }

        void OpenInEditor(string path)
        {
            try { Process.Start(new ProcessStartInfo(path) { UseShellExecute = true, Verb = "edit" }); return; }
            catch { }
            try { Process.Start("notepad.exe", "\"" + path + "\""); } catch (Exception ex) { Status("Could not start an editor: " + ex.Message); }
        }

        void Status(string s)
        {
            if (statusLabel != null) statusLabel.Text = s;
        }

        // ================================================================ keys, mouse, window

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            Key key = e.Key == Key.System ? e.SystemKey : e.Key;
            var mods = Keyboard.Modifiers;
            bool ctrl = (mods & ModifierKeys.Control) != 0, shift = (mods & ModifierKeys.Shift) != 0, alt = (mods & ModifierKeys.Alt) != 0;
            bool done = true;
            if (ctrl && shift && key == Key.O) OpenFolderDialog();
            else if (ctrl && key == Key.O) OpenFileDialog();
            else if (ctrl && shift && key == Key.F) { if (sidebar.Visibility != Visibility.Visible) ToggleSidebar(); SelectSideTab(2); searchBox.Focus(); searchBox.SelectAll(); }
            else if (ctrl && key == Key.F) ShowFind(null);
            else if (key == Key.Escape && findBar.Visibility == Visibility.Visible) CloseFind();
            else if (key == Key.F5) RenderCurrent(true);
            else if (key == Key.F3) FindStep(shift ? -1 : 1);
            else if ((alt && key == Key.Left) || key == Key.BrowserBack) GoBack();
            else if ((alt && key == Key.Right) || key == Key.BrowserForward) GoForward();
            else if (ctrl && key == Key.B) ToggleSidebar();
            else if (ctrl && key == Key.D) ToggleTheme();
            else if (ctrl && key == Key.P) Print();
            else if (ctrl && key == Key.E) EditCurrent();
            else if (ctrl && (key == Key.OemPlus || key == Key.Add)) Zoom(10);
            else if (ctrl && (key == Key.OemMinus || key == Key.Subtract)) Zoom(-10);
            else if (ctrl && (key == Key.D0 || key == Key.NumPad0)) viewer.Zoom = 100;
            else done = false;
            if (done) e.Handled = true;
            else base.OnPreviewKeyDown(e);
        }

        protected override void OnPreviewMouseDown(MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.XButton1) { GoBack(); e.Handled = true; return; }
            if (e.ChangedButton == MouseButton.XButton2) { GoForward(); e.Handled = true; return; }
            base.OnPreviewMouseDown(e);
        }

        void OnClosing(object sender, CancelEventArgs e)
        {
            if (watcher != null) watcher.Dispose();
            if (snapshotMode) return;
            var b = RestoreBounds;
            if (!b.IsEmpty) { S.Set("x", b.Left); S.Set("y", b.Top); S.Set("w", b.Width); S.Set("h", b.Height); }
            S.Set("max", WindowState == WindowState.Maximized ? "1" : "0");
            S.Set("zoom", viewer.Zoom);
            S.Set("sidebar", sidebar.Visibility == Visibility.Visible ? "1" : "0");
            S.Set("side", sidebar.Visibility == Visibility.Visible ? sideCol.ActualWidth : sideWidth);
            S.Save();
        }

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        void ApplyTitleBar()
        {
            try
            {
                var h = new WindowInteropHelper(this).Handle;
                if (h == IntPtr.Zero) return;
                int v = theme.IsDark ? 1 : 0;
                DwmSetWindowAttribute(h, 20, ref v, 4); // DWMWA_USE_IMMERSIVE_DARK_MODE
            }
            catch { }
        }

        // ================================================================ developer snapshot

        /// <summary>Renders the window to a PNG and closes: used to check the layout without a screen.</summary>
        public void Snapshot(string outPng, string anchor, string find)
        {
            ContentRendered += (s, e) => After(() =>
            {
                if (!string.IsNullOrEmpty(find)) { ShowFind(find); FindApply(find, 0, false); }
                if (!string.IsNullOrEmpty(anchor)) ScrollToAnchor(anchor);
                Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, (Action)(() =>
                {
                    var fe = (FrameworkElement)Content;
                    var rtb = new RenderTargetBitmap((int)fe.ActualWidth, (int)fe.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                    rtb.Render(fe);
                    var enc = new PngBitmapEncoder();
                    enc.Frames.Add(BitmapFrame.Create(rtb));
                    using (var f = File.Create(outPng)) enc.Save(f);
                    Close();
                }));
            });
        }
    }
}
