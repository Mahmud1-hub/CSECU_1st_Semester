using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Markdig;
using Markdig.Extensions.Alerts;
using Markdig.Extensions.AutoIdentifiers;
using Markdig.Extensions.Footnotes;
using Markdig.Extensions.Mathematics;
using Markdig.Extensions.TaskLists;
using Markdig.Extensions.Yaml;
using Markdig.Renderers.Html;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using MBlock = Markdig.Syntax.Block;
using MInline = Markdig.Syntax.Inlines.Inline;
using MTable = Markdig.Extensions.Tables.Table;
using MTableRow = Markdig.Extensions.Tables.TableRow;
using MTableCell = Markdig.Extensions.Tables.TableCell;
using MAlign = Markdig.Extensions.Tables.TableColumnAlign;
using WBlock = System.Windows.Documents.Block;
using WTable = System.Windows.Documents.Table;
using WTableRow = System.Windows.Documents.TableRow;
using WTableCell = System.Windows.Documents.TableCell;
using WList = System.Windows.Documents.List;
using WListItem = System.Windows.Documents.ListItem;

namespace MdReader
{
    sealed class HeadingInfo
    {
        public int Level;
        public string Text;
        public string Id;
        public TextElement Element;
    }

    /// <summary>Markdig syntax tree -> WPF FlowDocument. Everything is native WPF: text, tables,
    /// lists, highlighted code, local images and WpfMath formulas. Nothing is fetched from the network.</summary>
    sealed class MdRenderer
    {
        public static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
            .UseAlertBlocks()
            .UsePipeTables()
            .UseGridTables()
            .UseFootnotes()
            .UseTaskLists()
            .UseMathematics()
            .UseEmphasisExtras()
            .UseAutoLinks()
            .UseListExtras()
            .UseYamlFrontMatter()
            .UseAutoIdentifiers(AutoIdentifierOptions.GitHub)
            .Build();

        public static readonly FontFamily Mono = new FontFamily("Cascadia Mono, Consolas, Courier New");
        public static readonly FontFamily Body = new FontFamily("Segoe UI");
        static readonly FontFamily Symbol = new FontFamily("Segoe UI Symbol, Segoe UI Emoji");
        static readonly double[] HScale = { 2.0, 1.5, 1.25, 1.0, 0.9, 0.85 };

        readonly Theme T;
        readonly string baseDir;
        readonly double fs;
        readonly Action<string> onLink;
        int listDepth;

        public readonly List<HeadingInfo> Headings = new List<HeadingInfo>();
        public readonly Dictionary<string, TextElement> Anchors = new Dictionary<string, TextElement>(StringComparer.OrdinalIgnoreCase);
        public int Words;

        public MdRenderer(Theme theme, string baseDir, double fontSize, Action<string> onLink)
        {
            T = theme;
            this.baseDir = baseDir ?? Environment.CurrentDirectory;
            fs = fontSize;
            this.onLink = onLink ?? (u => { });
        }

        public FlowDocument Render(string markdown)
        {
            var doc = new FlowDocument();
            doc.FontFamily = Body;
            doc.FontSize = fs;
            doc.Foreground = T.Fg;
            doc.Background = T.Bg;
            doc.TextAlignment = TextAlignment.Left;
            doc.LineHeight = fs * 1.55;
            doc.PagePadding = new Thickness(40, 20, 40, 80);
            doc.IsHyphenationEnabled = false;
            doc.IsOptimalParagraphEnabled = false;

            string md = (markdown ?? "").Replace("\r\n", "\n");
            Words = Regex.Matches(md, @"[\p{L}\p{N}]+").Count;
            MarkdownDocument tree = Markdown.Parse(md, Pipeline);
            RenderBlocks(tree, doc.Blocks, false);
            return doc;
        }

        // ---------------------------------------------------------------- blocks

        void RenderBlocks(ContainerBlock container, BlockCollection target, bool tight)
        {
            foreach (MBlock b in container)
            {
                WBlock w = RenderBlock(b, tight);
                if (w != null) target.Add(w);
            }
        }

