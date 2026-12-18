import os
import math
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageEnhance

ROOT = r"D:\Projects_UNITY\NTGH2\ntgh"
OUT_DIR = os.path.join(ROOT, "BlenderIntro", "Ad_Promo_18s", "assets")
os.makedirs(OUT_DIR, exist_ok=True)

FONT_BOLD = os.path.join(ROOT, r"Assets\Project\Font\NotoSans\NotoSans-Bold.ttf")
FONT_SERIF = os.path.join(ROOT, r"Assets\Project\Font\LibreBaskerville-Bold.ttf")

# Source assets
BG_HK_NIGHT = os.path.join(ROOT, r"Assets\Project\Scenes\Sprites\Bgr\Bgr_HongKong_Night_90s.jpg")
BG_HK_ALLEY = os.path.join(ROOT, r"Assets\Project\Scenes\Sprites\Bgr\Bgr_HongKong_Battle_Alley.jpg")
BG_HK_STAGE = os.path.join(ROOT, r"Assets\Project\Scenes\Sprites\Bgr\Bgr_HongKong_Battle_Stage.jpg")

CARD_BACK_SRC = os.path.join(ROOT, r"Assets\Project\Textures\UI\Cards\card_back.png")
CARD_FRAME_ATK = os.path.join(ROOT, r"Assets\Project\Textures\UI\Cards\card_frame_atk.png")
CARD_FRAME_DEF = os.path.join(ROOT, r"Assets\Project\Textures\UI\Cards\card_frame_def.png")
CARD_FRAME_HEAL = os.path.join(ROOT, r"Assets\Project\Textures\UI\Cards\card_frame_heal.png")

CHAR_HAN_HAN_RED = os.path.join(ROOT, r"Assets\Project\Textures\HomeHeroes\HanHan\han_han_01_nightclub.png")
CHAR_HAN_HAN_GLAM = os.path.join(ROOT, r"Assets\Project\Textures\HomeHeroes\HanHan\han_han_06_lace_glam.png")
CHAR_HAT_TIEU_QIPAO = os.path.join(ROOT, r"Assets\Project\Textures\HomeHeroes\HatTieu\hat_tieu_06_lace_qipao.png")
CHAR_HAT_TIEU_PARTY = os.path.join(ROOT, r"Assets\Project\Textures\HomeHeroes\HatTieu\hat_tieu_02_party.png")
CHAR_QUA_DEN = os.path.join(ROOT, r"Assets\Project\Textures\Characters\QuaDen.png")
CHAR_THAI_TU = os.path.join(ROOT, r"Assets\Project\Textures\Characters\ThaiTu.png")
CHAR_DAU_BU_LONGDAU = os.path.join(ROOT, r"Assets\Project\Textures\HomeHeroes\DauBu\dau_bu_lv5_longdau.png")
CHAR_HAO_NAM = os.path.join(ROOT, r"Assets\Project\Textures\HomeHeroes\TranHaoNam\hao_nam_04_trenchcoat.png")


def load_font(path, size):
    try:
        return ImageFont.truetype(path, size)
    except Exception:
        return ImageFont.load_default()


def draw_text_outlined(draw, pos, text, font, fill, outline=(0, 0, 0, 255), stroke=4, anchor="mm"):
    x, y = pos
    draw.text((x, y), text, font=font, fill=fill, anchor=anchor, stroke_width=stroke, stroke_fill=outline)


def make_gradient_bg(w, h, top_col, mid_col, bot_col):
    img = Image.new("RGBA", (w, h))
    px = img.load()
    for y in range(h):
        t = y / max(1, h - 1)
        if t < 0.5:
            k = t * 2.0
            r = int(top_col[0] + (mid_col[0] - top_col[0]) * k)
            g = int(top_col[1] + (mid_col[1] - top_col[1]) * k)
            b = int(top_col[2] + (mid_col[2] - top_col[2]) * k)
        else:
            k = (t - 0.5) * 2.0
            r = int(mid_col[0] + (bot_col[0] - mid_col[0]) * k)
            g = int(mid_col[1] + (bot_col[1] - mid_col[1]) * k)
            b = int(mid_col[2] + (bot_col[2] - mid_col[2]) * k)
        for x in range(w):
            px[x, y] = (r, g, b, 255)
    return img


