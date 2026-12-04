using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using WpfMath.Controls;
using WpfMath.Parsers;

namespace MdReader
{
    /// <summary>Turns TeX source into a native WPF element with WpfMath. KaTeX/MathJax-only commands
    /// are rewritten to ones WpfMath knows; anything still unparsable falls back to the raw source.</summary>
    static class Tex
    {
        // KaTeX/MathJax commands -> the nearest form WpfMath draws (each checked with --tex-check).
        static readonly Dictionary<string, string> Alias = new Dictionary<string, string>
        {
            { "dfrac", @"\frac" }, { "tfrac", @"\frac" }, { "cfrac", @"\frac" }, { "tbinom", @"\binom" }, { "dbinom", @"\binom" },
            { "lvert", "|" }, { "rvert", "|" }, { "vert", "|" }, { "mid", @"\;|\;" }, { "nmid", @"\;\not|\;" },
            { "lVert", @"\|" }, { "rVert", @"\|" }, { "Vert", @"\|" },
            { "implies", @"\;\Rightarrow\;" }, { "impliedby", @"\;\Leftarrow\;" }, { "iff", @"\;\Leftrightarrow\;" },
            { "Longrightarrow", @"\Rightarrow" }, { "Longleftarrow", @"\Leftarrow" }, { "Longleftrightarrow", @"\Leftrightarrow" },
            { "longrightarrow", @"\rightarrow" }, { "longleftarrow", @"\leftarrow" }, { "longleftrightarrow", @"\leftrightarrow" },
            { "mapsto", @"\text{↦}" }, { "vdots", @"\text{⋮}" }, { "ddots", @"\text{⋱}" },
            { "nexists", @"\not\exists" }, { "nleq", @"\not\leq" }, { "ngeq", @"\not\geq" },
            { "subsetneq", @"\text{⊊}" }, { "supsetneq", @"\text{⊋}" }, { "degree", @"^\circ" },
            { "iiint", @"\int\!\!\int\!\!\int" },
            { "operatorname", @"\mathrm" }, { "boldsymbol", @"\mathrm" }, { "bm", @"\mathrm" }, { "mathbf", @"\mathrm" }, { "bf", @"\mathrm" },
            { "textbf", @"\mathrm" }, { "textit", @"\mathit" }, { "textrm", @"\text" }, { "texttt", @"\mathrm" }, { "mathtt", @"\mathrm" },
            { "mathsf", @"\mathrm" }, { "mbox", @"\text" }, { "hbox", @"\text" },
            { "overbrace", @"\overline" }, { "underbrace", @"\underline" }, { "overrightarrow", @"\vec" }, { "overleftarrow", @"\overline" },
            { "boxed", "" }, { "fbox", "" },
            { "textstyle", "" }, { "scriptstyle", "" }, { "displaystyle", "" }, { "limits", "" }, { "nolimits", "" }, { "mathop", "" },
            { "notin", @"\not\in" }, { "iint", @"\int\!\!\int" }, { "iiiint", @"\int\!\!\int\!\!\int\!\!\int" },
            { "big", "" }, { "Big", "" }, { "bigg", "" }, { "Bigg", "" }, { "bigl", "" }, { "Bigl", "" }, { "biggl", "" }, { "Biggl", "" },
            { "bigr", "" }, { "Bigr", "" }, { "biggr", "" }, { "Biggr", "" }, { "bigm", "" }, { "Bigm", "" },
            { "quad", @"\;\;\;" }, { "qquad", @"\;\;\;\;\;\;" },
            { "le", @"\leq" }, { "ge", @"\geq" }, { "ne", @"\neq" }, { "lnot", @"\neg" },
            { "varnothing", @"\emptyset" }, { "land", @"\wedge" }, { "lor", @"\vee" },
            { "dots", @"\ldots" }, { "dotsc", @"\ldots" }, { "dotsb", @"\cdots" },
            { "gets", @"\leftarrow" }, { "to", @"\rightarrow" }, { "colon", ":" },
            { "lbrace", @"\{" }, { "rbrace", @"\}" },
            { "bmod", @"\;\mathrm{mod}\;" },
        };

