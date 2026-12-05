"""Generate full-body Home art and outfit thumbnails with the Meshy Image-to-Image API.

Usage (repo root; the key comes from the environment, never from a file):
    [Environment]::SetEnvironmentVariable("MESHY_API_KEY", "<key>", "User")   # once, in your own terminal
    python -P Tools/HomeHeroArt/meshy_generate.py [--only dau_bu] [--file hao_nam_02_suit] [--force] [--no-thumbs]
    python -P Tools/HomeHeroArt/meshy_generate.py --reclean        # re-run the alpha cleanup on _raw files only

Full body: reference images (data URIs) + prompt, transparent background, then the alpha is cleaned
(holes and specks removed, hard edge, colour decontaminated) and the figure is fitted on 640x1536,
feet 16 px above the bottom edge.
Thumbnail: an icon of the outfit's clothes only (no person), made from the full-body image, 256x256.
Output: D:/NTGH/HomeHeroArt/<Folder>/<file>.png and <Folder>/thumbs/<file>_thumb.png; raw downloads in _raw/.
Existing files are skipped unless --force. Then run import_home_hero_art.py.
"""
import argparse
import base64
import io
import json
import os
import sys
import time
import urllib.error
import urllib.request

import numpy as np
from PIL import Image
from scipy import ndimage

API = "https://api.meshy.ai/openapi/v1/image-to-image"
OUT = "D:/NTGH/HomeHeroArt"
TEX = "Assets/Project/Textures"
CANVAS = (640, 1536)
THUMB = (256, 256)
BOTTOM_MARGIN = 16
TOP_MARGIN = 40

STYLE = ("Art style: 1990s Hong Kong gangster manhua, bold black ink outlines, flat comic cel shading, "
         "hand-drawn comic illustration, NOT photorealistic, NOT a 3D render, NOT painterly. "
         "Same face, hairstyle and skin tone as the reference. {who} "
         "Full body from the top of the head to the feet, whole figure visible, centered, single character, "
         "plain pure white background, no text, no logo, no brand marks, no floor shadow.")
MAN = ("Adult man with tall heroic manhua proportions: about 8 heads tall, small head, long legs, "
       "broad shoulders, natural anatomy, not stocky, not chibi.")
HAO_NAM_RULE = " He has NO tattoos anywhere: clean bare skin on arms, shoulders and chest."
WOMAN = ("Adult woman in her mid twenties with tall fashion-model proportions: about 8 heads tall, long legs, "
         "slim waist, curvy figure. Alluring, confident, glamorous and sexy fashion-magazine pose. "
         "Fully clothed in stylish modern fashion, tasteful, no nudity, no lingerie.")
THUMB_PROMPT = ("Game shop item icon. Show ONLY the clothing and accessories this character is wearing in the reference "
                "(top, jacket, bottoms, shoes, jewelry), exactly those items with the same colors and patterns, nothing extra, "
                "do not add any garment that is not in the reference. Each item appears exactly ONCE: one top, one pair of "
                "trousers or one skirt, exactly ONE matching pair of shoes, no duplicates. No props such as drinks, glasses, "
                "keys, phones, helmets or cigarettes. Neatly arranged as a flat lay, seen from above. "
                "NO person, NO body, NO face, "
                "NO mannequin, NO hands. 1990s manhua comic style, bold black ink outlines, flat cel colors, "
                "centered, compact, plain pure white background, no text, no logo.")

DAU_BU_STYLE_REF = TEX + "/DauBuSkins/dau_bu_rank_lineup_concept.png"
HAO_NAM = TEX + "/Characters/TranHaoNam.png"
HAN_HAN = TEX + "/LevelTextures/han_han_l03_bar.png"
HAT_TIEU = [TEX + "/LevelTextures/hat_tieu.png", "D:/NTGH/HatTieu_Refs/hat_tieu_street_manhua_01.jpg"]


def preview(name):
    return [TEX + "/DauBuSkins/Previews/OutfitPreview_" + name + ".png", DAU_BU_STYLE_REF]


