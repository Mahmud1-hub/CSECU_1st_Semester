"""Give every programme folder its own Explorer icon (colour = course, label = what it is).
Writes a hidden `.folder-icon.ico` + `desktop.ini` into each folder and marks the folder
read-only (Explorer only reads desktop.ini on read-only/system folders). Safe to re-run:
new folders (notes/, practice/, W02/ ...) get icons too. Icons are git-ignored.
Usage (from the repo root):  python -I tools/folder-icons/make_icons.py [--dry] [--preview out.png]"""
import os, re, subprocess, sys
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
FONTS = "C:/Windows/Fonts/"
BOLD, SYM = FONTS + "seguibl.ttf", FONTS + "seguisym.ttf"
SMALL = FONTS + "segoeuib.ttf"

# course colours: theory = strong shade, its lab = lighter shade of the same hue.
# Hues match the dashboard's validated subject palette (tools/dashboard): CSE 111 blue, EEE orange, CSE 116 aqua,
# MAT 133 amber, C magenta, MAT 135 green.
COURSE = {
    "CSE_111": ("#1E6FD9", "111", "Intro CS"),
    "CSE_113": ("#D6336C", "113", "C theory"),
    "CSE_114": ("#F08CB3", "114", "C Lab"),
    "CSE_116": ("#00897B", "116", "Unix Lab"),
    "EEE_121": ("#E65100", "121", "Circuits"),
    "EEE_122": ("#FFA040", "122", "EEE Lab"),
    "MAT_133": ("#D28E05", "133", "Discrete"),
    "MAT_135": ("#2E7D32", "135", "Calculus"),
}
ROLE = {  # course sub-folders: same colour as the course, glyph says the role
    "code": ("</>", "Code"), "notes": ("\U0001F4DD", "Notes"), "practice": ("\u270D", "Practice"),
    "research": ("\U0001F50D", "Sources"), "sessions": ("\U0001F4AC", "Feedback"),
}
TOP = {
    "inbox": ("#DDE3EC", "\U0001F4E5", "Drop here"),
    "assessments": ("#AD1457", "\u2714", "Tests"),
    "schedule": ("#455A64", "\U0001F4C5", "Plan"),
    "library": ("#6D4C41", "\U0001F4DA", "Books"),
    "projects": ("#0097A7", "\U0001F680", "Projects"),
    "tools": ("#757575", "\U0001F527", "Tools"),
}
LIB = {
    "00_Official": ("#37474F", "\U0001F3DB", "Official"),
    "01_Past_Papers": ("#8D6E63", "\U0001F4C4", "Past papers"),
    "CSE_111_Intro_CS": ("#1E6FD9", "111", "Books"),
    "CSE_113_114_C_Programming": ("#D6336C", "113\u00B7114", "Books"),
    "CSE_116_Unix_Tools": ("#00897B", "116", "Books"),
    "EEE_121_122_Circuits": ("#E65100", "121\u00B7122", "Books"),
    "MAT_133_Discrete_Math": ("#D28E05", "133", "Books"),
    "MAT_135_Calculus": ("#2E7D32", "135", "Books"),
}

def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5))
def shade(c, f): return tuple(max(0, min(255, int(v * f))) for v in c)
def light(c): return 0.299 * c[0] + 0.587 * c[1] + 0.114 * c[2] > 165

def fit(draw, text, path, box_w, box_h):
    size = box_h
    while size > 6:
        f = ImageFont.truetype(path, size)
        l, t, r, b = draw.textbbox((0, 0), text, font=f)
        if r - l <= box_w and b - t <= box_h: return f
        size -= 2
    return ImageFont.truetype(path, 6)

def is_glyph(s): return len(s) <= 2 and ord(s[0]) > 0x2000

def render(px, colour, big, small):
    """Draw at 4x then shrink, for smooth edges. Text only where it can be read."""
    S = px * 4; k = S / 256
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    c = rgb(colour); back = shade(c, 0.72)
    d.rounded_rectangle([12 * k, 30 * k, 120 * k, 80 * k], 14 * k, fill=back)       # tab
    d.rounded_rectangle([12 * k, 52 * k, 244 * k, 230 * k], 20 * k, fill=back)      # back sheet
    d.rounded_rectangle([12 * k, 70 * k, 244 * k, 230 * k], 20 * k, fill=c)         # front
    ink = (33, 33, 33) if light(c) else (255, 255, 255)
    if px >= 32:
        show_small = px >= 64
        top, bottom = 78 * k, (182 if show_small else 222) * k
        font = fit(d, big, SYM if is_glyph(big) else BOLD, 200 * k, bottom - top)
        l, t, r, b = d.textbbox((0, 0), big, font=font)
        d.text(((S - (r - l)) / 2 - l, top + (bottom - top - (b - t)) / 2 - t), big, font=font, fill=ink)
        if show_small:
            f2 = fit(d, small, SMALL, 200 * k, 36 * k)
            l, t, r, b = d.textbbox((0, 0), small, font=f2)
            d.text(((S - (r - l)) / 2 - l, 186 * k + (36 * k - (b - t)) / 2 - t), small, font=f2, fill=ink)
    return im.resize((px, px), Image.LANCZOS)

