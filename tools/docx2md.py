#!/usr/bin/env python3
"""docx2md: turn a Word file (.docx) into Markdown, word for word, for filing and grading.

    python -I tools/docx2md.py <in.docx> <out.md>      pictures go to <out folder>/img/<out name>-N.<ext>

Standard library only. Keeps: headings, paragraphs, bold/italic, lists, tables, line breaks, pictures, links' text and
Word equations (as $LaTeX$). Tracked deletions are dropped, insertions kept. The author name and other document
properties are never copied. Anything it cannot convert is marked [?] and counted at the end.
"""
import os
import re
import sys
import xml.etree.ElementTree as ET
import zipfile

W = "{http://schemas.openxmlformats.org/wordprocessingml/2006/main}"
M = "{http://schemas.openxmlformats.org/officeDocument/2006/math}"
A = "{http://schemas.openxmlformats.org/drawingml/2006/main}"
R = "{http://schemas.openxmlformats.org/officeDocument/2006/relationships}"
MC = "{http://schemas.openxmlformats.org/markup-compatibility/2006}"
V = "{urn:schemas-microsoft-com:vml}"

SYM = {"×": r"\times ", "·": r"\cdot ", "⋅": r"\cdot ", "÷": r"\div ", "±": r"\pm ", "∓": r"\mp ", "≤": r"\le ", "≥": r"\ge ",
       "≠": r"\ne ", "≈": r"\approx ", "≡": r"\equiv ", "→": r"\to ", "←": r"\leftarrow ", "↔": r"\leftrightarrow ", "⇒": r"\Rightarrow ",
       "⇔": r"\Leftrightarrow ", "∞": r"\infty ", "∈": r"\in ", "∉": r"\notin ", "⊂": r"\subset ", "⊆": r"\subseteq ",
       "∪": r"\cup ", "∩": r"\cap ", "∅": r"\emptyset ", "∀": r"\forall ", "∃": r"\exists ", "¬": r"\neg ", "∧": r"\land ",
       "∨": r"\lor ", "⊕": r"\oplus ", "∂": r"\partial ", "∇": r"\nabla ", "∴": r"\therefore ", "…": r"\ldots ", "⋯": r"\cdots ",
       "−": "-", "′": "'", "°": r"^\circ ", "ℝ": r"\mathbb{R}", "ℕ": r"\mathbb{N}", "ℤ": r"\mathbb{Z}", "ℚ": r"\mathbb{Q}",
       "α": r"\alpha ", "β": r"\beta ", "γ": r"\gamma ", "δ": r"\delta ", "ε": r"\varepsilon ", "ϵ": r"\epsilon ", "θ": r"\theta ",
       "λ": r"\lambda ", "μ": r"\mu ", "π": r"\pi ", "ρ": r"\rho ", "σ": r"\sigma ", "τ": r"\tau ", "φ": r"\varphi ", "ϕ": r"\phi ",
       "ω": r"\omega ", "Δ": r"\Delta ", "Σ": r"\Sigma ", "Ω": r"\Omega ", "Φ": r"\Phi ", "\u2061": "", "\u00a0": " ",
       "%": r"\%", "#": r"\#", "&": r"\&", "{": r"\{", "}": r"\}", "_": r"\_", "$": r"\$"}
FUNCS = {"sin", "cos", "tan", "cot", "sec", "csc", "sinh", "cosh", "tanh", "ln", "log", "exp", "lim", "max", "min", "sup", "inf", "det", "gcd"}
NARY = {"∑": r"\sum", "∏": r"\prod", "∫": r"\int", "∬": r"\iint", "∭": r"\iiint", "∮": r"\oint", "⋃": r"\bigcup", "⋂": r"\bigcap"}
ACC = {"\u0302": r"\hat", "\u0303": r"\tilde", "\u0304": r"\bar", "\u0305": r"\bar", "\u0307": r"\dot", "\u0308": r"\ddot", "\u20d7": r"\vec"}


