"""Generate the three repeatable 0.16 surface sets. Run from the project root.

Uses NumPy only. Matches the packed channel convention of surfaces.py without
running its legacy asset generation loop. Distances in height maps are mm.
"""
import re
import struct
import uuid
import zlib
from pathlib import Path
import numpy as np


ROOT = Path(__file__).resolve().parents[1] / "Assets/Resources/Surfaces"
N = 1024
X = (np.arange(N, dtype=np.float32)[None, :] + .5) / N
Y = X.T
RNG = np.random.default_rng(160327)


def sat(a):
    return np.clip(a, 0, 1)


def noise(w, h=None):
    """Periodic value noise with smoothstep interpolation."""
    h = h or w
    grid = RNG.standard_normal((h, w), dtype=np.float32)
    i = (X * w).astype(np.int32)
    j = (Y * h).astype(np.int32)
    u = X * w - i.astype(np.float32)
    v = Y * h - j.astype(np.float32)
    u, v = u*u*(3-2*u), v*v*(3-2*v)
    ii, jj = (i+1) % w, (j+1) % h
    return ((1-v)*((1-u)*grid[j,i]+u*grid[j,ii])
            + v*((1-u)*grid[jj,i]+u*grid[jj,ii]))


def save(name, suffix, channels):
    def chunk(tag, payload):
        return (struct.pack(">I", len(payload)) + tag + payload
                + struct.pack(">I", zlib.crc32(tag + payload)))

    a = np.stack(np.broadcast_arrays(*channels), axis=-1)
    assert a.shape[:2] == (N, N) and np.isfinite(a).all()
    a = np.rint(a).clip(0,255).astype(np.uint8)
    header = struct.pack(">2I5B", N, N, 8, 2 if len(channels)==3 else 6, 0, 0, 0)
    rows = np.pad(a.reshape(N,-1), ((0,0),(1,0))).tobytes()
    path = ROOT / (name + suffix + ".png")
    path.write_bytes(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", header)
                     + chunk(b"IDAT", zlib.compress(rows, 5)) + chunk(b"IEND", b""))
    meta = path.with_suffix(".png.meta")
    if not meta.exists():
        template = (ROOT / ("Tile" + suffix + ".png.meta")).read_text(encoding="utf-8")
        guid = uuid.uuid5(uuid.NAMESPACE_URL, "night-shift/surfaces/" + path.name).hex
        meta.write_text(re.sub(r"(?m)^guid: [0-9a-f]+", "guid: " + guid, template),
                        encoding="utf-8", newline="\n")


def material(name, span_mm, rgb, height, smoothness, occlusion, metal=0):
    dx = (np.roll(height,1,1)-np.roll(height,-1,1)) * (.5*N/span_mm)
    dy = (np.roll(height,-1,0)-np.roll(height,1,0)) * (.5*N/span_mm)
    d = 127/np.sqrt(1+dx*dx+dy*dy)
    save(name, "", rgb)
    save(name, "_Mask", [metal, occlusion, 0, smoothness])
    save(name, "_N", [128+d*dx,128+d*dy,128+d])
    print(name, "mean RGB", [round(float(c.mean())) for c in rgb],
          "mean smoothness", round(float(smoothness.mean())))


def aggregate():
    """Rasterise broken quartz and stone flakes across both wrap boundaries."""
    shade = np.zeros((N, N), dtype=np.float32)
    hue = np.zeros_like(shade)
    coverage = np.zeros_like(shade)
    # Batch small rotated fragments to avoid one Python loop per grain.
    for radius, count in [(2.25, 16700), (4.8, 2080), (7.2, 245)]:
        j,i = np.mgrid[-int(radius)-1:int(radius)+2, -int(radius)-1:int(radius)+2]
        for start in range(0,count,512):
            size = (min(512, count-start),1,1)
            cx,cy = RNG.integers(0,N,(2,*size))
            angle = RNG.random(size)*np.pi
            c,s = np.cos(angle),np.sin(angle)
            r = RNG.uniform(.52,1,size)*radius
            x = (c*i+s*j)/r
            y = (c*j-s*i)/(r*RNG.uniform(.4,.96,size))
            # Cut an oblique corner to break elliptical outlines.
            dist = np.maximum(np.sqrt(x*x+y*y), .8*x-.73*y+RNG.uniform(.01,.56,size))
            alpha = sat((1-dist)*r+.45)
            mask = alpha>.02
            at = ((cy+j)[mask]%N,(cx+i)[mask]%N)
            shade[at] = (alpha*RNG.choice([-83,-46,-26,24,52,68],size))[mask]
            hue[at] = (alpha*RNG.uniform(-11,14,size))[mask]
            coverage[at] = alpha[mask]
    return shade,hue,coverage


def terrazzo():
    shade,hue,grain = aggregate()
    fine = noise(410)
    cloud = noise(7)+.4*noise(31)+.17*noise(114)
    tile = RNG.uniform(-6,6,(4,4)).astype("f")[(4*Y).astype(int),(4*X).astype(int)]
    # Centre of nearest grout line, in texels.
    dist = np.minimum(abs((4*X+.5)%1-.5),abs((4*Y+.5)%1-.5))*N/4
    chips = sat((noise(151)+.55*fine-1.42)*1.5)
    edge = dist - .17*fine - chips*2.7
    groove = sat(1.46-edge)
    bevel = sat((3.1-edge)/2.3)
    grime = np.exp(-dist*.25)*sat(.55+noise(39)*.3)
    polish = sat(.55+noise(6,19)*.29+.12*cloud)
    fleck = sat((fine-1.25)*2)*17-sat((-fine-1.15)*2)*18
    a = (tile+cloud*4+shade+fleck)*(1-groove)+2.4*fine-grime*32-groove*53
    rgb = [176+a+hue, 173+a, 163+a-hue]
    h = .074*fine+.10*cloud-.053*grain-1.41*bevel-.58*groove-.35*grime
    gloss = 145+56*polish+10*grain-86*bevel-34*grime+4*fine
    material("Terrazzo",2500,rgb,h,gloss,252-44*groove-32*grime)


def painted_steel():
    fine = noise(483)
    brush = noise(4,415)
    stain = noise(8)*.68+noise(24)*.27+noise(95)*.14
    # Narrow scuffs and isolated paint losses exposing steel underneath.
    scar = sat((noise(16,475)+.28*fine-1.84)*2)
    chip = sat((noise(146)+noise(366)*.6+.24*stain-2.27)*3)
    loss = np.maximum(scar,chip)
    smudges = sat(noise(74,5)*.24+stain*.37-.02)
    a = 230+1.9*brush+fine*3.1+stain*5-smudges*15-loss*58
    h = .066*fine+.028*brush-.44*loss+.07*stain
    gloss = 143+stain*12+fine*5+loss*48-smudges*53
    material("PaintedSteel",1500,[a,a+1,a+2],h,gloss,253-loss*49,6+loss*226)


def plaster():
    grit = noise(445)
    pores = sat((grit-.9*noise(201)-1.75)*2.1)
    sand = noise(157)+.51*grit
    trowel = noise(16,53)
    dry = noise(7)+.43*trowel+.27*noise(43,26)
    stains = sat((noise(5)+.28*noise(52,12)-.39)*.9)
    a = 201+dry*4.8+3.1*sand-32*pores-12*stains
    h = .66*dry+.22*sand+.12*grit-.73*pores
    gloss = 44+dry*4+stains*22+5*sand-24*pores
    material("Plaster",2000,[a+4,a,a-8-4*stains],h,gloss,250-60*pores-4*stains)


if __name__=="__main__":
    terrazzo()
    painted_steel()
    plaster()
