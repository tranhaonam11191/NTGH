"""Import full-body Home art from the Antigravity staging folder into Unity and wire it up.

Usage (from the repo root, Unity may stay open):
    python -I Tools/HomeHeroArt/import_home_hero_art.py [--src D:/NTGH/HomeHeroArt] [--dry-run]

- Copies each PNG listed in ART to Assets/Project/Textures/HomeHeroes/<Folder>/.
- Writes a .meta (single sprite, no mipmaps, ASTC 6x6 on Android/iOS) only when none exists,
  with a GUID derived from the path, so re-running keeps references stable.
- Đầu Bự: sets m_homeSprite / m_previewSprite on his OutfitData assets and the shop catalog preview.
- Other characters: one OutfitData asset per outfit in Assets/Project/Data/Outfits/<Folder>/ (created once;
  later runs only refresh the sprites, so prices tuned in Unity are kept), listed in the character's m_outfits (CharacterData)
  (first entry = default outfit, free with the card).
Missing source files are skipped; their references are left untouched.
"""
import argparse
import hashlib
import os
import re
import shutil
import sys

DEST = "Assets/Project/Textures/HomeHeroes"
OUTFITS = "Assets/Project/Data/Outfits"
# Teammate cards live on CharacterData (the old TeammateCardSO assets were merged into it).
CARDS = "Assets/Project/Scenes/Data/Character/DauBu"

# Đầu Bự: source file -> OutfitData asset.
CATALOG = "Assets/Project/Data/ItemCatalogs/ItemCatalog_Outfit.asset"

# Đầu Bự: source file -> (OutfitData asset, ItemCatalog_Outfit entry id). The thumbnail becomes both previews.
DAU_BU = [
    ("DauBu/dau_bu_lv1_tucuu.png", "OutfitData_Outfit_01_TuCuu.asset", "outfit_lv1_tucuu"),
    ("DauBu/dau_bu_lv2_hongcon.png", "OutfitData_Outfit_02_HongCon.asset", "outfit_lv2_hongcon"),
    ("DauBu/dau_bu_lv3_songhoa.png", "OutfitData_Outfit_03_SongHoaHongCon.asset", "outfit_lv3_songhoa"),
    ("DauBu/dau_bu_lv4_nhilo.png", "OutfitData_Outfit_04_NhiLoNguyenSoai.asset", "outfit_lv4_nhilo"),
    ("DauBu/dau_bu_lv5_longdau.png", "OutfitData_Outfit_05_LongDau.asset", "outfit_lv5_longdau"),
]

# Card asset -> (character name shown under each outfit, [(outfit id, display name, file, gold price)]).
# The first outfit is the default one (free). Outfit ids go into saves: never rename. Prices are placeholders.
CARD_ART = {
    "TranHaoNam.asset": ("Trần Hạo Nam", [
        ("hao_nam_default", "Thường Ngày", "TranHaoNam/hao_nam_default.png", 0),
        ("hao_nam_street", "Sơ Mi Hoa", "TranHaoNam/hao_nam_01_street.png", 1000),
        ("hao_nam_suit", "Vest Đen", "TranHaoNam/hao_nam_02_suit.png", 2000),
        ("hao_nam_biker", "Biker", "TranHaoNam/hao_nam_03_biker.png", 3500),
        ("hao_nam_trenchcoat", "Măng Tô", "TranHaoNam/hao_nam_04_trenchcoat.png", 5000),
    ]),
    "HanHan.asset": ("Hân Hân", [
        ("han_han_default", "Thường Ngày", "HanHan/han_han_default.png", 0),
        ("han_han_nightclub", "Đầm Đỏ", "HanHan/han_han_01_nightclub.png", 1500),
        ("han_han_streetwear", "Streetwear", "HanHan/han_han_02_streetwear.png", 3000),
        ("han_han_leather", "Đầm Da", "HanHan/han_han_03_leather.png", 5000),
    ]),
    "HatTieu.asset": ("Hạt Tiêu", [
        ("hat_tieu_default", "Thường Ngày", "HatTieu/hat_tieu_default.png", 0),
        ("hat_tieu_biker", "Biker", "HatTieu/hat_tieu_01_biker.png", 1500),
        ("hat_tieu_party", "Dạ Tiệc", "HatTieu/hat_tieu_02_party.png", 3000),
        ("hat_tieu_sporty", "Năng Động", "HatTieu/hat_tieu_03_sporty.png", 5000),
    ]),
}