DAU_BU_KEEP = ("Redraw the character from the first reference in high resolution, keeping his outfit exactly; "
               "match the drawing style of the second reference (the comic lineup). ")

# (group, output file, reference images, outfit and pose)
JOBS = [
    ("dau_bu", "DauBu/dau_bu_lv1_tucuu.png", preview("Lv1_TuCuu"),
     DAU_BU_KEEP + "Buzz-cut young man, grey t-shirt, faded jeans, canvas sneakers, both hands in pockets, slight lean."),
    ("dau_bu", "DauBu/dau_bu_lv2_hongcon.png", preview("Lv2_HongCon"),
     DAU_BU_KEEP + "Black track jacket with white stripes, white tank top, silver chain, track pants, sneakers, hands in pockets."),
    ("dau_bu", "DauBu/dau_bu_lv3_songhoa.png", preview("Lv3_SongHoaHongCon"),
     DAU_BU_KEEP + "Wine-red leather biker jacket, black shirt, black trousers, black combat boots, hands in pockets."),
    ("dau_bu", "DauBu/dau_bu_lv4_nhilo.png", preview("Lv4_NhiLoNguyenSoai"),
     DAU_BU_KEEP + "Navy double-breasted suit with gold buttons, gold dragon pin, black shirt, polished shoes, hands in pockets."),
    ("dau_bu", "DauBu/dau_bu_lv5_longdau.png", preview("Lv5_LongDau"),
     DAU_BU_KEEP + "Long black overcoat with red lining worn over the shoulders, waistcoat embroidered with a gold dragon, "
                   "white shirt, red tie, black trousers, hands in pockets. Same flat inked comic look as the lineup, "
                   "no realistic fabric rendering."),
    ("hao_nam", "TranHaoNam/hao_nam_default.png", [HAO_NAM],
     "This man with shoulder-length black hair: grey-blue tank top, black leather jacket slung over one shoulder held by one hand, "
     "gold chain, black jeans, boots. Standing tall and relaxed."),
    ("hao_nam", "TranHaoNam/hao_nam_01_street.png", [HAO_NAM],
     "This man in an open short-sleeve shirt with an abstract tropical leaf print (no flags, no emblems, no symbols) over a grey tank top, "
     "black dress trousers, leather shoes. Both hands in pockets, looking to the side."),
    ("hao_nam", "TranHaoNam/hao_nam_02_suit.png", [HAO_NAM],
     "This man in a slim black suit, white shirt open at the collar, no tie. Arms crossed, confident."),
    ("hao_nam", "TranHaoNam/hao_nam_03_biker.png", [HAO_NAM],
     "This man in a zipped black leather biker jacket, leather pants, boots, fingerless gloves, holding a motorcycle helmet at his hip."),
    ("hao_nam", "TranHaoNam/hao_nam_04_trenchcoat.png", [HAO_NAM],
     "This man in a long charcoal trench coat over a black turtleneck, standing tall, coat hanging straight close to the body."),
    ("han_han", "HanHan/han_han_default.png", [HAN_HAN],
     "This woman with a high blonde ponytail, dark red lipstick, red heart choker, gold earrings: cropped pink leather jacket slipping "
     "off one shoulder, white crop top, low-rise light blue jeans, heeled ankle boots. Hip cocked to one side, one hand on her hip, "
     "the other on her jacket collar, head tilted, confident smile."),
    ("han_han", "HanHan/han_han_01_nightclub.png", [HAN_HAN],
     "This woman in a short red satin slip dress with thin straps and a side slit, black stiletto heels. S-curve stance with her weight "
     "on one leg, one hand lifting her ponytail, the other resting on her thigh, sultry gaze."),
    ("han_han", "HanHan/han_han_02_streetwear.png", [HAN_HAN],
     "This woman in a black cropped tube top, low-rise white cargo pants, pink bomber jacket slipping off both shoulders, chunky plain "
     "sneakers. Looking back over her shoulder, hip pushed out, one hand in her back pocket."),
    ("han_han", "HanHan/han_han_03_leather.png", [HAN_HAN],
     "This woman in a black zip-front leather mini dress, black over-the-knee boots, sunglasses pushed up on her head. Mid catwalk stride, "
     "one hand on her hip, ponytail swinging, seductive smile."),
    ("hat_tieu", "HatTieu/hat_tieu_default.png", HAT_TIEU,
     "This woman with short black pixie hair: cropped rust-orange denim jacket worn off the shoulders, white camisole, high-waist blue "
     "jeans, black belt with a round buckle, plain white sneakers. Leaning on one hip, thumb hooked on her belt, playful smirk."),
    ("hat_tieu", "HatTieu/hat_tieu_01_biker.png", HAT_TIEU,
     "This woman in a cropped black leather biker jacket open over a black sports bra top, glossy leather leggings, heeled biker boots. "
     "One knee bent, twirling motorbike keys on one finger, other hand on her hip, smirk."),
    ("hat_tieu", "HatTieu/hat_tieu_02_party.png", HAT_TIEU,
     "This woman in a metallic silver one-shoulder mini dress, strappy high heels. Glamorous S-curve pose, holding a cocktail glass at "
     "shoulder height, other hand on her hip, glancing over her shoulder."),
    ("hat_tieu", "HatTieu/hat_tieu_03_sporty.png", HAT_TIEU,
     "This woman in a white sports crop tank, high-waist denim shorts, red plaid shirt tied around her hips, backwards black cap, plain "
     "logo-free black and white high-top sneakers. One hand on her cap, winking, one leg crossed in front of the other."),
]


