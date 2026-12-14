"""Make a phone photo safe and small for the public repo.
Strips all metadata (EXIF, GPS location, camera serial), applies the EXIF rotation,
shrinks the long side to at most 2000 px and saves as JPEG (quality 85).
Usage: python -I tools/clean_photo.py <in.jpg|png|webp> <out.jpg>"""
import sys
from PIL import Image, ImageOps

src, dst = sys.argv[1], sys.argv[2]
with Image.open(src) as im:
    im = ImageOps.exif_transpose(im)          # turn it the right way up first
    im = im.convert("RGB")
    im.thumbnail((2000, 2000))                # keeps aspect ratio, never enlarges
    clean = Image.new("RGB", im.size)
    clean.paste(im)                           # fresh image: no info/exif carried over
    clean.save(dst, "JPEG", quality=85, optimize=True)
with Image.open(dst) as chk:
    left = dict(chk.getexif())
print(f"{dst}: {chk.size[0]}x{chk.size[1]}, metadata tags left: {len(left)}")