def thumb_rel(rel):
    folder, name = rel.rsplit("/", 1)
    return folder + "/thumbs/" + name[:-4] + "_thumb.png"

META = """fileFormatVersion: 2
guid: {guid}
TextureImporter:
  internalIDToNameTable: []
  externalObjects: {{}}
  serializedVersion: 13
  mipmaps:
    mipMapMode: 0
    enableMipMap: 0
    sRGBTexture: 1
    linearTexture: 0
    fadeOut: 0
    borderMipMap: 0
    mipMapsPreserveCoverage: 0
    alphaTestReferenceValue: 0.5
    mipMapFadeDistanceStart: 1
    mipMapFadeDistanceEnd: 3
  bumpmap:
    convertToNormalMap: 0
    externalNormalMap: 0
    heightScale: 0.25
    normalMapFilter: 0
    flipGreenChannel: 0
  isReadable: 0
  streamingMipmaps: 0
  streamingMipmapsPriority: 0
  vTOnly: 0
  ignoreMipmapLimit: 0
  grayScaleToAlpha: 0
  generateCubemap: 6
  cubemapConvolution: 0
  seamlessCubemap: 0
  textureFormat: 1
  maxTextureSize: 2048
  textureSettings:
    serializedVersion: 2
    filterMode: 1
    aniso: 1
    mipBias: 0
    wrapU: 1
    wrapV: 1
    wrapW: 1
  nPOTScale: 0
  lightmap: 0
  compressionQuality: 50
  spriteMode: 1
  spriteExtrude: 1
  spriteMeshType: 0
  alignment: 7
  spritePivot: {{x: 0.5, y: 0}}
  spritePixelsToUnits: 100
  spriteBorder: {{x: 0, y: 0, z: 0, w: 0}}
  spriteGenerateFallbackPhysicsShape: 0
  alphaUsage: 1
  alphaIsTransparency: 1
  spriteTessellationMethod: 0
  spriteTessellationDetail: -1
  spriteGeometrySubdivision: -1
  textureType: 8
  textureShape: 1
  singleChannelComponent: 0
  flipbookRows: 1
  flipbookColumns: 1
  maxTextureSizeSet: 0
  compressionQualitySet: 0
  textureFormatSet: 0
  ignorePngGamma: 0
  applyGammaDecoding: 0
  swizzle: 50462976
  cookieLightType: 0
  platformSettings:
{platforms}
  spriteSheet:
    serializedVersion: 2
    sprites: []
    outline: []
    customData:
    physicsShape: []
    bones: []
    spriteID: {sprite_id}
    internalID: 0
    vertices: []
    indices:
    edges: []
    weights: []
    secondaryTextures: []
    spriteCustomMetadata:
      entries: []
    nameFileIdTable: {{}}
  mipmapLimitGroupName:
  pSDRemoveMatte: 0
  userData:
  assetBundleName:
  assetBundleVariant:
"""

PLATFORM = """  - serializedVersion: 4
    buildTarget: {target}
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: {fmt}
    textureCompression: 1
    compressionQuality: 50
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: {over}
    ignorePlatformSupport: 0
    androidETC2FallbackOverride: 0
    forceMaximumCompressionQuality_BC6H_BC7: 0"""

ASTC_6X6 = 50


def stable_guid(rel):
    return hashlib.md5(("ntgh-homehero/" + rel).encode("utf8")).hexdigest()


def sprite_ref(guid):
    return "{fileID: 21300000, guid: %s, type: 3}" % guid


def write_meta(meta_path, guid):
    platforms = "\n".join([
        PLATFORM.format(target="DefaultTexturePlatform", fmt=-1, over=0),
        PLATFORM.format(target="Standalone", fmt=-1, over=0),
        PLATFORM.format(target="Android", fmt=ASTC_6X6, over=1),
        PLATFORM.format(target="iOS", fmt=ASTC_6X6, over=1),
    ])
    text = META.format(guid=guid, platforms=platforms, sprite_id=guid[::-1])
    with open(meta_path, "w", encoding="utf8", newline="\n") as f:
        f.write(text)