        WBlock RenderBlock(MBlock b, bool tight)
        {
            if (b is YamlFrontMatterBlock || b is LinkReferenceDefinitionGroup) return null;
            var heading = b as HeadingBlock; if (heading != null) return Heading(heading);
            var math = b as MathBlock; if (math != null) return MathBlockElement(math);
            var code = b as CodeBlock; if (code != null) return Code(code);
            var para = b as ParagraphBlock; if (para != null) return Para(para, tight);
            var list = b as ListBlock; if (list != null) return ListElement(list);
            var alert = b as AlertBlock; if (alert != null) return Alert(alert);
            var quote = b as QuoteBlock; if (quote != null) return Quote(quote);
            var table = b as MTable; if (table != null) return TableElement(table);
            if (b is ThematicBreakBlock) return Rule();
            var html = b as HtmlBlock; if (html != null) return Html(html);
            var notes = b as FootnoteGroup; if (notes != null) return Footnotes(notes);
            var cont = b as ContainerBlock;
            if (cont != null)
            {
                var s = new Section();
                RenderBlocks(cont, s.Blocks, tight);
                return s;
            }
            var leaf = b as LeafBlock;
            if (leaf != null)
            {
                var p = NewPara();
                if (leaf.Inline != null) AddInlines(leaf.Inline, p.Inlines);
                else AddText(p.Inlines, leaf.Lines.ToString());
                return p;
            }
            return null;
        }

        Paragraph NewPara()
        {
            var p = new Paragraph();
            p.Margin = new Thickness(0, 0, 0, fs * 0.85);
            return p;
        }

        WBlock Heading(HeadingBlock h)
        {
            int lvl = Math.Max(1, Math.Min(6, h.Level));
            var p = new Paragraph();
            p.FontSize = fs * HScale[lvl - 1];
            p.FontWeight = FontWeights.SemiBold;
            p.LineHeight = p.FontSize * 1.3;
            p.Margin = new Thickness(0, lvl <= 2 ? fs * 1.5 : fs * 1.15, 0, fs * 0.6);
            if (lvl <= 2)
            {
                p.BorderBrush = T.Border;
                p.BorderThickness = new Thickness(0, 0, 0, 1);
                p.Padding = new Thickness(0, 0, 0, fs * 0.3);
            }
            if (lvl == 6) p.Foreground = T.Muted;
            if (h.Inline != null) AddInlines(h.Inline, p.Inlines);

            string id = null;
            try { var a = h.GetAttributes(); if (a != null) id = a.Id; } catch { }
            if (!string.IsNullOrEmpty(id) && !Anchors.ContainsKey(id)) Anchors[id] = p;
            Headings.Add(new HeadingInfo { Level = lvl, Text = PlainText(h.Inline), Id = id, Element = p });
            return p;
        }

        WBlock Para(ParagraphBlock pb, bool tight)
        {
            var p = NewPara();
            if (tight) p.Margin = new Thickness(0, 0, 0, fs * 0.2);
            if (pb.Inline != null) AddInlines(pb.Inline, p.Inlines);
            if (IsDisplayOnly(pb.Inline))
            {
                // $$ ... $$ written on one line is parsed as inline maths: centre it like a display block.
                p.TextAlignment = TextAlignment.Center;
                p.LineHeight = double.NaN;
            }
            return p;
        }

