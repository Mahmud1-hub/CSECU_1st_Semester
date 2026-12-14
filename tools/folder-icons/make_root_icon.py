"""Icon for the programme's root folder: the words "CSE 1st SEMESTER" on a transparent background
(no folder shape). Gradient lettering with a dark outline, so it reads on light and dark Explorer themes.
Writes a hidden `.folder-icon.ico` + `desktop.ini` into the repo root (both local only, like the course icons).
Usage (from the repo root):  python -I tools/folder-icons/make_root_icon.py [--style N] (default 5) [--dry] [--preview out.png]"""
import os, subprocess, sys
from PIL import Image, ImageDraw, ImageFont, ImageFilter

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
F = "C:/Windows/Fonts/"
SIZES = [16, 24, 32, 48, 64, 96, 128, 256]

# style: (font for CSE, font for SEMESTER, variation name for variable fonts, gradient stops, accent for "1st")
STYLES = {
    1: (F + "bahnschrift.ttf", F + "bahnschrift.ttf", ("Bold", "Bold Condensed"),
        ["#00E5FF", "#2979FF", "#AA00FF"], "#FFB300"),
    2: (F + "AGENCYB.TTF", F + "AGENCYB.TTF", None, ["#00E5FF", "#2979FF", "#AA00FF"], "#FFB300"),
    3: (F + "impact.ttf", F + "bahnschrift.ttf", (None, "Bold Condensed"),
        ["#FF6D00", "#FF1744", "#D500F9"], "#00E5FF"),
    4: (F + "CascadiaCode.ttf", F + "CascadiaCode.ttf", ("Bold", "Bold"),
        ["#00E676", "#00B0FF", "#2962FF"], "#FFEA00"),
    5: (F + "bahnschrift.ttf", F + "bahnschrift.ttf", ("Bold", "Bold Condensed"),   # student's pick, 2026-12-14
        ["#FFFFFF", "#FFFFFF"], "#DC143C"),
}
OUTLINE = (18, 22, 38, 255)

def font(path, size, var):
    f = ImageFont.truetype(path, size)
    if var:
        try: f.set_variation_by_name(var)
        except Exception: pass
    return f

def rgb(h): return tuple(int(h[i:i + 2], 16) for i in (1, 3, 5))

def gradient(w, h, stops):
    """Diagonal gradient through the stops (top-left to bottom-right)."""
    cs = [rgb(s) for s in stops]; im = Image.new("RGBA", (w, h)); px = im.load()
    for y in range(h):
        for x in range(w):
            t = (x / w * 0.65 + y / h * 0.35) * (len(cs) - 1)
            i = min(int(t), len(cs) - 2); u = t - i
            px[x, y] = tuple(int(cs[i][c] + (cs[i + 1][c] - cs[i][c]) * u) for c in range(3)) + (255,)
    return im

def fit(text, path, var, box_w, box_h, spacing=0):
    size = int(box_h * 1.6)
    while size > 4:
        f = font(path, size, var)
        l, t, r, b = bbox(text, f, spacing)
        if r - l <= box_w and b - t <= box_h: return f
        size -= 1
    return font(path, 4, var)

def bbox(text, f, spacing=0):
    if not spacing: return ImageDraw.Draw(Image.new("L", (1, 1))).textbbox((0, 0), text, font=f)
    l, t, r, b = bbox(text[0], f)
    x = 0
    for ch in text:
        cl, ct, cr, cb = bbox(ch, f); t, b = min(t, ct), max(b, cb); x += f.getlength(ch) + spacing
    return l, t, x - spacing, b

def draw_line(mask, text, f, cx, top, spacing=0):
    """Draw text centred at cx with its ink top at `top`; returns ink bottom."""
    d = ImageDraw.Draw(mask); l, t, r, b = bbox(text, f, spacing)
    x, y = cx - (r - l) / 2 - l, top - t
    for ch in (text if spacing else [text]):
        d.text((x, y), ch, font=f, fill=255); x += f.getlength(ch) + spacing
    return top + (b - t)

