"""List/extract embedded page images from a PDF (stdlib only).
Usage: python -I pdf_images.py <pdf> <out_prefix> [indices comma-separated|all|count]"""
import re, sys, zlib, struct
def png(w,h,n,raw):
    ct={1:0,3:2}[n]; rows=b"".join(b"\x00"+raw[y*w*n:(y+1)*w*n] for y in range(h))
    ch=lambda t,d: struct.pack(">I",len(d))+t+d+struct.pack(">I",zlib.crc32(t+d)&0xffffffff)
    return b"\x89PNG\r\n\x1a\n"+ch(b"IHDR",struct.pack(">IIBBBBB",w,h,8,ct,0,0,0))+ch(b"IDAT",zlib.compress(rows,6))+ch(b"IEND",b"")
path,out=sys.argv[1],sys.argv[2]; sel=sys.argv[3] if len(sys.argv)>3 else "0"
data=open(path,"rb").read()
if re.search(rb"/Encrypt\s+\d+\s+\d+\s+R",data):
    print("encrypted PDF: its embedded images come out scrambled with this tool. "
          "Use pdftotext for text, or read the pages in a PDF viewer."); sys.exit(2)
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
    if b"/CCITTFaxDecode" in d:  # fax-compressed scan: wrap in a TIFF, convert with Pillow if present
        w=int(re.search(rb"/Width (\d+)",d).group(1)); h=int(re.search(rb"/Height (\d+)",d).group(1))
        km=re.search(rb"/K\s+(-?\d+)",d); k=int(km.group(1)) if km else 0
        black1=re.search(rb"/BlackIs1\s+true",d) is not None
        tags=[(256,4,w),(257,4,h),(258,3,1),(259,3,4 if k<0 else 3),(262,3,1 if black1 else 0),
              (273,4,0),(277,3,1),(278,4,h),(279,4,len(body))]
        if k>0: tags.append((292,4,1))
        hdr=8+2+12*len(tags)+4
        ifd=struct.pack("<H",len(tags))+b"".join(struct.pack("<HHII",t,ty,1,hdr if t==273 else v) for t,ty,v in tags)+b"\0\0\0\0"
        tif=b"II*\0"+struct.pack("<I",8)+ifd+body
        try:
            from PIL import Image; import io
            Image.open(io.BytesIO(tif)).save(f"{out}_{i}.png"); print(f"{out}_{i}.png")
        except Exception as ex:
            open(f"{out}_{i}.tif","wb").write(tif); print(f"{out}_{i}.tif (Pillow could not convert: {ex})")
        continue
    w=int(re.search(rb"/Width (\d+)",d).group(1)); h=int(re.search(rb"/Height (\d+)",d).group(1))
    n=3 if b"/DeviceRGB" in d else 1
    if b"/FlateDecode" not in d: print("skip",i,"unsupported filter"); continue
    try: open(f"{out}_{i}.png","wb").write(png(w,h,n,zlib.decompress(body))); print(f"{out}_{i}.png")
    except Exception as ex: print("skip",i,ex)