        WBlock Code(CodeBlock cb)
        {
            string lang = "";
            var fenced = cb as FencedCodeBlock;
            if (fenced != null && !string.IsNullOrWhiteSpace(fenced.Info)) lang = fenced.Info.Trim().ToLowerInvariant();
            string code = cb.Lines.ToString().Replace("\t", "    ").TrimEnd('\n');

            var sec = new Section();
            sec.Background = T.CodeBg;
            sec.BorderBrush = T.Border;
            sec.BorderThickness = new Thickness(1);
            sec.Padding = new Thickness(14, 6, 14, 10);
            sec.Margin = new Thickness(0, 0, 0, fs * 0.9);

            var head = new Paragraph();
            head.TextAlignment = TextAlignment.Right;
            head.Margin = new Thickness(0);
            head.FontSize = fs * 0.72;
            head.LineHeight = fs * 0.95;
            head.Foreground = T.Muted;
            if (lang.Length > 0) head.Inlines.Add(new Run(lang + "   "));
            var copyRun = new Run("copy");
            var copy = new Hyperlink(copyRun);
            StyleLink(copy);
            copy.ToolTip = "Copy this code";
            copy.Click += (s, e) =>
            {
                try { Clipboard.SetText(code); copyRun.Text = "copied ✓"; }
                catch { copyRun.Text = "clipboard busy"; }
            };
            head.Inlines.Add(copy);
            sec.Blocks.Add(head);

            var p = new Paragraph();
            p.FontFamily = Mono;
            p.FontSize = fs * 0.86;
            p.LineHeight = fs * 0.86 * 1.5;
            p.Margin = new Thickness(0);
            Highlight.Fill(p.Inlines, code, lang, T);
            sec.Blocks.Add(p);

            if (lang == "mermaid")
            {
                var note = new Paragraph(new Run("Mermaid diagram source (diagrams are not drawn in this reader)."));
                note.FontSize = fs * 0.75; note.Foreground = T.Muted; note.Margin = new Thickness(0, 6, 0, 0);
                sec.Blocks.Add(note);
            }
            return sec;
        }

        WBlock MathBlockElement(MathBlock mb)
        {
            var el = Tex.Make(mb.Lines.ToString(), true, fs * 1.25, T, Mono);
            // A centred paragraph holding the formula inline: BlockUIContainer would left-align it.
            var c = new Paragraph(new InlineUIContainer(el));
            c.TextAlignment = TextAlignment.Center;
            c.LineHeight = double.NaN;
            c.Margin = new Thickness(0, fs * 0.2, 0, fs * 0.9);
            return c;
        }

        WBlock ListElement(ListBlock lb)
        {
            var l = new WList();
            l.Margin = new Thickness(0, 0, 0, listDepth == 0 ? fs * 0.85 : fs * 0.1);
            l.Padding = new Thickness(fs * 1.7, 0, 0, 0);
            l.MarkerOffset = fs * 0.55;
            if (lb.IsOrdered)
            {
                switch (lb.BulletType)
                {
                    case 'a': l.MarkerStyle = TextMarkerStyle.LowerLatin; break;
                    case 'A': l.MarkerStyle = TextMarkerStyle.UpperLatin; break;
                    case 'i': l.MarkerStyle = TextMarkerStyle.LowerRoman; break;
                    case 'I': l.MarkerStyle = TextMarkerStyle.UpperRoman; break;
                    default: l.MarkerStyle = TextMarkerStyle.Decimal; break;
                }
                int start;
                if (int.TryParse(lb.OrderedStart, out start) && start > 0) l.StartIndex = start;
            }
            else
            {
                l.MarkerStyle = listDepth % 3 == 0 ? TextMarkerStyle.Disc : listDepth % 3 == 1 ? TextMarkerStyle.Circle : TextMarkerStyle.Square;
            }

            bool tight = !lb.IsLoose, allTasks = true;
            listDepth++;
            foreach (MBlock item in lb)
            {
                var li = item as ListItemBlock;
                if (li == null) continue;
                if (!IsTask(li)) allTasks = false;
                var w = new WListItem();
                RenderBlocks(li, w.Blocks, tight);
                l.ListItems.Add(w);
            }
            listDepth--;
            if (allTasks && !lb.IsOrdered && l.ListItems.Count > 0)
            {
                l.MarkerStyle = TextMarkerStyle.None;
                l.Padding = new Thickness(fs * 0.5, 0, 0, 0);
            }
            return l;
        }

        static bool IsDisplayOnly(ContainerInline c)
        {
            if (c == null) return false;
            int display = 0;
            for (MInline i = c.FirstChild; i != null; i = i.NextSibling)
            {
                var m = i as MathInline;
                if (m != null && m.DelimiterCount > 1) { display++; continue; }
                if (i is LineBreakInline) continue;
                var lit = i as LiteralInline;
                if (lit != null && lit.Content.ToString().Trim().Length == 0) continue;
                return false;
            }
            return display > 0;
        }

        static bool IsTask(ListItemBlock li)
        {
            var p = li.Count > 0 ? li[0] as ParagraphBlock : null;
            return p != null && p.Inline != null && p.Inline.FirstChild is TaskList;
        }