def who(group):
    if group in ("han_han", "hat_tieu"):
        return WOMAN
    return MAN + (HAO_NAM_RULE if group == "hao_nam" else "")


def thumb_rel(rel):
    folder, name = rel.rsplit("/", 1)
    return folder + "/thumbs/" + name[:-4] + "_thumb.png"


def user_env(name):
    """Windows user-level variable set after this shell started (HKCU\\Environment)."""
    try:
        import winreg
        with winreg.OpenKey(winreg.HKEY_CURRENT_USER, "Environment") as k:
            return winreg.QueryValueEx(k, name)[0]
    except (ImportError, OSError):
        return None


def data_uri(path):
    with open(path, "rb") as f:
        mime = "image/jpeg" if path.lower().endswith((".jpg", ".jpeg")) else "image/png"
        return "data:%s;base64,%s" % (mime, base64.b64encode(f.read()).decode("ascii"))


def call(method, url, key, body=None):
    req = urllib.request.Request(url, method=method, headers={
        "Authorization": "Bearer " + key, "Content-Type": "application/json"})
    if body is not None:
        req.data = json.dumps(body).encode("utf8")
    try:
        with urllib.request.urlopen(req, timeout=120) as r:
            return json.loads(r.read().decode("utf8"))
    except urllib.error.HTTPError as e:
        raise RuntimeError("HTTP %d: %s" % (e.code, e.read().decode("utf8", "replace")[:300]))