        static readonly Dictionary<string, string> Blackboard = new Dictionary<string, string>
        {
            { "R", "ℝ" }, { "Z", "ℤ" }, { "N", "ℕ" }, { "Q", "ℚ" }, { "C", "ℂ" }, { "P", "ℙ" }, { "H", "ℍ" },
        };

        static readonly Regex Cmd = new Regex(@"\\([A-Za-z]+)", RegexOptions.Compiled);
        static readonly Regex Tag = new Regex(@"\\tag\*?\{[^}]*\}", RegexOptions.Compiled);
        static readonly Regex Pmod = new Regex(@"\\pmod\s*(?:\{([^}]*)\}|([A-Za-z0-9]))", RegexOptions.Compiled);
        static readonly Regex CtrlSpace = new Regex(@"(?<!\\)\\ |~", RegexOptions.Compiled);
        static readonly Regex Hspace = new Regex(@"\\[hv]space\*?\{[^}]*\}|\\phantom\{[^}]*\}", RegexOptions.Compiled);
        // R_\text{max}  ->  R_{\text{max}}  (WpfMath needs the braces)
        static readonly Regex ScriptCmd = new Regex(@"([_^])\s*(\\[A-Za-z]+\s*\{[^{}]*\})", RegexOptions.Compiled);
        static readonly Regex ScriptTextBraced = new Regex(@"([_^])\{\s*\\(?:text|textrm|mbox)\s*\{([^{}]*)\}\s*\}", RegexOptions.Compiled);
        static readonly Regex ScriptText = new Regex(@"([_^])\s*\\(?:text|textrm|mbox)\s*\{([^{}]*)\}", RegexOptions.Compiled);
        static readonly Regex MathBb =new Regex(@"\\mathbb\s*\{\s*([A-Za-z])\s*\}|\\mathbb\s+([A-Za-z])", RegexOptions.Compiled);
        static readonly Regex Escaped = new Regex(@"(?<!\\)\\([$&#_])", RegexOptions.Compiled);
        static readonly Regex OverSet = new Regex(@"\\(overset|stackrel|underset)\s*\{([^{}]*)\}\s*\{([^{}]*)\}", RegexOptions.Compiled);
        static readonly Regex XArrow = new Regex(@"\\x(right|left)arrow\s*\{([^{}]*)\}", RegexOptions.Compiled);
        static readonly Regex OverChoose = new Regex(@"\{([^{}]*)\\(over|choose)([^{}]*)\}", RegexOptions.Compiled);
        static readonly Regex Env = new Regex(@"\\begin\{(matrix|bmatrix|Bmatrix|vmatrix|Vmatrix|smallmatrix|cases|aligned|align\*?|gathered|gather\*?|split|array|eqnarray\*?)\}(\{[^}]*\})?([\s\S]*?)\\end\{\1\}", RegexOptions.Compiled);
        static readonly Dictionary<string, string> Errors = new Dictionary<string, string>();