        WBlock Quote(QuoteBlock q)
        {
            var s = new Section();
            s.BorderBrush = T.Border;
            s.BorderThickness = new Thickness(4, 0, 0, 0);
            s.Padding = new Thickness(fs, 2, 0, 2);
            s.Margin = new Thickness(0, 0, 0, fs * 0.85);
            s.Foreground = T.Muted;
            RenderBlocks(q, s.Blocks, false);
            TrimLast(s.Blocks);
            return s;
        }

        WBlock Alert(AlertBlock a)
        {
            string kind = a.Kind.ToString().ToUpperInvariant();
            Brush c; string title;
            switch (kind)
            {
                case "TIP": c = T.Tip; title = "✔  Tip"; break;
                case "IMPORTANT": c = T.Important; title = "❗  Important"; break;
                case "WARNING": c = T.Warning; title = "⚠  Warning"; break;
                case "CAUTION": c = T.Caution; title = "⛔  Caution"; break;
                default: c = T.Note; title = "ℹ  Note"; break;
            }
            var s = new Section();
            s.BorderBrush = c;
            s.BorderThickness = new Thickness(4, 0, 0, 0);
            s.Padding = new Thickness(fs, 4, 0, 4);
            s.Margin = new Thickness(0, 0, 0, fs * 0.85);
            var tp = new Paragraph(new Run(title));
            tp.Foreground = c; tp.FontWeight = FontWeights.SemiBold; tp.Margin = new Thickness(0, 0, 0, fs * 0.3);
            s.Blocks.Add(tp);
            RenderBlocks(a, s.Blocks, false);
            TrimLast(s.Blocks);
            return s;
        }

        WBlock TableElement(MTable mt)
        {
            var rows = mt.OfType<MTableRow>().ToList();
            // Pipe tables leave ColumnIndex at 0, grid tables fill it in: use it only when it varies.
            bool useIndex = rows.Any(r => r.OfType<MTableCell>().Any(c => c.ColumnIndex > 0));
            var colOf = new Dictionary<MTableCell, int>();
            int ncol = 1;
            foreach (var r in rows)
            {
                int pos = 0;
                foreach (var cell in r.OfType<MTableCell>())
                {
                    int idx = useIndex ? Math.Max(0, cell.ColumnIndex) : pos;
                    colOf[cell] = idx;
                    pos = idx + Math.Max(1, cell.ColumnSpan);
                    ncol = Math.Max(ncol, pos);
                }
            }
            var len = new double[ncol];
            foreach (var r in rows)
                foreach (var cell in r.OfType<MTableCell>())
                {
                    if (cell.ColumnSpan > 1) continue;
                    int L = CellText(cell).Length;
                    if (L > len[colOf[cell]]) len[colOf[cell]] = L;
                }

            var t = new WTable();
            t.CellSpacing = 0;
            t.BorderBrush = T.Border;
            t.BorderThickness = new Thickness(1, 1, 0, 0);
            t.Margin = new Thickness(0, 0, 0, fs * 0.9);
            for (int i = 0; i < ncol; i++)
            {
                // Width by content: short columns stay narrow, prose columns get the room.
                double w = Math.Sqrt(Math.Max(3, Math.Min(len[i], 90))) + 1;
                t.Columns.Add(new TableColumn { Width = new GridLength(w, GridUnitType.Star) });
            }

            var group = new TableRowGroup();
            t.RowGroups.Add(group);
            int bodyRow = 0;
            foreach (var r in rows)
            {
                // A blank header (| | |) is only there to make the table legal Markdown: hide it.
                if (r.IsHeader && r.OfType<MTableCell>().All(c => CellText(c).Trim().Length == 0)) continue;
                var wr = new WTableRow();
                if (r.IsHeader) { wr.Background = T.HeaderBg; wr.FontWeight = FontWeights.SemiBold; }
                else { if (bodyRow % 2 == 1) wr.Background = T.StripeBg; bodyRow++; }
                foreach (var cell in r.OfType<MTableCell>())
                {
                    var wc = new WTableCell();
                    wc.BorderBrush = T.Border;
                    wc.BorderThickness = new Thickness(0, 0, 1, 1);
                    wc.Padding = new Thickness(fs * 0.6, fs * 0.3, fs * 0.6, fs * 0.3);
                    if (cell.ColumnSpan > 1) wc.ColumnSpan = cell.ColumnSpan;
                    if (cell.RowSpan > 1) wc.RowSpan = cell.RowSpan;
                    int ci = colOf[cell];
                    if (ci < mt.ColumnDefinitions.Count)
                    {
                        var al = mt.ColumnDefinitions[ci].Alignment;
                        if (al.HasValue)
                            wc.TextAlignment = al.Value == MAlign.Center ? TextAlignment.Center
                                             : al.Value == MAlign.Right ? TextAlignment.Right : TextAlignment.Left;
                    }
                    RenderBlocks(cell, wc.Blocks, true);
                    foreach (WBlock blk in wc.Blocks) blk.Margin = new Thickness(0);
                    wr.Cells.Add(wc);
                }
                group.Rows.Add(wr);
            }
            return t;
        }