def clean_alpha(img):
    """Hard, clean matte: drop specks, fill small holes, 1 px soft edge, colours pulled from the inside."""
    rgba = np.asarray(img.convert("RGBA")).astype(np.float32)
    h, w = rgba.shape[:2]
    fg = rgba[..., 3] > 128

    # Leftover background: light, colourless pixels the remover was unsure about (semi-transparent),
    # e.g. backdrop seen through gaps in the hair. Inked clothes keep full alpha, so they are safe.
    rgb0 = rgba[..., :3]
    mx, mn = rgb0.max(axis=2), rgb0.min(axis=2)
    pale = (mx > 150) & ((mx - mn) < 0.14 * np.maximum(mx, 1))
    # Kept conservative: white soles and laces also come back from the remover with alpha 220-254.
    # Patches it misses are erased by hand through CLEAN_FIX.
    bgish = pale & (rgba[..., 3] < 200)
    fg &= ~bgish

    # Pale blobs stuck to the outside of the outline (no ink between them and the backdrop).
    # Size-capped so a white garment with a gap in its outline is never eaten.
    stuck = ndimage.binary_propagation(~fg, mask=(pale & (rgba[..., 3] < 235)) | ~fg) & fg
    if stuck.any():
        lab, k = ndimage.label(stuck)
        sizes = ndimage.sum(stuck, lab, range(1, k + 1))
        tiny = [i + 1 for i, s in enumerate(sizes) if s < h * w * 0.0015]
        fg &= ~np.isin(lab, tiny)

    # Keep only sizeable pieces of the figure (props held away from the body survive, specks do not).
    labels, n = ndimage.label(fg)
    if n:
        sizes = ndimage.sum(fg, labels, range(1, n + 1))
        keep = np.zeros(n + 1, bool)
        keep[1:] = sizes >= max(200, sizes.max() * 0.004)
        fg = keep[labels]

    # Fill background islands that do not touch the border and are small (specks inside the figure);
    # large enclosed gaps (between arm and body, between legs) stay transparent.
    bg_labels, m = ndimage.label(~fg)
    if m:
        sizes = ndimage.sum(~fg, bg_labels, range(1, m + 1))
        border = set(np.unique(np.concatenate([bg_labels[0], bg_labels[-1], bg_labels[:, 0], bg_labels[:, -1]])))
        small = [i + 1 for i, s in enumerate(sizes) if s < h * w * 0.0012 and (i + 1) not in border]
        fg |= np.isin(bg_labels, small) & ~bgish

    fg = ndimage.binary_opening(fg, iterations=1)
    alpha = ndimage.gaussian_filter(fg.astype(np.float32), 0.7)
    alpha = np.clip((alpha - 0.15) / 0.7, 0, 1)

    # Colour decontamination: every pixel that is not solid takes the colour of the nearest solid pixel,
    # so no white/grey fringe from the old background is left around the outline.
    core = ndimage.binary_erosion(fg, iterations=2)
    if core.any():
        _, (iy, ix) = ndimage.distance_transform_edt(~core, return_indices=True)
        rgb = rgba[..., :3][iy, ix]
    else:
        rgb = rgba[..., :3]
    out = np.dstack([rgb, alpha * 255]).astype(np.uint8)
    return Image.fromarray(out, "RGBA")


# Hand fixes for backdrop the automatic cleanup cannot tell from white clothing: boxes (x0, y0, x1, y1)
# in final 640x1536 canvas pixels; only pale, colourless pixels inside a box are made transparent.
CLEAN_FIX = {
    "HanHan/han_han_02_streetwear.png": [(50, 380, 115, 480)],
    "TranHaoNam/hao_nam_03_biker.png": [(335, 30, 385, 62)],
}


def erase_pale(img, boxes):
    a = np.asarray(img).copy()
    for x0, y0, x1, y1 in boxes:
        part = a[y0:y1, x0:x1].astype(np.int32)
        mx, mn = part[..., :3].max(axis=2), part[..., :3].min(axis=2)
        pale = (mx > 140) & ((mx - mn) < 0.16 * np.maximum(mx, 1))
        pale = ndimage.binary_dilation(pale, iterations=1)
        a[y0:y1, x0:x1, 3][pale] = 0
    return Image.fromarray(a, "RGBA")