def render(px, style):
    big_f, small_f, var, stops, accent = STYLES[style]
    vb, vs = var if var else (None, None)
    S = px * 4; k = S / 256
    fill = Image.new("L", (S, S), 0)    # gradient lettering
    acc = Image.new("L", (S, S), 0)     # accent lettering ("1st")
    if px <= 32:                        # too small for three lines: just "CSE", as big as it goes
        f = fit("CSE", big_f, vb, 240 * k, 150 * k)
        l, t, r, b = bbox("CSE", f); draw_line(fill, "CSE", f, S / 2, (S - (b - t)) / 2)
    else:
        f1 = fit("CSE", big_f, vb, 236 * k, 108 * k)
        y = draw_line(fill, "CSE", f1, S / 2, 14 * k)
        f2 = fit("1st", big_f, vb, 200 * k, 62 * k)
        y = draw_line(acc, "1st", f2, S / 2, y + 12 * k)
        f3 = fit("SEMESTER", small_f, vs, 240 * k, 40 * k, spacing=int(5 * k))
        draw_line(fill, "SEMESTER", f3, S / 2, y + 14 * k, spacing=int(5 * k))
    ink = Image.composite(gradient(S, S, stops), Image.new("RGBA", (S, S), (0, 0, 0, 0)), fill)
    ink.alpha_composite(Image.composite(Image.new("RGBA", (S, S), rgb(accent) + (255,)),
                                        Image.new("RGBA", (S, S), (0, 0, 0, 0)), acc))
    both = Image.composite(Image.new("L", (S, S), 255), fill, acc)
    sw = max(2, int((7 if px > 32 else 10) * k))
    edge = both.filter(ImageFilter.MaxFilter(2 * (sw // 2) + 1))          # outline = dilated letters
    out = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    shadow = edge.filter(ImageFilter.GaussianBlur(5 * k)).point(lambda v: v * 0.45)
    out.paste(Image.new("RGBA", (S, S), (0, 0, 0, 255)), (int(3 * k), int(4 * k)), shadow)   # soft drop shadow
    out.alpha_composite(Image.composite(Image.new("RGBA", (S, S), OUTLINE), Image.new("RGBA", (S, S), (0, 0, 0, 0)), edge))
    out.alpha_composite(ink)
    return out.resize((px, px), Image.LANCZOS)

def make_ico(path, style):
    imgs = [render(s, style) for s in SIZES]
    imgs[-1].save(path, format="ICO", sizes=[(s, s) for s in SIZES], append_images=imgs[:-1])

def attrib(*a): subprocess.run(["attrib", *a], check=False, capture_output=True)

def set_folder_icon(folder, icon):
    """SHGetSetFolderCustomSettings (what the Properties > Customize tab uses): rewrites the icon line of
    desktop.ini and tells Explorer, which otherwise keeps showing a cached (or missing) old icon."""
    import ctypes
    from ctypes import wintypes as w
    class FCS(ctypes.Structure):
        _fields_ = [("dwSize", w.DWORD), ("dwMask", w.DWORD), ("pvid", ctypes.c_void_p),
                    ("pszWebViewTemplate", w.LPWSTR), ("cchWebViewTemplate", w.DWORD),
                    ("pszWebViewTemplateVersion", w.LPWSTR), ("pszInfoTip", w.LPWSTR), ("cchInfoTip", w.DWORD),
                    ("pclsid", ctypes.c_void_p), ("dwFlags", w.DWORD), ("pszIconFile", w.LPWSTR),
                    ("cchIconFile", w.DWORD), ("iIconIndex", ctypes.c_int), ("pszLogo", w.LPWSTR), ("cchLogo", w.DWORD)]
    s = FCS(dwSize=ctypes.sizeof(FCS), dwMask=0x10, pszIconFile=icon)        # FCSM_ICONFILE
    return ctypes.windll.shell32.SHGetSetFolderCustomSettings(ctypes.byref(s), folder, 0x2)  # FCS_FORCEWRITE

def apply(style):
    """Explorer caches folder icons by file name, so each new look gets a new name (.folder-icon-<hash>.ico)."""
    import glob, hashlib, re
    ini = os.path.join(ROOT, "desktop.ini")
    tmp = os.path.join(ROOT, ".folder-icon-new.tmp")
    make_ico(tmp, style)
    name = ".folder-icon-%s.ico" % hashlib.sha1(open(tmp, "rb").read()).hexdigest()[:8]
    ico = os.path.join(ROOT, name)
    for f in glob.glob(os.path.join(ROOT, ".folder-icon*.ico")) + [ini]:
        if os.path.exists(f): attrib("-h", "-s", "-r", f)
    for f in glob.glob(os.path.join(ROOT, ".folder-icon*.ico")):
        os.remove(f)                                    # old root icons only (course folders keep theirs)
    os.replace(tmp, ico)
    keep = ""
    if os.path.exists(ini):  # keep [ViewState] etc., replace only the [.ShellClassInfo] section
        old = open(ini, encoding="utf-8-sig", errors="replace").read()
        keep = re.sub(r"(?ms)^\[\.ShellClassInfo\].*?(?=^\[|\Z)", "", old).strip()
    with open(ini, "w", encoding="utf-8", newline="\r\n") as f:
        f.write("[.ShellClassInfo]\nIconResource=%s,0\nInfoTip=CSE 1st Semester rebuild\n" % name)
        if keep: f.write("\n" + keep + "\n")
    attrib("+h", "+s", ico); attrib("+h", "+s", ini); attrib("+r", ROOT)
    set_folder_icon(ROOT, ico)                          # official API: Explorer drops its cached icon
    subprocess.run(["ie4uinit.exe", "-show"], check=False, capture_output=True)
    return name

def preview(out, styles):
    W = 150 * 2 + 20
    sheet = Image.new("RGB", (W * len(styles), 360), "white")
    d = ImageDraw.Draw(sheet); lab = ImageFont.truetype(F + "segoeuib.ttf", 14)
    for i, st in enumerate(styles):
        x = i * W
        d.rectangle([x + W // 2, 0, x + W, 360], fill=(32, 32, 32))
        for bx in (x + 10, x + W // 2 + 10):
            for im, pos in ((render(128, st), (bx, 30)), (render(48, st), (bx, 180)),
                            (render(32, st), (bx + 60, 188)), (render(16, st), (bx + 105, 196))):
                sheet.paste(im, pos, im)
            sheet.paste(render(96, st), (bx + 20, 245), render(96, st))
        d.text((x + 10, 6), f"style {st}", font=lab, fill="black")
    sheet.save(out); print("preview:", out)

if __name__ == "__main__":
    a = sys.argv
    style = int(a[a.index("--style") + 1]) if "--style" in a else 5
    if "--preview" in a: preview(a[a.index("--preview") + 1], sorted(STYLES) if "--all" in a else [style])
    if "--dry" not in a and "--preview" not in a:
        print("icon: repo root, style", style, "->", apply(style))