        public static string Fix(string tex)
        {
            string s = Tag.Replace(tex, "");
            s = Pmod.Replace(s, @"\;(\mathrm{mod}\;$1$2)");
            s = Hspace.Replace(s, @"\;");
            s = CtrlSpace.Replace(s, @"\;");
            s = Escaped.Replace(s, @"\text{$1}");
            s = MathBb.Replace(s, m =>
            {
                string letter = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value, u;
                return Blackboard.TryGetValue(letter, out u) ? @"\text{" + u + "}" : @"\mathrm{" + letter + "}";
            });
            s = OverSet.Replace(s, m => "{" + m.Groups[3].Value + "}" + (m.Groups[1].Value == "underset" ? "_" : "^") + "{" + m.Groups[2].Value + "}");
            s = XArrow.Replace(s, m => @"\" + m.Groups[1].Value + "arrow^{" + m.Groups[2].Value + "}");
            s = OverChoose.Replace(s, m => (m.Groups[2].Value == "over" ? @"\frac{" : @"\binom{") + m.Groups[1].Value.Trim() + "}{" + m.Groups[3].Value.Trim() + "}");
            for (int guard = 0; guard < 8 && Env.IsMatch(s); guard++)
                s = Env.Replace(s, m =>
                {
                    string body = @"\matrix{" + m.Groups[3].Value + "}";
                    switch (m.Groups[1].Value)
                    {
                        case "bmatrix": return @"\left[" + body + @"\right]";
                        case "Bmatrix": return @"\left\{" + body + @"\right\}";
                        case "vmatrix": return @"\left|" + body + @"\right|";
                        case "Vmatrix": return @"\left\|" + body + @"\right\|";
                        case "cases": return @"\left\{\matrix{" + m.Groups[3].Value.Replace("&", @"&\;\;\;") + @"}\right.";
                        default: return body;
                    }
                });
            // \text is not shrunk in sub/superscripts by WpfMath, \mathrm is: R_{\text{eq}} -> R_{\mathrm{eq}}
            s = ScriptTextBraced.Replace(s, m => m.Groups[1].Value + @"{\mathrm{" + m.Groups[2].Value.Replace(" ", @"\;") + "}}");
            s = ScriptText.Replace(s, m => m.Groups[1].Value + @"{\mathrm{" + m.Groups[2].Value.Replace(" ", @"\;") + "}}");
            s = ScriptCmd.Replace(s, "$1{$2}");
            s = Cmd.Replace(s, m =>
            {
                string rep;
                return Alias.TryGetValue(m.Groups[1].Value, out rep) ? rep : m.Value;
            });
            return s.Trim();
        }

        /// <summary>Display maths with bare line breaks (\\) becomes a one-column \matrix.</summary>
        public static string FixDisplay(string tex)
        {
            string s = Fix(tex);
            if (s.Contains(@"\\") && !s.Contains(@"\matrix") && !s.Contains(@"\begin")) s = @"\matrix{" + s + "}";
            return s;
        }

        /// <summary>Null when WpfMath can parse it, otherwise the parser's message.</summary>
        public static string Check(string fixedTex)
        {
            string err;
            if (Errors.TryGetValue(fixedTex, out err)) return err;
            try { WpfTeXFormulaParser.Instance.Parse(fixedTex); err = null; }
            catch (Exception ex) { err = ex.InnerException != null ? ex.InnerException.Message : ex.Message; }
            Errors[fixedTex] = err;
            return err;
        }

        public static FrameworkElement Make(string tex, bool display, double scale, Theme t, FontFamily mono)
        {
            string src = (tex ?? "").Trim();
            string fixedTex = display ? FixDisplay(src) : Fix(src);
            string err = fixedTex.Length == 0 ? "empty formula" : Check(fixedTex);
            string shown = display ? "$$" + src + "$$" : "$" + src + "$";
            var menu = new ContextMenu();
            var copy = new MenuItem { Header = "Copy TeX source" };
            copy.Click += (s, e) => { try { Clipboard.SetText(shown); } catch { } };
            menu.Items.Add(copy);

            if (err == null)
            {
                var fc = new FormulaControl();
                fc.Formula = fixedTex;
                fc.Scale = scale;
                fc.Foreground = t.Fg;
                fc.SnapsToDevicePixels = true;
                fc.ToolTip = shown;
                fc.ContextMenu = menu;
                if (display)
                {
                    fc.HorizontalAlignment = HorizontalAlignment.Center;
                    fc.Margin = new Thickness(0, 4, 0, 4);
                }
                return fc;
            }
            var tb = new TextBlock(new Run(shown));
            tb.FontFamily = mono;
            tb.FontSize = scale * 0.78;
            tb.Foreground = t.Caution;
            tb.ToolTip = "Could not draw this formula: " + err;
            tb.ContextMenu = menu;
            tb.TextWrapping = TextWrapping.Wrap;
            if (display) tb.HorizontalAlignment = HorizontalAlignment.Center;
            return tb;
        }

        /// <summary>Developer check: one formula per line in, OK/FAIL per line out.</summary>
        public static int CheckFile(string input, string output)
        {
            var sb = new StringBuilder();
            int bad = 0;
            foreach (string raw in File.ReadAllLines(input))
            {
                string line = raw.Trim();
                if (line.Length == 0) continue;
                string f = Fix(line);
                if (f.Contains(@"\\") && !f.Contains(@"matrix")) f = FixDisplay(line);
                string err = Check(f);
                if (err != null) bad++;
                sb.AppendLine((err == null ? "OK   " : "FAIL ") + line + (err == null ? "" : "   -> " + err));
            }
            sb.AppendLine("failures: " + bad);
            File.WriteAllText(output, sb.ToString());
            return bad;
        }
    }
}