def import_png(src_root, rel, dry):
    """Copies one PNG and returns its GUID, or None when the source is missing."""
    src = os.path.join(src_root, rel)
    if not os.path.isfile(src):
        print("  skip (missing): " + rel)
        return None
    dst = os.path.join(DEST, rel).replace("\\", "/")
    meta = dst + ".meta"
    guid = None
    if os.path.isfile(meta):
        m = re.search(r"^guid: (\w+)", open(meta, encoding="utf8").read(), re.M)
        guid = m.group(1) if m else None
    if guid is None:
        guid = stable_guid(rel)
    print("  %s -> %s (%s)" % (rel, dst, guid))
    if not dry:
        ensure_folder(os.path.dirname(dst))
        shutil.copyfile(src, dst)
        if not os.path.isfile(meta):
            write_meta(meta, guid)
    return guid


def ensure_folder(path):
    """Creates the folder and its folder .meta files up to Assets/."""
    parts = path.replace("\\", "/").split("/")
    for i in range(2, len(parts) + 1):
        folder = "/".join(parts[:i])
        if not os.path.isdir(folder):
            os.makedirs(folder)
        meta = folder + ".meta"
        if not os.path.isfile(meta):
            with open(meta, "w", encoding="utf8", newline="\n") as f:
                f.write("fileFormatVersion: 2\nguid: %s\nfolderAsset: yes\nDefaultImporter:\n"
                        "  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n"
                        % stable_guid("folder/" + folder))


def set_field(text, field, value_block, after_field):
    """Replaces `  field: ...` (with any list items under it) or inserts it after `after_field`."""
    pattern = re.compile(r"^  %s:.*\n(?:  - .*\n(?:    .*\n)*)*" % field, re.M)
    if pattern.search(text):
        return pattern.sub(lambda _: value_block, text, count=1)
    anchor = re.compile(r"^  %s:.*\n" % after_field, re.M)
    m = anchor.search(text)
    if not m:
        raise ValueError("anchor %s not found" % after_field)
    return text[:m.end()] + value_block + text[m.end():]


def patch(path, edits, dry):
    with open(path, encoding="utf8") as f:
        text = f.read()
    for field, block, after in edits:
        text = set_field(text, field, block, after)
    if not dry:
        with open(path, "w", encoding="utf8", newline="\n") as f:
            f.write(text)
    print("  patched " + path)


def yaml_str(s):
    return '"' + s.encode("unicode_escape").decode("ascii").replace('"', '\\"') + '"'


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--src", default="D:/NTGH/HomeHeroArt")
    ap.add_argument("--dry-run", action="store_true")
    args = ap.parse_args()
    if not os.path.isdir("Assets"):
        sys.exit("Run from the Unity project root.")

    print("Dau Bu outfits:")
    for rel, asset, catalog_id in DAU_BU:
        guid = import_png(args.src, rel, args.dry_run)
        tguid = import_png(args.src, thumb_rel(rel), args.dry_run)
        edits = []
        if guid:
            edits.append(("m_homeSprite", "  m_homeSprite: %s\n" % sprite_ref(guid), "m_bonusDefence"))
        if tguid:
            edits.append(("m_previewSprite", "  m_previewSprite: %s\n" % sprite_ref(tguid), "m_bonusDefence"))
            patch_catalog_preview(catalog_id, tguid, args.dry_run)
        if edits:
            patch(os.path.join(OUTFITS, asset), edits, args.dry_run)

    for asset, (character, outfits) in CARD_ART.items():
        print(asset + ":")
        refs = []
        for outfit_id, name, rel, price in outfits:
            g = import_png(args.src, rel, args.dry_run)
            t = import_png(args.src, thumb_rel(rel), args.dry_run)
            if g:
                folder = os.path.join(OUTFITS, rel.split("/", 1)[0]).replace("\\", "/")
                refs.append(ensure_outfit_asset(folder, outfit_id, name, character, price, g, t, args.dry_run))
        if refs:
            path = os.path.join(CARDS, asset)
            with open(path, encoding="utf8") as f:
                text = f.read()
            for old in ("m_homeSprite", "m_homeThumbnail", "m_homeOutfits"):
                text = remove_field(text, old)
            text = set_field(text, "m_isMainHero", "  m_isMainHero: 0\n", "m_avatar")
            text = set_field(text, "m_outfits",
                             "  m_outfits:\n" + "".join("  - {fileID: 11400000, guid: %s, type: 2}\n" % r for r in refs),
                             "m_isMainHero")
            if not args.dry_run:
                with open(path, "w", encoding="utf8", newline="\n") as f:
                    f.write(text)
            print("  patched " + path)


