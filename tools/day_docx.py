"""Make the day's ready-to-write Word file from the day sheet.

    python -I tools/day_docx.py schedule/src/day-01.md [out.docx]

Writes inbox/day-NN.docx: a title, one heading for every step that asks for writing (not Read or Watch), and the "Tonight" headings,
each with an empty line under it. Never overwrites a file. Standard library only.
`--check file.docx day.md` prints "untouched" if nothing has been written in it yet, otherwise "written".
"""
import os, re, sys, zipfile
from xml.etree import ElementTree as ET
from xml.sax.saxutils import escape

W = "http://schemas.openxmlformats.org/wordprocessingml/2006/main"


def plain(s):
    s = re.sub(r"\s*\((?=[^)]*(?:`|\d))[^)]*\)", "", s)      # page numbers and file paths in brackets
    s = re.sub(r"[`*]", "", s)
    return re.sub(r"\s+", " ", s).strip()


def outline(md):
    """[(level, text)] where level 0 = title, 1/2 = headings, None = plain line."""
    text = open(md, encoding="utf8").read().replace("\r", "")
    fm = dict(re.findall(r"^(\w+): *(.*)$", text.split("\n---\n", 1)[0], re.M))
    out = [(0, f"{fm['title']}, {fm['left']}")]
    if re.search(r"^- \[ \] From memory", text, re.M):
        out.append((1, "From memory, before starting"))
    for part, body in re.findall(r"^## \d+\. (Part [A-C]\. .+)\n([\s\S]*?)(?=^## )", text, re.M):
        out.append((1, plain(part)))
        for tag, step in re.findall(r"^([A-C]\d+)\. (.+)$", body, re.M):
            if not step.startswith(("**Read", "**Watch")):
                out.append((2, f"{tag}. " + plain(re.split(r"(?<=[a-z0-9)*`])[.:](?= |$)", step)[0]).rstrip(".,")))
    out += [(1, "Tonight"), (2, "What I learned today, from memory")]
    tonight = re.search(r"^## \d+\. Tonight\n([\s\S]*?)(?=^## |\Z)", text, re.M)
    for subject, qs in re.findall(r"^\*\*(.+?)\.\*\* (\(i\).+)$", tonight[1] if tonight else "", re.M):
        out.append((2, f"Check questions, {subject}"))
        out += [(None, f"{n} ") for n in re.findall(r"(?:^|(?<=\s))\([ivx]+\)(?=\s)", qs)]
    out.append((2, "Anything that slipped, and any question for Claude"))
    return out


def style(sid, name, size, extra="", before=0, after=120):
    return (f'<w:style w:type="paragraph" {"w:default=\"1\" " if sid == "Normal" else ""}w:styleId="{sid}"><w:name w:val="{name}"/>'
            + ("" if sid == "Normal" else '<w:basedOn w:val="Normal"/><w:next w:val="Normal"/><w:qFormat/>')
            + f'<w:pPr>{"" if sid == "Normal" else "<w:keepNext/>"}<w:spacing w:before="{before}" w:after="{after}" w:line="300" w:lineRule="auto"/></w:pPr>'
            f'<w:rPr><w:rFonts w:ascii="Cambria" w:hAnsi="Cambria" w:cs="Times New Roman"/>{extra}<w:sz w:val="{size}"/></w:rPr></w:style>')


def write(items, path):
    p = []
    for lvl, t in items:
        sid = {0: "Title", 1: "Heading1", 2: "Heading2"}.get(lvl)
        pr = f'<w:pPr><w:pStyle w:val="{sid}"/></w:pPr>' if sid else ""
        p.append(f'<w:p>{pr}<w:r><w:t xml:space="preserve">{escape(t)}</w:t></w:r></w:p>')
        if lvl == 2 and not t.startswith("Check questions") or t.startswith("From memory"):
            p.append("<w:p/>")
    head = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?>\n'
    ct = "application/vnd.openxmlformats-officedocument.wordprocessingml."
    rel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/"
    pk = "http://schemas.openxmlformats.org/package/2006/"
    files = {
        "[Content_Types].xml": f'<Types xmlns="{pk}content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>'
            f'<Default Extension="xml" ContentType="application/xml"/><Override PartName="/word/document.xml" ContentType="{ct}document.main+xml"/>'
            f'<Override PartName="/word/styles.xml" ContentType="{ct}styles+xml"/></Types>',
        "_rels/.rels": f'<Relationships xmlns="{pk}relationships"><Relationship Id="rId1" Type="{rel}officeDocument" Target="word/document.xml"/></Relationships>',
        "word/_rels/document.xml.rels": f'<Relationships xmlns="{pk}relationships"><Relationship Id="rId1" Type="{rel}styles" Target="styles.xml"/></Relationships>',
        "word/styles.xml": f'<w:styles xmlns:w="{W}">' + style("Normal", "Normal", 24) + style("Title", "Title", 32, "<w:b/>", 0, 240)
            + style("Heading1", "heading 1", 28, "<w:b/>", 360) + style("Heading2", "heading 2", 24, "<w:b/>", 240, 80) + "</w:styles>",
        "word/document.xml": f'<w:document xmlns:w="{W}"><w:body>{"".join(p)}<w:sectPr><w:pgSz w:w="11906" w:h="16838"/>'
            '<w:pgMar w:top="1440" w:right="1440" w:bottom="1440" w:left="1440" w:header="708" w:footer="708" w:gutter="0"/></w:sectPr></w:body></w:document>',
    }
    with zipfile.ZipFile(path, "x", zipfile.ZIP_DEFLATED) as z:
        for n, s in files.items():
            z.writestr(n, head + s)


def untouched(docx, md):
    with zipfile.ZipFile(docx) as z:
        x = ET.fromstring(z.read("word/document.xml"))
        if any(n.startswith("word/media/") for n in z.namelist()):
            return False
    got = "".join(t.text or "" for t in x.iter() if t.tag.endswith("}t"))
    return re.sub(r"\s", "", got) == re.sub(r"\s", "", "".join(t for _, t in outline(md)))


if __name__ == "__main__":
    a = sys.argv[1:]
    if a and a[0] == "--check":
        print("untouched" if untouched(a[1], a[2]) else "written")
    elif a:
        out = a[1] if len(a) > 1 else os.path.join("inbox", os.path.basename(a[0])[:-3] + ".docx")
        if os.path.exists(out):
            sys.exit(f"exists, left alone: {out}")
        write(outline(a[0]), out)
        print("ok  ", out)
    else:
        sys.exit(__doc__)
