"""List/extract embedded page images from a PDF (stdlib only).
Usage: python -I pdf_images.py <pdf> <out_prefix> [indices comma-separated|all|count]"""
import re, sys, zlib, struct
def png(w,h,n,raw):
    ct={1:0,3:2}[n]; rows=b"".join(b"\x00"+raw[y*w*n:(y+1)*w*n] for y in range(h))
    ch=lambda t,d: struct.pack(">I",len(d))+t+d+struct.pack(">I",zlib.crc32(t+d)&0xffffffff)
    return b"\x89PNG\r\n\x1a\n"+ch(b"IHDR",struct.pack(">IIBBBBB",w,h,8,ct,0,0,0))+ch(b"IDAT",zlib.compress(rows,6))+ch(b"IEND",b"")
path,out=sys.argv[1],sys.argv[2]; sel=sys.argv[3] if len(sys.argv)>3 else "0"
data=open(path,"rb").read()
pages=len(re.findall(rb"/Type\s*/Page(?!s)",data))
imgs=[]
for m in re.finditer(rb"<<(.{0,800}?)>>\s*stream\r?\n",data,re.S):
    d=m.group(1)
    if b"/Image" not in d: continue
    s=m.end(); n=None
    ref=re.search(rb"/Length\s+(\d+)\s+(\d+)\s+R",d)
    if ref:  # indirect length: resolve "N G obj <int>"
        lo=re.search(rb"(?<!\d)"+ref.group(1)+rb"\s+"+ref.group(2)+rb"\s+obj\s*(\d+)",data)
        n=int(lo.group(1)) if lo else None
    else:
        lm=re.search(rb"/Length\s+(\d+)(?!\d)",d); n=int(lm.group(1)) if lm else None
    e=s+n if n else data.index(b"endstream",s)
    if e-s<20000: continue
    imgs.append((d,s,e))
print(f"pages={pages} images={len(imgs)}")
if sel=="count": sys.exit()
idx=range(len(imgs)) if sel=="all" else [int(x) for x in sel.split(",")]
for i in idx:
    d,s,e=imgs[i]; body=data[s:e]
    if b"/FlateDecode" in d and b"/DCTDecode" in d: body=zlib.decompress(body)
    if b"/DCTDecode" in d:
        open(f"{out}_{i}.jpg","wb").write(body); print(f"{out}_{i}.jpg"); continue
    w=int(re.search(rb"/Width (\d+)",d).group(1)); h=int(re.search(rb"/Height (\d+)",d).group(1))
    n=3 if b"/DeviceRGB" in d else 1
    try: open(f"{out}_{i}.png","wb").write(png(w,h,n,zlib.decompress(body))); print(f"{out}_{i}.png")
    except Exception as ex: print("skip",i,ex)