        static string CellText(MTableCell cell)
        {
            var sb = new StringBuilder();
            foreach (var p in cell.OfType<LeafBlock>())
                if (p.Inline != null) sb.Append(PlainText(p.Inline));
            return sb.ToString();
        }

        WBlock Rule()
        {
            var p = new Paragraph();
            p.Margin = new Thickness(0, fs * 0.8, 0, fs * 1.2);
            p.BorderBrush = T.Border;
            p.BorderThickness = new Thickness(0, 0, 0, 2);
            p.FontSize = 1;
            p.LineHeight = 1;
            return p;
        }

        WBlock Html(HtmlBlock hb)
        {
            string raw = hb.Lines.ToString();
            if (raw.TrimStart().StartsWith("<!--")) return null;
            string text = StripTags(raw).Trim();
            if (text.Length == 0) return null;
            var p = NewPara();
            AddText(p.Inlines, text);
            return p;
        }

        static string StripTags(string s)
        {
            s = Regex.Replace(s, @"<!--[\s\S]*?-->", "");
            s = Regex.Replace(s, @"<br\s*/?>", "\n", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"<[^>]+>", "");
            return System.Net.WebUtility.HtmlDecode(s);
        }

        WBlock Footnotes(FootnoteGroup g)
        {
            var s = new Section();
            s.BorderBrush = T.Border;
            s.BorderThickness = new Thickness(0, 1, 0, 0);
            s.Padding = new Thickness(0, fs * 0.6, 0, 0);
            s.Margin = new Thickness(0, fs, 0, 0);
            s.FontSize = fs * 0.85;
            foreach (var fn in g.OfType<Footnote>())
            {
                var inner = new Section();
                RenderBlocks(fn, inner.Blocks, true);
                var first = inner.Blocks.FirstBlock as Paragraph;
                var num = new Run(fn.Order + ".  ");
                num.Foreground = T.Muted;
                if (first != null)
                {
                    if (first.Inlines.FirstInline != null) first.Inlines.InsertBefore(first.Inlines.FirstInline, num);
                    else first.Inlines.Add(num);
                }
                Anchors["fn:" + fn.Order] = inner;
                s.Blocks.Add(inner);
            }
            return s;
        }

        void TrimLast(BlockCollection blocks)
        {
            var last = blocks.LastBlock;
            if (last != null) last.Margin = new Thickness(last.Margin.Left, last.Margin.Top, last.Margin.Right, 0);
        }

        // ---------------------------------------------------------------- inlines

        void AddInlines(ContainerInline c, InlineCollection target)
        {
            if (c == null) return;
            for (MInline i = c.FirstChild; i != null; i = i.NextSibling) AddInline(i, target);
        }