def make_radial_glow(w, h, center, radius, color_rgb, max_alpha=190):
    overlay = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    draw = ImageDraw.Draw(overlay)
    cx, cy = center
    steps = 28
    for i in range(steps, 0, -1):
        frac = i / steps
        r = radius * frac
        a = int(max_alpha * (1.0 - frac) ** 1.6)
        draw.ellipse((cx - r, cy - r, cx + r, cy + r), fill=(color_rgb[0], color_rgb[1], color_rgb[2], a))
    return overlay


def build_card(out_name, char_path, frame_path, char_name, subtitle, rarity, stars, accent_rgb, bg_colors, crop_mode="full", power_text="99,800"):
    W, H = 640, 930
    card = Image.new("RGBA", (W, H), (0, 0, 0, 0))

    # Inner rounded card backing
    inner = make_gradient_bg(W - 44, H - 44, bg_colors[0], bg_colors[1], bg_colors[2])

    # Subtle diagonal speed stripes / rays
    rays = Image.new("RGBA", inner.size, (0, 0, 0, 0))
    rdraw = ImageDraw.Draw(rays)
    cx, cy = inner.width // 2, int(inner.height * 0.42)
    for ang_deg in range(0, 360, 18):
        a1 = math.radians(ang_deg)
        a2 = math.radians(ang_deg + 7)
        R = 900
        p1 = (cx, cy)
        p2 = (cx + math.cos(a1) * R, cy + math.sin(a1) * R)
        p3 = (cx + math.cos(a2) * R, cy + math.sin(a2) * R)
        rdraw.polygon([p1, p2, p3], fill=(accent_rgb[0], accent_rgb[1], accent_rgb[2], 32))
    inner = Image.alpha_composite(inner, rays)

    # Glow behind character
    glow = make_radial_glow(inner.width, inner.height, (cx, cy), 340, accent_rgb, max_alpha=210)
    inner = Image.alpha_composite(inner, glow)

    # Character art placement
    ch = Image.open(char_path).convert("RGBA")
    bbox = ch.getbbox()
    if bbox:
        ch = ch.crop(bbox)

    if crop_mode == "bust":
        # Show upper 75% nicely large
        target_h = int(inner.height * 0.96)
        scale = target_h / ch.height
        ch = ch.resize((int(ch.width * scale), target_h), Image.Resampling.LANCZOS)
        paste_x = (inner.width - ch.width) // 2
        paste_y = 26
    elif crop_mode == "upper":
        # Crop slightly lower legs so face/body fills card heroically
        cut_h = int(ch.height * 0.80)
        ch = ch.crop((0, 0, ch.width, cut_h))
        target_h = int(inner.height * 0.93)
        scale = target_h / ch.height
        ch = ch.resize((int(ch.width * scale), target_h), Image.Resampling.LANCZOS)
        paste_x = (inner.width - ch.width) // 2
        paste_y = 18
    else:
        target_h = int(inner.height * 0.86)
        scale = target_h / ch.height
        new_w = int(ch.width * scale)
        if new_w > int(inner.width * 0.96):
            scale = (inner.width * 0.96) / ch.width
            new_w = int(ch.width * scale)
            target_h = int(ch.height * scale)
        ch = ch.resize((new_w, target_h), Image.Resampling.LANCZOS)
        paste_x = (inner.width - ch.width) // 2
        paste_y = int((inner.height - ch.height) * 0.30)

    # Soft character drop shadow
    shadow = Image.new("RGBA", ch.size, (0, 0, 0, 0))
    sh_alpha = ch.split()[3].point(lambda a: int(a * 0.55))
    shadow.paste((0, 0, 0, 255), (0, 0), sh_alpha)
    shadow = shadow.filter(ImageFilter.GaussianBlur(10))
    inner.alpha_composite(shadow, (paste_x + 8, paste_y + 12))
    inner.alpha_composite(ch, (paste_x, paste_y))

    # Bottom dark fade nameplate gradient
    grad = Image.new("RGBA", (inner.width, 250), (0, 0, 0, 0))
    gdraw = ImageDraw.Draw(grad)
    for y in range(250):
        a = int(235 * (y / 249) ** 1.35)
        gdraw.line((0, y, inner.width, y), fill=(8, 4, 14, a))
    inner.alpha_composite(grad, (0, inner.height - 250))

    # Rounded mask for inner
    mask = Image.new("L", inner.size, 0)
    mdraw = ImageDraw.Draw(mask)
    mdraw.rounded_rectangle((0, 0, inner.width - 1, inner.height - 1), radius=34, fill=255)
    card.paste(inner, (22, 22), mask)

    # Frame overlay (sharp upscale of real game card frame)
    frame = Image.open(frame_path).convert("RGBA").resize((W, H), Image.Resampling.LANCZOS)
    # Remove opaque white center from card_frame_*.png if present by keying near-white pixels
    f_px = frame.load()
    for y in range(frame.height):
        for x in range(frame.width):
            r, g, b, a = f_px[x, y]
            # Keep frame borders; make bright flat white interior transparent
            if a > 200 and r > 238 and g > 238 and b > 238:
                f_px[x, y] = (r, g, b, 0)
    card = Image.alpha_composite(card, frame)

    # Metallic diagonal sheen highlight
    sheen = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    sdraw = ImageDraw.Draw(sheen)
    sdraw.polygon([(80, 0), (220, 0), (W, 560), (W, 700)], fill=(255, 255, 255, 26))
    sdraw.polygon([(260, 0), (310, 0), (W, 430), (W, 480)], fill=(255, 245, 200, 32))
    sheen_mask = Image.new("L", (W, H), 0)
    ImageDraw.Draw(sheen_mask).rounded_rectangle((22, 22, W - 22, H - 22), radius=34, fill=255)
    card.paste(Image.alpha_composite(card, sheen), (0, 0), sheen_mask)

    draw = ImageDraw.Draw(card)

    # Top-left Rarity Badge (SSR / UR)
    badge_col = (255, 196, 36, 255) if rarity == "UR" else (255, 72, 130, 255)
    if rarity == "SSR":
        badge_bg = (145, 16, 48, 245)
        badge_border = (255, 215, 100, 255)
    else:
        badge_bg = (195, 110, 8, 250)
        badge_border = (255, 245, 160, 255)
    draw.rounded_rectangle((46, 44, 198, 120), radius=18, fill=badge_bg, outline=badge_border, width=5)
    font_rar = load_font(FONT_BOLD, 54)
    draw_text_outlined(draw, (122, 81), rarity, font_rar, (255, 245, 185, 255), outline=(45, 10, 0, 255), stroke=4)

    # Top-right Power Pill
    draw.rounded_rectangle((W - 228, 50, W - 46, 106), radius=16, fill=(18, 12, 26, 220), outline=badge_border, width=3)
    font_pwr = load_font(FONT_BOLD, 28)
    draw_text_outlined(draw, (W - 137, 78), f"LỰC {power_text}", font_pwr, (255, 225, 120, 255), outline=(0, 0, 0, 255), stroke=2)

    # Stars above name
    star_y = H - 178
    star_gap = 46
    start_x = W // 2 - (stars - 1) * star_gap // 2
    for i in range(stars):
        sx = start_x + i * star_gap
        pts = []
        for k in range(10):
            ang = math.radians(-90 + k * 36)
            rad = 21 if k % 2 == 0 else 9
            pts.append((sx + math.cos(ang) * rad, star_y + math.sin(ang) * rad))
        draw.polygon(pts, fill=(255, 215, 55, 255), outline=(90, 35, 0, 255))

    # Character Name & Subtitle
    font_name = load_font(FONT_BOLD, 60)
    font_sub = load_font(FONT_BOLD, 28)
    draw_text_outlined(draw, (W // 2, H - 116), char_name, font_name, (255, 246, 214, 255), outline=(25, 0, 10, 255), stroke=6)
    draw_text_outlined(draw, (W // 2, H - 62), subtitle, font_sub, (accent_rgb[0], accent_rgb[1], accent_rgb[2], 255), outline=(0, 0, 0, 255), stroke=4)

    out_path = os.path.join(OUT_DIR, out_name)
    card.save(out_path)
    print(f"Saved card: {out_path}")


def build_card_back():
    src = Image.open(CARD_BACK_SRC).convert("RGBA").resize((640, 930), Image.Resampling.LANCZOS)
    # Add subtle golden outer glow edge
    draw = ImageDraw.Draw(src)
    draw.rounded_rectangle((12, 12, 628, 918), radius=34, outline=(255, 215, 95, 210), width=6)
    out_path = os.path.join(OUT_DIR, "card_back_hd.png")
    src.save(out_path)
    print(f"Saved card back: {out_path}")


def build_banner(out_name, w, h, line1, line2=None, fill1=(255, 232, 140, 255), fill2=(255, 255, 255, 255), bg_rgba=None, border_rgba=(255, 200, 60, 240), size1=58, size2=36):
    img = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    draw = ImageDraw.Draw(img)
    if bg_rgba is not None:
        draw.rounded_rectangle((12, 12, w - 12, h - 12), radius=28, fill=bg_rgba, outline=border_rgba, width=5)

    f1 = load_font(FONT_BOLD, size1)
    if line2:
        f2 = load_font(FONT_BOLD, size2)
        draw_text_outlined(draw, (w // 2, int(h * 0.36)), line1, f1, fill1, outline=(20, 0, 10, 255), stroke=7)
        draw_text_outlined(draw, (w // 2, int(h * 0.72)), line2, f2, fill2, outline=(20, 0, 10, 255), stroke=5)
    else:
        draw_text_outlined(draw, (w // 2, h // 2), line1, f1, fill1, outline=(20, 0, 10, 255), stroke=7)

    out_path = os.path.join(OUT_DIR, out_name)
    img.save(out_path)
    print(f"Saved banner: {out_path}")


def build_cta_button():
    w, h = 760, 170
    img = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    draw = ImageDraw.Draw(img)
    # Outer glow
    glow = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    ImageDraw.Draw(glow).rounded_rectangle((16, 16, w - 16, h - 16), radius=50, fill=(255, 65, 35, 190))
    glow = glow.filter(ImageFilter.GaussianBlur(14))
    img = Image.alpha_composite(img, glow)

    draw = ImageDraw.Draw(img)
    draw.rounded_rectangle((24, 24, w - 24, h - 24), radius=44, fill=(210, 24, 42, 255), outline=(255, 224, 110, 255), width=7)
    # Gloss strip
    gloss = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    ImageDraw.Draw(gloss).rounded_rectangle((36, 34, w - 36, h // 2), radius=30, fill=(255, 255, 255, 55))
    img = Image.alpha_composite(img, gloss)

    draw = ImageDraw.Draw(img)
    f = load_font(FONT_BOLD, 62)
    draw_text_outlined(draw, (w // 2, h // 2 - 2), "TẢI NGAY MIỄN PHÍ", f, (255, 248, 210, 255), outline=(65, 0, 5, 255), stroke=6)
    out_path = os.path.join(OUT_DIR, "cta_button.png")
    img.save(out_path)
    print(f"Saved CTA: {out_path}")


def build_shockwave(out_name, color_rgb):
    size = 1024
    img = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    cx, cy = size // 2, size // 2
    # Radial burst glow
    glow = make_radial_glow(size, size, (cx, cy), 490, color_rgb, max_alpha=240)
    img = Image.alpha_composite(img, glow)

    draw = ImageDraw.Draw(img)
    # Crisp shock rings
    draw.ellipse((cx - 390, cy - 390, cx + 390, cy + 390), outline=(255, 250, 220, 210), width=12)
    draw.ellipse((cx - 310, cy - 310, cx + 310, cy + 310), outline=(color_rgb[0], color_rgb[1], color_rgb[2], 230), width=18)

    # Burst rays
    for deg in range(0, 360, 15):
        ang = math.radians(deg)
        r_in = 140 if deg % 30 == 0 else 210
        r_out = 490 if deg % 30 == 0 else 390
        w_ang = 0.045 if deg % 30 == 0 else 0.025
        p1 = (cx + math.cos(ang - w_ang) * r_in, cy + math.sin(ang - w_ang) * r_in)
        p2 = (cx + math.cos(ang) * r_out, cy + math.sin(ang) * r_out)
        p3 = (cx + math.cos(ang + w_ang) * r_in, cy + math.sin(ang + w_ang) * r_in)
        draw.polygon([p1, p2, p3], fill=(255, 248, 210, 185))

    out_path = os.path.join(OUT_DIR, out_name)
    img.save(out_path)
    print(f"Saved shockwave: {out_path}")


def main():
    build_card_back()

    # Hero Cards
    build_card(
        "card_hanhan_ssr.png",
        CHAR_HAN_HAN_RED,
        CARD_FRAME_HEAL,
        "HÂN HÂN",
        "HỒNG NHAN ĐÊM HỘI",
        "SSR",
        5,
        (255, 110, 175),
        ((70, 10, 42), (145, 22, 68), (22, 6, 22)),
        crop_mode="upper",
        power_text="96,400",
    )
    build_card(
        "card_hattieu_ssr.png",
        CHAR_HAT_TIEU_QIPAO,
        CARD_FRAME_DEF,
        "HẠT TIÊU",
        "SƯỜN XÁM RỒNG VÀNG",
        "SSR",
        5,
        (80, 225, 255),
        ((8, 24, 46), (22, 66, 96), (10, 12, 24)),
        crop_mode="upper",
        power_text="98,200",
    )
    build_card(
        "card_quaden_ur.png",
        CHAR_QUA_DEN,
        CARD_FRAME_ATK,
        "QUẠ ĐEN",
        "SÁT THỦ ĐÔNG ANH",
        "UR",
        5,
        (255, 105, 50),
        ((58, 12, 10), (138, 28, 16), (18, 6, 8)),
        crop_mode="bust",
        power_text="112,500",
    )
    build_card(
        "card_daubu_ur.png",
        CHAR_DAU_BU_LONGDAU,
        CARD_FRAME_ATK,
        "ĐẦU BỰ",
        "LONG ĐẦU HỒNG HƯNG",
        "UR",
        5,
        (255, 205, 65),
        ((58, 36, 8), (140, 82, 14), (20, 10, 6)),
        crop_mode="upper",
        power_text="118,900",
    )
    build_card(
        "card_haonam_ur.png",
        CHAR_HAO_NAM,
        CARD_FRAME_ATK,
        "TRẦN HẠO NAM",
        "ĐẠI CA VỊNH ĐỒNG LA",
        "UR",
        5,
        (255, 190, 55),
        ((38, 16, 48), (110, 28, 32), (12, 8, 18)),
        crop_mode="upper",
        power_text="125,000",
    )

    # Copy/prepare clean transparent cutouts with trimmed bbox for crisp pop-out animation
    for out_name, src_path in [
        ("cutout_hanhan_glam.png", CHAR_HAN_HAN_GLAM),
        ("cutout_hanhan_red.png", CHAR_HAN_HAN_RED),
        ("cutout_hattieu_qipao.png", CHAR_HAT_TIEU_QIPAO),
        ("cutout_hattieu_party.png", CHAR_HAT_TIEU_PARTY),
        ("cutout_quaden.png", CHAR_QUA_DEN),
        ("cutout_daubu.png", CHAR_DAU_BU_LONGDAU),
        ("cutout_haonam.png", CHAR_HAO_NAM),
        ("cutout_thaitu.png", CHAR_THAI_TU),
    ]:
        im = Image.open(src_path).convert("RGBA")
        bb = im.getbbox()
        if bb:
            im = im.crop(bb)
        im.save(os.path.join(OUT_DIR, out_name))
        print(f"Saved cutout: {out_name} {im.size}")

    # Shockwave VFX sprites
    build_shockwave("fx_shock_pink.png", (255, 70, 165))
    build_shockwave("fx_shock_cyan.png", (65, 225, 255))
    build_shockwave("fx_shock_gold.png", (255, 195, 45))
    build_shockwave("fx_shock_red.png", (255, 55, 40))

    # Cinematic Vietnamese Banners
    build_banner(
        "txt_hook.png", 960, 250,
        "HỒNG KÔNG VỀ ĐÊM...",
        "QUY TỤ MỸ NỮ & ĐẠI CA!",
        fill1=(255, 225, 120, 255),
        fill2=(255, 110, 155, 255),
        bg_rgba=(12, 4, 18, 175),
        border_rgba=(255, 90, 145, 235),
        size1=62, size2=46,
    )
    build_banner(
        "txt_beauty.png", 960, 180,
        "MỸ NỮ GIANG HỒ • SỞ HỮU NGAY!",
        None,
        fill1=(255, 238, 165, 255),
        bg_rgba=(32, 6, 26, 195),
        border_rgba=(255, 115, 185, 240),
        size1=46,
    )
    build_banner(
        "txt_boss.png", 960, 190,
        "ĐẠI CA TRANH BÁ",
        "ĐỊNH ĐOẠT GIANG HỒ!",
        fill1=(255, 200, 75, 255),
        fill2=(255, 95, 70, 255),
        bg_rgba=(28, 6, 8, 205),
        border_rgba=(255, 150, 50, 245),
        size1=56, size2=40,
    )
    build_banner(
        "txt_gacha.png", 980, 220,
        "100 LƯỢT QUAY MIỄN PHÍ!",
        "ĐĂNG NHẬP NHẬN TƯỚNG SSR!",
        fill1=(255, 225, 75, 255),
        fill2=(255, 255, 255, 255),
        bg_rgba=(18, 8, 28, 205),
        border_rgba=(255, 210, 70, 250),
        size1=56, size2=40,
    )
    build_banner(
        "txt_title_main.png", 980, 260,
        "NGƯỜI TRONG",
        "GIANG HỒ",
        fill1=(255, 222, 95, 255),
        fill2=(255, 75, 65, 255),
        bg_rgba=None,
        size1=88, size2=106,
    )
    build_banner(
        "txt_sub_end.png", 900, 110,
        "GAME THẺ BÀI RPG HỒNG KÔNG",
        None,
        fill1=(255, 238, 195, 255),
        bg_rgba=(12, 6, 20, 180),
        border_rgba=(255, 195, 70, 220),
        size1=38,
    )
    build_banner(
        "txt_giftcode.png", 720, 100,
        "GIFTCODE: NTGH888",
        None,
        fill1=(110, 255, 215, 255),
        bg_rgba=(8, 28, 32, 220),
        border_rgba=(80, 240, 210, 245),
        size1=40,
    )
    build_cta_button()

    # Slightly darker high-contrast prepared backgrounds for neon pop
    for out_name, src_path, bri, con in [
        ("bg_hk_night.jpg", BG_HK_NIGHT, 0.85, 1.18),
        ("bg_hk_alley.jpg", BG_HK_ALLEY, 0.82, 1.22),
        ("bg_hk_stage.jpg", BG_HK_STAGE, 0.78, 1.25),
    ]:
        im = Image.open(src_path).convert("RGB")
        im = ImageEnhance.Brightness(im).enhance(bri)
        im = ImageEnhance.Contrast(im).enhance(con)
        im = ImageEnhance.Color(im).enhance(1.18)
        im.save(os.path.join(OUT_DIR, out_name), quality=94)
        print(f"Saved bg: {out_name} {im.size}")

    print("ALL AD ASSETS GENERATED SUCCESSFULLY.")


if __name__ == "__main__":
    main()