OUTFIT_SCRIPT_GUID = "629708ba56b37c34c872f190a889d769"  # OutfitData.cs

OUTFIT_ASSET = """%YAML 1.1
%TAG !u! tag:unity3d.com,2011:
--- !u!114 &11400000
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {{fileID: 0}}
  m_PrefabInstance: {{fileID: 0}}
  m_PrefabAsset: {{fileID: 0}}
  m_GameObject: {{fileID: 0}}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {{fileID: 11500000, guid: {script}, type: 3}}
  m_Name: {name}
  m_EditorClassIdentifier: Assembly-CSharp::OutfitData
  m_outfitId: {outfit_id}
  m_displayName: {display}
  m_rankTitle: {rank}
  m_priceGold: {price}
  m_unlockMethod: {method}
  m_adsRequired: 1
  m_bonusHealth: 0
  m_bonusDefence: 0
  m_homeSprite: {home}
  m_previewSprite: {preview}
"""

ASSET_META = """fileFormatVersion: 2
guid: {guid}
NativeFormatImporter:
  externalObjects: {{}}
  mainObjectFileID: 11400000
  userData:
  assetBundleName:
  assetBundleVariant:
"""


def ensure_outfit_asset(folder, outfit_id, display, character, price, home_guid, thumb_guid, dry):
    """Creates OutfitData_<id>.asset once (Free when price is 0, else Gold); later runs refresh its sprites only.
    Returns the asset GUID."""
    name = "OutfitData_" + outfit_id
    path = folder + "/" + name + ".asset"
    meta = path + ".meta"
    if os.path.isfile(meta):
        guid = re.search(r"^guid: (\w+)", open(meta, encoding="utf8").read(), re.M).group(1)
    else:
        guid = stable_guid("outfit/" + outfit_id)
    preview = sprite_ref(thumb_guid) if thumb_guid else "{fileID: 0}"
    if os.path.isfile(path):
        patch(path, [("m_homeSprite", "  m_homeSprite: %s\n" % sprite_ref(home_guid), "m_bonusDefence"),
                     ("m_previewSprite", "  m_previewSprite: %s\n" % preview, "m_homeSprite")], dry)
        return guid
    print("  create %s (%s)" % (path, guid))
    if not dry:
        ensure_folder(folder)
        with open(path, "w", encoding="utf8", newline="\n") as f:
            f.write(OUTFIT_ASSET.format(script=OUTFIT_SCRIPT_GUID, name=name, outfit_id=outfit_id,
                                        display=yaml_str(display), rank=yaml_str(character), price=price,
                                        method=0 if price <= 0 else 1, home=sprite_ref(home_guid), preview=preview))
        with open(meta, "w", encoding="utf8", newline="\n") as f:
            f.write(ASSET_META.format(guid=guid))
    return guid


def remove_field(text, field):
    """Drops `  field: ...` and any list items under it."""
    return re.sub(r"^  %s:.*\n(?:  - .*\n(?:    .*\n)*)*" % field, "", text, count=1, flags=re.M)


def patch_catalog_preview(entry_id, guid, dry):
    """Points one ItemCatalog_Outfit entry's m_previewSprite at the thumbnail."""
    with open(CATALOG, encoding="utf8") as f:
        text = f.read()
    entry = re.compile(r"(^  - m_id: %s\n(?:    .*\n)*?    m_previewSprite: ).*$" % re.escape(entry_id), re.M)
    text, n = entry.subn(lambda m: m.group(1) + sprite_ref(guid), text, count=1)
    if n != 1:
        raise ValueError("catalog entry %s not found" % entry_id)
    if not dry:
        with open(CATALOG, "w", encoding="utf8", newline="\n") as f:
            f.write(text)
    print("  patched %s (%s)" % (CATALOG, entry_id))


if __name__ == "__main__":
    main()