class Doc:
    def __init__(self, path, out):
        self.z = zipfile.ZipFile(path)
        self.out, self.unknown, self.pics = out, 0, 0
        self.rels = self._rels()
        self.styles = self._styles()
        self.nums = self._nums()
        self.count = {}

    def xml(self, name):
        try:
            data = self.z.read(name)
        except KeyError:
            return None
        if b"<!DOCTYPE" in data[:2000]:          # a real Word file never has one
            raise SystemExit("refused: unexpected DOCTYPE in " + name)
        return ET.fromstring(data)

    def _rels(self):
        x = self.xml("word/_rels/document.xml.rels")
        return {} if x is None else {r.get("Id"): r.get("Target") for r in x}

    def _styles(self):
        x, d = self.xml("word/styles.xml"), {}
        for s in ([] if x is None else x.iter(W + "style")):
            n = s.find(W + "name")
            d[s.get(W + "styleId")] = (n.get(W + "val") if n is not None else "").lower()
        return d

    def _nums(self):
        """(numId, level) -> 'bullet' | 'decimal' | ..."""
        x, d = self.xml("word/numbering.xml"), {}
        if x is None:
            return d
        abstract = {}
        for a in x.iter(W + "abstractNum"):
            abstract[a.get(W + "abstractNumId")] = {
                l.get(W + "ilvl"): (l.find(W + "numFmt").get(W + "val") if l.find(W + "numFmt") is not None else "decimal")
                for l in a.iter(W + "lvl")}
        for n in x.findall(W + "num"):
            for lvl, fmt in abstract.get(n.find(W + "abstractNumId").get(W + "val"), {}).items():
                d[(n.get(W + "numId"), int(lvl))] = fmt
        return d

    # ---- equations ----
    def m(self, el, tag=None):
        if tag is not None:
            el = el.find(M + tag)
        return "" if el is None else "".join(self.math(c) for c in el)

    def mval(self, el, pr, name, default):
        p = el.find(M + pr)
        c = None if p is None else p.find(M + name)
        return default if c is None else c.get(M + "val", default)

    def math(self, e):
        t = e.tag.replace(M, "")
        if t == "r":
            s = "".join(x.text or "" for x in e.iter(M + "t"))
            if s.strip() in FUNCS:
                return "\\" + s.strip() + " "
            if re.fullmatch(r"[A-Za-z]{2,}", s.strip()) and e.find(M + "rPr") is not None and e.find(M + "rPr").find(M + "nor") is not None:
                return r"\text{" + s + "}"
            return "".join(SYM.get(c, c) for c in s)
        if t == "f":
            if self.mval(e, "fPr", "type", "bar") == "noBar":
                return r"\binom{%s}{%s}" % (self.m(e, "num"), self.m(e, "den"))
            return r"\frac{%s}{%s}" % (self.m(e, "num"), self.m(e, "den"))
        if t == "sSup":
            return "{%s}^{%s}" % (self.m(e, "e"), self.m(e, "sup"))
        if t == "sSub":
            return "{%s}_{%s}" % (self.m(e, "e"), self.m(e, "sub"))
        if t == "sSubSup":
            return "{%s}_{%s}^{%s}" % (self.m(e, "e"), self.m(e, "sub"), self.m(e, "sup"))
        if t == "rad":
            deg = self.m(e, "deg")
            return (r"\sqrt[%s]{%s}" % (deg, self.m(e, "e"))) if deg.strip() else r"\sqrt{%s}" % self.m(e, "e")
        if t == "nary":
            op = NARY.get(self.mval(e, "naryPr", "chr", "∫"), r"\int")
            sub, sup = self.m(e, "sub"), self.m(e, "sup")
            return op + ("_{%s}" % sub if sub else "") + ("^{%s}" % sup if sup else "") + " " + self.m(e, "e")
        if t == "d":
            b, c = self.mval(e, "dPr", "begChr", "("), self.mval(e, "dPr", "endChr", ")")
            esc = {"{": r"\{", "}": r"\}", "": ".", "⌊": r"\lfloor", "⌋": r"\rfloor", "⌈": r"\lceil", "⌉": r"\rceil", "|": r"\vert", "‖": r"\Vert"}
            inner = ",".join(self.m(x) for x in e.findall(M + "e"))
            return r"\left%s %s\right%s " % (esc.get(b, b), inner, esc.get(c, c))
        if t == "func":
            return self.m(e, "fName") + " " + self.m(e, "e")
        if t == "limLow":
            return "%s_{%s}" % (self.m(e, "e").strip(), self.m(e, "lim"))
        if t == "limUpp":
            return "%s^{%s}" % (self.m(e, "e").strip(), self.m(e, "lim"))
        if t == "acc":
            return ACC.get(self.mval(e, "accPr", "chr", "\u0302"), r"\hat") + "{%s}" % self.m(e, "e")
        if t == "bar":
            return (r"\overline{%s}" if self.mval(e, "barPr", "pos", "bot") == "top" else r"\underline{%s}") % self.m(e, "e")
        if t == "m":
            return r"\begin{matrix}%s\end{matrix}" % r" \\ ".join(" & ".join(self.m(c) for c in r.findall(M + "e")) for r in e.findall(M + "mr"))
        if t == "eqArr":
            return r"\begin{aligned}%s\end{aligned}" % r" \\ ".join(self.m(x) for x in e.findall(M + "e"))
        if t in ("e", "num", "den", "sub", "sup", "lim", "fName", "deg", "oMath", "box", "borderBox", "phant", "groupChr"):
            return self.m(e)
        if t.endswith("Pr") or e.tag.startswith(W):
            return ""
        self.unknown += 1
        return "[?]"

    # ---- text ----
    def picture(self, rid):
        target = self.rels.get(rid, "")
        name = "word/" + target.lstrip("/").replace("word/", "", 1)
        if not target or name not in self.z.namelist():
            self.unknown += 1
            return "[?]"
        self.pics += 1
        stem = os.path.splitext(os.path.basename(self.out))[0]
        fn = "%s-%d%s" % (stem, self.pics, os.path.splitext(name)[1].lower())
        folder = os.path.join(os.path.dirname(os.path.abspath(self.out)), "img")
        os.makedirs(folder, exist_ok=True)
        with open(os.path.join(folder, fn), "xb") as f:      # never overwrites an earlier picture
            f.write(self.z.read(name))
        return "![picture %d](img/%s)" % (self.pics, fn)

    def run(self, r):
        s = ""
        for c in r:
            if c.tag == W + "t":
                s += re.sub(r"([*$`]|<(?=[A-Za-z/!]))", r"\\\1", c.text or "")     # keep a*b, $5 and <stdio.h> literal
            elif c.tag == W + "tab":
                s += "\t"
            elif c.tag in (W + "br", W + "cr"):
                s += "\n"
            elif c.tag == W + "noBreakHyphen":
                s += "-"
            elif c.tag in (W + "drawing", W + "pict", W + "object", MC + "AlternateContent"):
                if c.tag == MC + "AlternateContent":
                    c = c.find(MC + "Choice") if c.find(MC + "Choice") is not None else c
                ids = [b.get(R + "embed") for b in c.iter(A + "blip")] + [b.get(R + "id") for b in c.iter(V + "imagedata")]
                for i in ids:
                    s += self.picture(i)
                for box in c.iter(W + "txbxContent"):         # text typed in a text box
                    s += "\n" + "\n".join(self.para(p)[0] for p in box.iter(W + "p"))
        p = r.find(W + "rPr")

        def on(tag):
            x = None if p is None else p.find(W + tag)
            return x is not None and x.get(W + "val") not in ("0", "false")
        if s.strip() and not s.lstrip().startswith("!["):
            mark = ("**" if on("b") else "") + ("*" if on("i") else "")
            if mark:
                lead, core, tail = re.match(r"(\s*)(.*?)(\s*)$", s, re.S).groups()
                s = lead + mark + core + mark[::-1] + tail
            v = None if p is None else p.find(W + "vertAlign")
            if v is not None and v.get(W + "val") in ("superscript", "subscript"):
                tag = "sup" if v.get(W + "val") == "superscript" else "sub"
                s = "<%s>%s</%s>" % (tag, s, tag)
        return s

    def inline(self, el):
        s = ""
        for c in el:
            if c.tag == W + "r":
                s += self.run(c)
            elif c.tag == M + "oMathPara":
                s += "\n\n" + "\n\n".join("$$" + self.m(o).strip() + "$$" for o in c.findall(M + "oMath")) + "\n\n"
            elif c.tag == M + "oMath":
                s += "$" + self.m(c).strip() + "$"
            elif c.tag in (W + "hyperlink", W + "ins", W + "smartTag", W + "sdt", W + "sdtContent", W + "fldSimple"):
                s += self.inline(c)
        return re.sub(r"\*\*\*\*(?=\S)", "", s)               # join neighbouring bold runs

    def para(self, p):
        """-> (text, kind) with kind '' | 'list' | 'code'."""
        text, pr = self.inline(p).strip("\n"), p.find(W + "pPr")
        style, num = "", None
        if pr is not None:
            if pr.find(W + "pStyle") is not None:
                sid = pr.find(W + "pStyle").get(W + "val")
                style = self.styles.get(sid, sid.lower())
            num = pr.find(W + "numPr")
        h = re.match(r"heading (\d)", style)
        if style == "title" and text.strip():
            return "# " + text.strip(), ""
        if h and text.strip():
            return "#" * min(6, int(h.group(1)) + 1) + " " + text.strip(), ""
        if num is not None and num.find(W + "numId") is not None and num.find(W + "numId").get(W + "val") != "0":
            nid = num.find(W + "numId").get(W + "val")
            lvl = int(num.find(W + "ilvl").get(W + "val")) if num.find(W + "ilvl") is not None else 0
            fmt = self.nums.get((nid, lvl), "decimal")
            for k in [k for k in self.count if k[0] == nid and k[1] > lvl]:
                del self.count[k]
            self.count[(nid, lvl)] = n = self.count.get((nid, lvl), 0) + 1
            label = {"lowerLetter": "(%s)" % chr(96 + min(n, 26)), "upperLetter": "(%s)" % chr(64 + min(n, 26)),
                     "lowerRoman": "(%s)" % roman(n)}.get(fmt)
            head = "- " if fmt == "bullet" else "- %s " % label if label else "%d. " % n
            return "    " * lvl + head + text.strip().replace("\n", "\n" + "    " * (lvl + 1)), "list"
        fonts = {f.get(W + "ascii", "").lower() for f in p.iter(W + "rFonts")}
        if text.strip() and any(k in f for f in fonts for k in ("consol", "courier", "mono")):
            return "".join(t.text or "\t" * (t.tag == W + "tab") or "\n" * (t.tag == W + "br")
                           for t in p.iter() if t.tag in (W + "t", W + "tab", W + "br")), "code"
        return text.replace("\n", "  \n") if "$$" not in text else text, ""

    def table(self, t):
        rows = []
        for tr in t.findall(W + "tr"):
            cells = []
            for tc in tr.findall(W + "tc"):
                parts = [self.para(p)[0].strip() for p in tc.iter(W + "p")]
                cells.append(re.sub(r"\s*\n\s*", "<br>", "<br>".join(x for x in parts if x)).replace("|", r"\|"))
            rows.append(cells)
        n = max((len(r) for r in rows), default=0)
        if not n:
            return ""
        rows = [r + [""] * (n - len(r)) for r in rows]
        return "\n".join(["| " + " | ".join(rows[0]) + " |", "|" + "---|" * n] + ["| " + " | ".join(r) + " |" for r in rows[1:]])

    def body(self, el):
        out, prev = [], ""
        for c in el:
            if c.tag == W + "sdt" and c.find(W + "sdtContent") is not None:
                out.append(self.body(c.find(W + "sdtContent")))
                prev = ""
            elif c.tag == W + "tbl":
                out.append(self.table(c))
                prev = ""
            elif c.tag == W + "p":
                text, kind = self.para(c)
                if not text.strip():
                    prev = "" if prev != "code" else prev
                    continue
                if kind == "code":
                    if prev == "code":
                        out[-1] = out[-1][:-4] + "\n" + text + "\n```"
                    else:
                        out.append("```\n" + text + "\n```")
                elif kind == "list" and prev == "list":
                    out[-1] += "\n" + text
                else:
                    out.append(text)
                prev = kind
        return "\n\n".join(x for x in out if x.strip())


def roman(n):
    s = ""
    for v, r in ((10, "x"), (9, "ix"), (5, "v"), (4, "iv"), (1, "i")):
        while n >= v:
            s, n = s + r, n - v
    return s


def main():
    if len(sys.argv) != 3:
        raise SystemExit(__doc__)
    src, out = sys.argv[1:]
    if os.path.exists(out):
        raise SystemExit("refused: %s exists already (merge by hand)" % out)
    d = Doc(src, out)
    text = d.body(d.xml("word/document.xml").find(W + "body"))
    with open(out, "w", encoding="utf-8", newline="\n") as f:
        f.write(text.strip() + "\n")
    print("ok  %s  (%d words, %d pictures, %d parts not converted)" % (out, len(text.split()), d.pics, d.unknown))


main()