SIZES = [16, 24, 32, 48, 64, 96, 128, 256]

def make_ico(path, colour, big, small):
    imgs = [render(s, colour, big, small) for s in SIZES]
    imgs[-1].save(path, format="ICO", sizes=[(s, s) for s in SIZES], append_images=imgs[:-1])
    return imgs[-1]

def attrib(*args): subprocess.run(["attrib", *args], check=False, capture_output=True)

def apply(folder, colour, big, small):
    ico, ini = os.path.join(folder, ".folder-icon.ico"), os.path.join(folder, "desktop.ini")
    for f in (ico, ini):
        if os.path.exists(f): attrib("-h", "-s", "-r", f)
    preview = make_ico(ico, colour, big, small)
    keep = ""
    if os.path.exists(ini):  # keep any [ViewState] etc. already there, replace only the icon line
        old = open(ini, encoding="utf-8-sig", errors="replace").read()
        keep = re.sub(r"(?ms)^\[\.ShellClassInfo\].*?(?=^\[|\Z)", "", old).strip()
    with open(ini, "w", encoding="utf-8", newline="\r\n") as f:
        f.write("[.ShellClassInfo]\nIconResource=.folder-icon.ico,0\nInfoTip=%s\n" % small)
        if keep: f.write("\n" + keep + "\n")
    attrib("+h", "+s", ico); attrib("+h", "+s", ini); attrib("+r", folder)
    return preview

def targets():
    j = lambda *p: os.path.join(ROOT, *p)
    for name, (c, num, word) in COURSE.items():
        if not os.path.isdir(j(name)): continue
        yield j(name), c, num, word
        for sub in sorted(os.listdir(j(name))):
            if sub in ROLE and os.path.isdir(j(name, sub)):
                g, w = ROLE[sub]; yield j(name, sub), c, g, f"{w} {num}"
                for wk in sorted(os.listdir(j(name, sub))):
                    if re.fullmatch(r"W\d\d", wk) and os.path.isdir(j(name, sub, wk)):
                        yield j(name, sub, wk), c, wk, f"{w} {num}"
    for name, (c, g, w) in TOP.items():
        if os.path.isdir(j(name)): yield j(name), c, g, w
    for wk in sorted(os.listdir(j("assessments"))) if os.path.isdir(j("assessments")) else []:
        if re.fullmatch(r"W\d\d|CT\d|LT\d|midterm|finals|diagnostic", wk) and os.path.isdir(j("assessments", wk)):
            yield j("assessments", wk), TOP["assessments"][0], wk if wk[0] == "W" else wk.upper()[:4], "Tests"
    for name, (c, g, w) in LIB.items():
        if os.path.isdir(j("library", name)): yield j("library", name), c, g, w

if __name__ == "__main__":
    dry = "--dry" in sys.argv
    todo = list(targets())
    for p, c, b, s in todo:
        if not dry: apply(p, c, b, s)
        print("icon:" if not dry else "would set:", os.path.relpath(p, ROOT))
    if not dry: subprocess.run(["ie4uinit.exe", "-show"], check=False, capture_output=True)  # refresh icon cache
    if "--preview" in sys.argv:
        out = sys.argv[sys.argv.index("--preview") + 1]; cols = 8
        sheet = Image.new("RGB", (cols * 150, ((len(todo) + cols - 1) // cols) * 190), "white")
        d = ImageDraw.Draw(sheet); lab = ImageFont.truetype(SMALL, 11)
        for i, (p, c, b, s) in enumerate(todo):
            x, y = (i % cols) * 150, (i // cols) * 190
            for im, pos in ((render(128, c, b, s), (x + 10, y + 4)), (render(48, c, b, s), (x + 10, y + 134)),
                            (render(16, c, b, s), (x + 62, y + 150))):
                sheet.paste(im, pos, im)
            d.text((x + 82, y + 148), os.path.relpath(p, ROOT).replace(os.sep, "/")[-12:], font=lab, fill="black")
        sheet.save(out); print("preview:", out)
    print(len(todo), "folders", "(dry run)" if dry else "done")
