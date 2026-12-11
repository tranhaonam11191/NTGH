"""Builds the text-free Google Play graphics from StoreAssets/GooglePlay/{raw/v2,art}. Run: python Tools/StoreScreens/build_store_screens.py"""
from pathlib import Path
from PIL import Image, ImageDraw, ImageEnhance, ImageFilter

REPO = Path(__file__).resolve().parents[2]
ROOT = REPO / "StoreAssets" / "GooglePlay"
OUT = ROOT / "phone_1080x1920"
W, H = 1080, 1920


def load(rel): return Image.open(ROOT / rel).convert("RGB")


def cover(im, w, h, ay=.5, ax=.5):
    s = max(w / im.width, h / im.height)
    im = im.resize((round(im.width * s), round(im.height * s)), Image.LANCZOS)
    x, y = round((im.width - w) * ax), round((im.height - h) * ay)
    return im.crop((x, y, x + w, y + h))


def zoom(im, box): return im.crop(box).resize((W, H), Image.LANCZOS)


def rounded(im, r):
    m = Image.new("L", (im.width * 2, im.height * 2))
    ImageDraw.Draw(m).rounded_rectangle((0, 0, m.width - 1, m.height - 1), r * 2, fill=255)
    im = im.convert("RGBA"); im.putalpha(m.resize(im.size, Image.LANCZOS)); return im


HOME_BUTTONS = (
    (22, 170, 170, 319, 24),
    (22, 341, 170, 490, 24),
    (910, 170, 1058, 319, 24),
    (910, 341, 1058, 490, 24),
    (910, 511, 1058, 660, 24),
    (24, 1620, 168, 1764, 24),
    (912, 1620, 1056, 1764, 24),
)


def home():
    art_path = ROOT / "art" / "v2_home_hat_tieu.png"
    raw = load("raw/v2/home.png")
    if art_path.exists():
        im = cover(load("art/v2_home_hat_tieu.png"), W, H).convert("RGBA")
        for x0, y0, x1, y1, r in HOME_BUTTONS:
            btn = rounded(raw.crop((x0, y0, x1, y1)), r)
            im.alpha_composite(btn, (x0, y0))
        return im.convert("RGB")
    im = raw
    # The backdrop's neon sign carries Chinese characters: melt them into glow.
    for box in ((948, 478, 1052, 516), (944, 656, 1052, 732)):
        im.paste(im.crop(box).filter(ImageFilter.GaussianBlur(16)), box)
    return im