def fit(img, size, bottom):
    """Trims transparent edges and fits the subject: bottom-anchored (figure) or centred (thumbnail)."""
    bbox = img.getchannel("A").point(lambda a: 255 if a > 8 else 0).getbbox()
    if bbox:
        img = img.crop(bbox)
    if bottom:
        max_w, max_h = size[0] - 16, size[1] - BOTTOM_MARGIN - TOP_MARGIN
    else:
        max_w, max_h = size[0] - 16, size[1] - 16
    scale = min(max_w / img.width, max_h / img.height)
    img = img.resize((max(1, round(img.width * scale)), max(1, round(img.height * scale))), Image.LANCZOS)
    canvas = Image.new("RGBA", size, (0, 0, 0, 0))
    y = size[1] - BOTTOM_MARGIN - img.height if bottom else (size[1] - img.height) // 2
    canvas.paste(img, ((size[0] - img.width) // 2, y), img)
    return canvas


def finish(raw_bytes, rel, thumb):
    raw_path = os.path.join(OUT, "_raw", rel)
    os.makedirs(os.path.dirname(raw_path), exist_ok=True)
    with open(raw_path, "wb") as f:
        f.write(raw_bytes)
    process(raw_path, rel, thumb)


def process(raw_path, rel, thumb):
    img = clean_alpha(Image.open(raw_path))
    out = fit(img, THUMB if thumb else CANVAS, bottom=not thumb)
    key = rel.replace("\\", "/")
    if not thumb and key in CLEAN_FIX:
        out = erase_pale(out, CLEAN_FIX[key])
    out_path = os.path.join(OUT, rel)
    os.makedirs(os.path.dirname(out_path), exist_ok=True)
    out.save(out_path)
    return out_path


def generate(key, model, prompt, refs, aspect):
    body = {
        "ai_model": model,
        "prompt": prompt,
        "reference_image_urls": [data_uri(p) for p in refs],
        "aspect_ratio": aspect,
        "remove_background": True,
    }
    task = call("POST", API, key, body)["result"]
    print("  task " + task, flush=True)
    deadline = time.time() + 600
    while time.time() < deadline:
        time.sleep(6)
        t = call("GET", API + "/" + task, key)
        status = t.get("status")
        if status == "SUCCEEDED":
            urls = t.get("image_urls") or []
            if not urls:
                raise RuntimeError("no image_urls")
            print("  %s credits" % t.get("consumed_credits"), flush=True)
            return urllib.request.urlopen(urls[0], timeout=120).read()
        if status in ("FAILED", "CANCELED"):
            raise RuntimeError("%s: %s" % (status, t.get("task_error")))
    raise RuntimeError("timed out")


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--only", help="dau_bu, hao_nam, han_han or hat_tieu")
    ap.add_argument("--file", help="one output name, e.g. hao_nam_02_suit")
    ap.add_argument("--model", default="nano-banana-2")
    ap.add_argument("--force", action="store_true", help="regenerate files that already exist")
    ap.add_argument("--no-thumbs", action="store_true")
    ap.add_argument("--thumbs-only", action="store_true")
    ap.add_argument("--reclean", action="store_true", help="redo cleanup/fit from _raw without calling Meshy")
    args = ap.parse_args()
    if not os.path.isdir(TEX):
        sys.exit("Run from the Unity project root.")

    jobs = [j for j in JOBS
            if (not args.only or j[0] == args.only) and (not args.file or j[1].endswith("/" + args.file + ".png"))]

    if args.reclean:
        for _, rel, _, _ in jobs:
            for r, t in ((rel, False), (thumb_rel(rel), True)):
                raw = os.path.join(OUT, "_raw", r)
                if os.path.isfile(raw):
                    print("reclean " + process(raw, r, t))
        return

    key = os.environ.get("MESHY_API_KEY") or user_env("MESHY_API_KEY")
    if not key:
        sys.exit("Set MESHY_API_KEY in the environment first.")

    failed = []
    for group, rel, refs, prompt in jobs:
        out_path = os.path.join(OUT, rel)
        if not args.thumbs_only and (args.force or not os.path.isfile(out_path)):
            print(rel, flush=True)
            try:
                raw = generate(key, args.model, prompt + " " + STYLE.format(who=who(group)), refs, "9:16")
                finish(raw, rel, thumb=False)
                print("  saved " + out_path, flush=True)
            except Exception as e:  # keep going; report at the end
                print("  FAILED: %s" % e, flush=True)
                failed.append(rel)
                continue

        trel = thumb_rel(rel)
        if args.no_thumbs or not os.path.isfile(out_path):
            continue
        if args.force or not os.path.isfile(os.path.join(OUT, trel)):
            print(trel, flush=True)
            try:
                raw = generate(key, args.model, THUMB_PROMPT, [out_path], "1:1")
                finish(raw, trel, thumb=True)
                print("  saved " + os.path.join(OUT, trel), flush=True)
            except Exception as e:
                print("  FAILED: %s" % e, flush=True)
                failed.append(trel)
    print("done, %d failed%s" % (len(failed), (": " + ", ".join(failed)) if failed else ""))


if __name__ == "__main__":
    main()