        void AddInline(MInline i, InlineCollection t)
        {
            var lit = i as LiteralInline;
            if (lit != null) { AddText(t, lit.Content.ToString()); return; }

            var math = i as MathInline;
            if (math != null)
            {
                var el = Tex.Make(math.Content.ToString(), math.DelimiterCount > 1, fs * 1.12, T, Mono);
                var u = new InlineUIContainer(el);
                u.BaselineAlignment = BaselineAlignment.Center;
                t.Add(u);
                return;
            }

            var task = i as TaskList;
            if (task != null)
            {
                var r = new Run(task.Checked ? "☑  " : "☐  ");
                r.FontFamily = Symbol;
                r.Foreground = task.Checked ? T.Tip : T.Muted;
                t.Add(r);
                return;
            }

            var fl = i as FootnoteLink;
            if (fl != null)
            {
                if (fl.IsBackLink)
                {
                    t.Add(LinkTo(" ↩", "#fnref:" + fl.Index));
                }
                else
                {
                    var h = LinkTo("[" + fl.Footnote.Order + "]", "#fn:" + fl.Footnote.Order);
                    h.BaselineAlignment = BaselineAlignment.Superscript;
                    h.FontSize = fs * 0.72;
                    string id = "fnref:" + fl.Index;
                    if (!Anchors.ContainsKey(id)) Anchors[id] = h;
                    t.Add(h);
                }
                return;
            }

            var link = i as LinkInline;
            if (link != null)
            {
                if (link.IsImage) { AddImage(link, t); return; }
                string url = link.GetDynamicUrl != null ? link.GetDynamicUrl() : link.Url;
                url = url ?? "";
                var h = new Hyperlink();
                StyleLink(h);
                h.ToolTip = string.IsNullOrEmpty(link.Title) ? url : link.Title + "\n" + url;
                h.Click += (s, e) => onLink(url);
                AddInlines(link, h.Inlines);
                if (h.Inlines.Count == 0) h.Inlines.Add(new Run(url));
                t.Add(h);
                return;
            }

            var em = i as EmphasisInline;
            if (em != null)
            {
                var sp = new Span();
                char d = em.DelimiterChar;
                int n = em.DelimiterCount;
                if (d == '*' || d == '_') { if (n >= 2) sp.FontWeight = FontWeights.Bold; else sp.FontStyle = FontStyles.Italic; }
                else if (d == '~') { if (n >= 2) sp.TextDecorations = TextDecorations.Strikethrough; else { sp.BaselineAlignment = BaselineAlignment.Subscript; sp.FontSize = fs * 0.75; } }
                else if (d == '^') { sp.BaselineAlignment = BaselineAlignment.Superscript; sp.FontSize = fs * 0.75; }
                else if (d == '+') sp.TextDecorations = TextDecorations.Underline;
                else if (d == '=') sp.Background = T.Mark;
                AddInlines(em, sp.Inlines);
                t.Add(sp);
                return;
            }

            var code = i as CodeInline;
            if (code != null)
            {
                var r = new Run(" " + code.Content + " ");
                r.FontFamily = Mono;
                r.FontSize = fs * 0.86;
                r.Background = T.InlineCodeBg;
                t.Add(r);
                return;
            }

            var auto = i as AutolinkInline;
            if (auto != null)
            {
                string url = auto.IsEmail ? "mailto:" + auto.Url : auto.Url;
                t.Add(LinkTo(auto.Url, url));
                return;
            }

            var br = i as LineBreakInline;
            if (br != null) { if (br.IsHard) t.Add(new LineBreak()); else t.Add(new Run(" ")); return; }

            var hi = i as HtmlInline;
            if (hi != null)
            {
                if (Regex.IsMatch(hi.Tag ?? "", @"^<br\s*/?>$", RegexOptions.IgnoreCase)) t.Add(new LineBreak());
                return; // other inline tags are dropped; the text between them stays
            }

            var ent = i as HtmlEntityInline;
            if (ent != null) { AddText(t, ent.Transcoded.ToString()); return; }

            var delim = i as DelimiterInline;
            if (delim != null) { AddText(t, delim.ToLiteral()); AddInlines(delim, t); return; }

            var cont = i as ContainerInline;
            if (cont != null) { AddInlines(cont, t); return; }

            AddText(t, i.ToString());
        }

        Hyperlink LinkTo(string text, string url)
        {
            var h = new Hyperlink(new Run(text));
            StyleLink(h);
            h.ToolTip = url;
            h.Click += (s, e) => onLink(url);
            return h;
        }