def battle():
    im = load("raw/v2/battle.png")
    # Stretch the HP bars over the space left by the hidden names.
    for y0, y1 in BARS:
        bar = im.crop((650, y0, 946, y1)); w = 946 - 372
        out = Image.new("RGB", (w, y1 - y0))
        out.paste(bar.crop((40, 0, 256, bar.height)).resize((w, bar.height)))
        out.paste(bar.crop((0, 0, 40, bar.height)), (0, 0)); out.paste(bar.crop((256, 0, 296, bar.height)), (w - 40, 0))
        im.paste(out, (372, y0))
    # Portrait without the cigarette of the in-battle art.
    art = Image.open(REPO / "Assets/Project/Textures/Characters/QuaDen.png").convert("RGBA")
    art = art.crop(art.getbbox()); l, t, r, b = PORTRAIT
    s = (b - t) * .98 / art.height; art = art.resize((round(art.width * s), round(art.height * s)), Image.LANCZOS)
    bg = Image.new("RGBA", (r - l, b - t), (20, 24, 34, 255)); bg.paste(art, ((r - l - art.width) // 2, b - t - art.height), art)
    p = rounded(bg, 12); im.paste(p, (l, t), p)
    tense_dau_bu(im, (811, 1313, 945, 1595), 5)
    return zoom(im, (76, 110, 1004, 1760))


def tense_dau_bu(im, box, r=8, red=None):
    """Covers the calm Đầu Bự art inside box with the angry portrait, keeping the box's own red."""
    l, t, r_, b = box
    art = Image.open(REPO / "Assets/Project/Textures/LevelTextures/dau_bu_tuc_gian_ao_trang.png").convert("RGBA")
    art = art.crop(art.getchannel("A").point(lambda v: 255 if v > 16 else 0).getbbox())
    s = (b - t) * .94 / art.height; art = art.resize((round(art.width * s), round(art.height * s)), Image.LANCZOS)
    red = red or im.getpixel((l + 8, t + 10))
    bg = Image.new("RGBA", (r_ - l, b - t), red + (255,))
    glow = Image.new("RGBA", bg.size); ImageDraw.Draw(glow).ellipse((0, 0, bg.width, bg.height * 3 // 4), fill=(190, 40, 40, 150))
    if bg.width > 400: bg.alpha_composite(glow.filter(ImageFilter.GaussianBlur(110)))
    x = (bg.width - art.width) // 2; layer = Image.new("RGBA", bg.size); layer.paste(art, (x, bg.height - art.height), art); bg.alpha_composite(layer)
    p = rounded(bg, r); im.paste(p, (l, t), p)


def collection():
    col = load("raw/v2/col.png")
    def tile(r, c): x, y = 180 + round(c * 249.5), 376 + round(r * 366); return col.crop((x, y, x + 222, y + 338))
    big = {n: load(f"raw/v2/c_{n}.png").crop((74, 0, 1006, 1350)) for n in ("dai_phi", "tran_hao_nam", "qua_den")}
    db = big["tran_hao_nam"].copy(); icon = db.crop((60, 50, 232, 222)).copy()
    tense_dau_bu(db, (72, 68, 864, 1080), 24, (74, 12, 16)); db.paste(icon, (60, 50))
    rows = ((tile(0, 2), tile(1, 1), tile(2, 1)), (big["dai_phi"], big["tran_hao_nam"], big["qua_den"]), (tile(2, 0), db, tile(2, 2)))
    bg = cover(load("art/v2_quaden.png"), W, H)
    bg = ImageEnhance.Brightness(bg.filter(ImageFilter.GaussianBlur(30))).enhance(.5).convert("RGBA")
    for r, row in enumerate(rows):
        w, h = 344, 512
        for c, card in enumerate(row):
            k = rounded(card.resize((w, h), Image.LANCZOS), 16)
            bg.alpha_composite(k, (12 + c * 356, 166 + r * 538))
    return bg


BARS = ((138, 182), (1206, 1250))
PORTRAIT = (140, 164, 347, 498)


def cards():
    bg = cover(load("art/v2_showdown.png"), W, H)
    bg = ImageEnhance.Brightness(bg.filter(ImageFilter.GaussianBlur(26))).enhance(.6).convert("RGBA")
    rays = Image.new("RGBA", bg.size); d = ImageDraw.Draw(rays)
    from math import cos, sin, radians
    for a in range(0, 360, 20):
        d.polygon([(540, 960)] + [(540 + 1700 * cos(radians(a + k)), 960 + 1700 * sin(radians(a + k))) for k in (-4, 4)], fill=(255, 190, 70, 70))
    bg.alpha_composite(rays.filter(ImageFilter.GaussianBlur(12)))

    def put(name, cx, cy, width, ang):
        c = load(f"raw/v2/c_{name}.png").crop((74, 0, 1006, 1350))
        c = rounded(c.resize((width, round(width * 1350 / 932)), Image.LANCZOS), 30)
        c = c.rotate(ang, Image.BICUBIC, expand=True); pos = (cx - c.width // 2, cy - c.height // 2)
        for col, blur in (((0, 0, 0, 255), 40), ((255, 196, 80, 255), 16)):
            g = Image.new("RGBA", bg.size); g.paste(Image.new("RGBA", c.size, col), pos, c.getchannel("A")); bg.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur)))
        bg.alpha_composite(Image.new("RGBA", bg.size)); layer = Image.new("RGBA", bg.size); layer.paste(c, pos, c); bg.alpha_composite(layer)

    put("dai_phi", 300, 500, 590, 10)
    put("qua_den", 780, 500, 590, -10)
    put("tran_hao_nam", 540, 1240, 800, 0)
    return bg


def feature():
    if (ROOT / "art/PageImage.png").exists():
        return cover(load("art/PageImage.png"), 1024, 500, ay=.5, ax=.18)
    return cover(load("art/v2_feature.png"), 1024, 500, .35)


def save(im, path):
    path.parent.mkdir(parents=True, exist_ok=True); im.convert("RGB").save(path, optimize=True)
    assert path.stat().st_size < 8 << 20, f"{path.name} > 8 MB"
    print(path.relative_to(ROOT), im.size, f"{path.stat().st_size >> 10} KB")


if __name__ == "__main__":
    shots = {
        "01_showdown": lambda: cover(load("art/v2_showdown.png"), W, H),
        "02_home_hat_tieu": home,
        "03_battle": battle,
        "04_cards": cards,
        "05_haonam_vs_quaden": lambda: cover(load("art/v2_quaden.png"), W, H),
        "06_house_upgrade": lambda: cover(load("art/v2_house_crew.png"), W, H) if (ROOT / "art/v2_house_crew.png").exists() else cover(load("art/v2_house.png"), W, H),
        "07_arena_dau_bu": lambda: cover(load("art/v2_arena_banner.png"), W, H) if (ROOT / "art/v2_arena_banner.png").exists() else zoom(load("art/v2_arena.png"), (54, 130, 1026, 1858)),
        "08_collection": collection,
    }
    for n, f in shots.items():
        try: save(f(), OUT / f"{n}.png")
        except FileNotFoundError as e: print("SKIP", n, e)
    try: save(feature(), ROOT / "feature_graphic_1024x500.png")
    except FileNotFoundError as e: print("SKIP feature", e)
