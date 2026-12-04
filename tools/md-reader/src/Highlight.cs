using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace MdReader
{
    /// <summary>Small regex highlighter for the languages in this repo: C, shell, Python, PowerShell, JSON.</summary>
    static class Highlight
    {
        static readonly Dictionary<string, Regex> Cache = new Dictionary<string, Regex>();

        static string Words(string list)
        {
            return @"\b(?:" + string.Join("|", list.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) + @")\b";
        }

        const string Num = @"\b(?:0[xX][0-9a-fA-F]+|0[bB][01]+|\d+(?:\.\d+)?(?:[eE][+-]?\d+)?)[uUlLfF]*\b";

        static string Family(string lang)
        {
            switch (lang)
            {
                case "c": case "h": case "cpp": case "c++": case "cc": case "hpp": case "java": case "js":
                case "javascript": case "ts": case "typescript": case "cs": case "csharp": case "go":
                case "rust": case "rs": case "json": case "jsonc":
                    return "c";
                case "sh": case "bash": case "shell": case "zsh": case "console": case "terminal": case "shell-session":
                    return "sh";
                case "py": case "python": case "python3":
                    return "py";
                case "ps1": case "powershell": case "pwsh": case "ps":
                    return "ps";
                default:
                    return null;
            }
        }

        static Regex Build(string family)
        {
            string com, str, pre = null, kw, typ, var = null;
            switch (family)
            {
                case "c":
                    com = @"//[^\n]*|/\*[\s\S]*?\*/";
                    str = @"""(?:\\.|[^""\\\n])*""|'(?:\\.|[^'\\\n])*'";
                    pre = @"^[ \t]*\#[ \t]*[a-z]+\b[^\n]*";
                    kw = Words("break case const continue default do else enum extern for goto if inline register restrict return sizeof static struct switch typedef union volatile while true false NULL nullptr class public private protected new delete this namespace using template typename virtual try catch throw import package function var let async await yield fn impl mut match pub use mod trait loop");
                    typ = Words("int char float double long short unsigned signed void bool size_t ssize_t FILE uint8_t uint16_t uint32_t uint64_t int8_t int16_t int32_t int64_t _Bool string String auto");
                    break;
                case "sh":
                    com = @"(?<=^|[ \t;])\#[^\n]*";
                    str = @"""(?:\\.|[^""\\])*""|'[^']*'";
                    var = @"\$\{[^}\n]*\}|\$[A-Za-z_][A-Za-z0-9_]*|\$[0-9#?@*$!]";
                    kw = Words("if then else elif fi for while until do done case esac in function return local export readonly declare unset shift exit break continue source alias select");
                    typ = Words("echo printf cd ls pwd cat grep egrep sed awk find sort uniq wc head tail cut tr tee xargs chmod chown mkdir rmdir rm cp mv ln touch git gcc clang make mingw32-make vim less man diff tar gzip ssh test read set file which whoami date");
                    break;
                case "py":
                    com = @"\#[^\n]*";
                    str = @"""""""[\s\S]*?""""""|'''[\s\S]*?'''|[rbfRBF]{0,2}""(?:\\.|[^""\\\n])*""|[rbfRBF]{0,2}'(?:\\.|[^'\\\n])*'";
                    kw = Words("False None True and as assert async await break class continue def del elif else except finally for from global if import in is lambda nonlocal not or pass raise return try while with yield");
                    typ = Words("int float str list dict set tuple bool bytes print len range open self");
                    break;
                default: // ps
                    com = @"<\#[\s\S]*?\#>|\#[^\n]*";
                    str = @"""(?:`.|[^""`])*""|'[^']*'";
                    var = @"\$\{[^}]*\}|\$[A-Za-z_][\w:]*";
                    kw = "(?i:" + Words("if else elseif foreach for while do until switch function param return begin process end try catch finally throw break continue in") + ")";
                    typ = @"\b[A-Z][a-z]+-[A-Z][A-Za-z]+\b";
                    break;
            }
            string all = "(?<com>" + com + ")|(?<str>" + str + ")";
            if (pre != null) all += "|(?<pre>" + pre + ")";
            if (var != null) all += "|(?<var>" + var + ")";
            all += "|(?<typ>" + typ + ")|(?<kw>" + kw + ")|(?<num>" + Num + ")";
            return new Regex(all, RegexOptions.Multiline | RegexOptions.CultureInvariant);
        }

        static Regex For(string lang)
        {
            string fam = Family(lang ?? "");
            if (fam == null) return null;
            Regex rx;
            if (!Cache.TryGetValue(fam, out rx)) { rx = Build(fam); Cache[fam] = rx; }
            return rx;
        }

        public static void Fill(InlineCollection target, string code, string lang, Theme t)
        {
            Regex rx = For(lang);
            if (rx == null) { Add(target, code, null, false); return; }
            int pos = 0;
            foreach (Match m in rx.Matches(code))
            {
                if (m.Length == 0) continue;
                if (m.Index > pos) Add(target, code.Substring(pos, m.Index - pos), null, false);
                Brush b; bool italic = false;
                if (m.Groups["com"].Success) { b = t.Com; italic = true; }
                else if (m.Groups["str"].Success) b = t.Str;
                else if (m.Groups["pre"].Success) b = t.Pre;
                else if (m.Groups["var"].Success) b = t.Var;
                else if (m.Groups["typ"].Success) b = t.Typ;
                else if (m.Groups["kw"].Success) b = t.Kw;
                else b = t.Num;
                Add(target, m.Value, b, italic);
                pos = m.Index + m.Length;
            }
            if (pos < code.Length) Add(target, code.Substring(pos), null, false);
        }

        static void Add(InlineCollection t, string s, Brush b, bool italic)
        {
            string[] parts = s.Split('\n');
            for (int i = 0; i < parts.Length; i++)
            {
                if (i > 0) t.Add(new LineBreak());
                if (parts[i].Length == 0) continue;
                var r = new Run(parts[i]);
                if (b != null) r.Foreground = b;
                if (italic) r.FontStyle = FontStyles.Italic;
                t.Add(r);
            }
        }
    }
}