        void StyleLink(Hyperlink h)
        {
            h.Foreground = T.Accent;
            h.TextDecorations = null;
            h.Cursor = Cursors.Hand;
            h.MouseEnter += (s, e) => h.TextDecorations = TextDecorations.Underline;
            h.MouseLeave += (s, e) => h.TextDecorations = null;
        }

        void AddImage(LinkInline link, InlineCollection t)
        {
            string alt = PlainText(link);
            string url = link.Url ?? "";
            string path = ResolveLocal(url, baseDir);
            string[] bitmap = { ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".tif", ".tiff", ".ico" };
            if (path != null && File.Exists(path) && bitmap.Contains(Path.GetExtension(path).ToLowerInvariant()))
            {
                try
                {
                    var bi = new BitmapImage();
                    bi.BeginInit();
                    bi.CacheOption = BitmapCacheOption.OnLoad; // do not keep the file locked
                    bi.UriSource = new Uri(path);
                    bi.EndInit();
                    var img = new Image();
                    img.Source = bi;
                    img.Stretch = Stretch.Uniform;
                    img.StretchDirection = StretchDirection.DownOnly;
                    img.MaxWidth = 860;
                    img.ToolTip = alt.Length > 0 ? alt : Path.GetFileName(path);
                    t.Add(new InlineUIContainer(img));
                    return;
                }
                catch { }
            }
            bool remote = Regex.IsMatch(url, @"^[a-zA-Z][a-zA-Z0-9+.-]*://") && !url.StartsWith("file:", StringComparison.OrdinalIgnoreCase);
            string label = "🖼 " + (alt.Length > 0 ? alt : url) + (remote ? "  (online image: not loaded)" : "  (image not found)");
            var h = LinkTo(label, url);
            t.Add(h);
        }

        /// <summary>Local path for a relative or file: URL, or null when it is not a local file reference.</summary>
        public static string ResolveLocal(string url, string baseDir)
        {
            if (string.IsNullOrEmpty(url)) return null;
            string u = url;
            int cut = u.IndexOfAny(new[] { '#', '?' });
            if (cut >= 0) u = u.Substring(0, cut);
            if (u.Length == 0) return null;
            try
            {
                if (u.StartsWith("file:", StringComparison.OrdinalIgnoreCase)) return new Uri(u).LocalPath;
                if (Regex.IsMatch(u, @"^[a-zA-Z][a-zA-Z0-9+.-]+:") && !Regex.IsMatch(u, @"^[a-zA-Z]:[\\/]")) return null;
                u = Uri.UnescapeDataString(u).Replace('/', Path.DirectorySeparatorChar);
                return Path.GetFullPath(Path.IsPathRooted(u) ? u : Path.Combine(baseDir, u));
            }
            catch { return null; }
        }

        static void AddText(InlineCollection t, string s)
        {
            if (string.IsNullOrEmpty(s)) return;
            string[] parts = s.Split('\n');
            for (int k = 0; k < parts.Length; k++)
            {
                if (k > 0) t.Add(new LineBreak());
                if (parts[k].Length > 0) t.Add(new Run(parts[k]));
            }
        }

        public static string PlainText(ContainerInline c)
        {
            var sb = new StringBuilder();
            AppendPlain(c, sb);
            return Regex.Replace(sb.ToString(), @"\s+", " ").Trim();
        }

        static void AppendPlain(ContainerInline c, StringBuilder sb)
        {
            if (c == null) return;
            for (MInline i = c.FirstChild; i != null; i = i.NextSibling)
            {
                var lit = i as LiteralInline; if (lit != null) { sb.Append(lit.Content.ToString()); continue; }
                var code = i as CodeInline; if (code != null) { sb.Append(code.Content); continue; }
                var math = i as MathInline; if (math != null) { sb.Append(math.Content.ToString()); continue; }
                var ent = i as HtmlEntityInline; if (ent != null) { sb.Append(ent.Transcoded.ToString()); continue; }
                if (i is LineBreakInline) { sb.Append(' '); continue; }
                var cont = i as ContainerInline; if (cont != null) AppendPlain(cont, sb);
            }
        }
    }
}
