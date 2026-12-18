# -*- coding: utf-8 -*-
"""
Export live Google Sheet (1pmCkKezDFQ56PJN6PwLM2lf39SJFN2K6IZ-Cd3wl0Vo)
via gsheets.exe -> Tools/ArcSheet/Arc_DauBu_LiveExport.json
matching the exact schema of Tools/ArcSheet/ArcSheetExporter.gs + ArcJsonImporterWindow.cs.
"""
import json
import os
import subprocess

GSHEETS = r"C:\Users\letua\.gemini\antigravity\plugin_bin\gsheets\gsheets.exe"
SPREADSHEET_ID = "1pmCkKezDFQ56PJN6PwLM2lf39SJFN2K6IZ-Cd3wl0Vo"
OUT_JSON = os.path.abspath(os.path.join(os.path.dirname(__file__), "Arc_DauBu_LiveExport.json"))

VALID_TRIGGERS = {"Start", "PlayerHealth", "EnemyHealth", "End", "TimeAfterFirstClick", "Victory"}


def read_range(rng):
    res = subprocess.run(
        [GSHEETS, "readonly", "read", SPREADSHEET_ID, rng, "--json"],
        capture_output=True, text=True, encoding="utf-8", check=True
    )
    return json.loads(res.stdout)


def s(v):
    return "" if v is None else str(v).strip()


def to_int(v, fallback=0):
    try:
        return int(float(s(v).replace(",", ".")))
    except Exception:
        return fallback


def to_float(v, fallback=0.0):
    try:
        return float(s(v).replace(",", "."))
    except Exception:
        return fallback


def to_bool(v):
    if isinstance(v, bool):
        return v
    return s(v).lower() in ("true", "1", "yes", "x")


def clamp01(n):
    return round(max(0.0, min(1.0, n)), 4)


def split_list(v):
    raw = s(v)
    if not raw:
        return []
    out = []
    for part in raw.replace(";", ",").replace("|", ",").split(","):
        p = part.strip()
        if p:
            out.append(p)
    return out


def find_header(row, name_lower):
    for i, cell in enumerate(row):
        if s(cell).lower() == name_lower:
            return i
    return -1


def cell(row, idx):
    return row[idx] if 0 <= idx < len(row) else ""


def map_char_to_card(char_by_id, raw_id):
    if not raw_id:
        return raw_id
    c = char_by_id.get(raw_id)
    if c and c.get("rewardCardId"):
        return c["rewardCardId"]
    return raw_id


def main():
    arc_rows = read_range("ArcInfo!A1:B20")
    cat_rows = read_range("Catalog_Images!A1:E200")
    char_rows = read_range("Characters!A1:AK200")
    level_rows = read_range("Levels!A1:R50")
    dlg_rows = read_range("Dialogues!A1:T500")

    arc_info = {}
    for r in arc_rows[1:]:
        k = s(cell(r, 0))
        if k:
            arc_info[k] = s(cell(r, 1))

    image_catalog = []
    for r in cat_rows[1:]:
        iid = s(cell(r, 0))
        if not iid:
            continue
        image_catalog.append({
            "imageId": iid,
            "driveFileId": s(cell(r, 2)),
            "fileExt": "png",
            "imageBase64": ""
        })

    characters = []
    char_by_id = {}
    ch_hdr = char_rows[0] if char_rows else []
    linked_idx = find_header(ch_hdr, "linkedcardid")
    atk_int_idx = find_header(ch_hdr, "attackinterval")
    card_id_idx = find_header(ch_hdr, "cardid")
    card_display_name_idx = find_header(ch_hdr, "carddisplayname")
    card_role_idx = find_header(ch_hdr, "cardrole")
    card_type_idx = find_header(ch_hdr, "cardtype")
    card_eff_idx = find_header(ch_hdr, "cardeffectvalue")
    card_eff_max_idx = find_header(ch_hdr, "cardeffectvaluemax")
    card_heal_int_idx = find_header(ch_hdr, "cardhealintervalseconds")
    card_def_idx = find_header(ch_hdr, "carddefense")
    card_unlock_src_idx = find_header(ch_hdr, "cardunlocksource")
    card_unlock_mth_idx = find_header(ch_hdr, "cardunlockmethod")
    card_price_idx = find_header(ch_hdr, "cardpricegold")
    card_ads_idx = find_header(ch_hdr, "cardadsrequired")
    card_def_unlock_idx = find_header(ch_hdr, "cardunlockedbydefault")
    card_main_hero_idx = find_header(ch_hdr, "cardismainhero")
    card_unlock_with_idx = find_header(ch_hdr, "cardunlockwithids")
    card_title_idx = find_header(ch_hdr, "cardtitle")
    card_faction_idx = find_header(ch_hdr, "cardfaction")
    card_desc_idx = find_header(ch_hdr, "carddescription")
    card_detail_idx = find_header(ch_hdr, "carddetail")
    card_skill_detail_idx = find_header(ch_hdr, "cardskilldetail")
    bang_hoi_idx = find_header(ch_hdr, "banghoi")
    chuc_vu_idx = find_header(ch_hdr, "chucvu")

    for r in char_rows[1:]:
        cid = s(cell(r, 0))
        if not cid or cid in char_by_id:
            continue
        c_obj = {
            "characterId": cid,
            "name": s(cell(r, 1)) or cid,
            "imageId": s(cell(r, 2)),
            "health": to_int(cell(r, 4), 100),
            "attack": to_int(cell(r, 5), 5),
            "defence": to_int(cell(r, 6), 5),
            "isPlayer": to_bool(cell(r, 7)),
            "equippedWeaponId": s(cell(r, 8)),
            "equippedOutfitId": s(cell(r, 9)),
            "rewardCardId": s(cell(r, 10)),
            "linkedCardId": s(cell(r, linked_idx)) if linked_idx >= 0 else "",
            "hasAttackInterval": atk_int_idx >= 0,
            "attackInterval": max(0.0, to_float(cell(r, atk_int_idx), 0.0)) if atk_int_idx >= 0 else 0.0,
            "hasCardFields": card_id_idx >= 0,
            "cardId": s(cell(r, card_id_idx)) if card_id_idx >= 0 else "",
            "cardDisplayName": s(cell(r, card_display_name_idx)) if card_display_name_idx >= 0 else "",
            "cardRole": s(cell(r, card_role_idx)) if card_role_idx >= 0 else "",
            "cardType": s(cell(r, card_type_idx)) if card_type_idx >= 0 else "",
            "cardEffectValue": to_int(cell(r, card_eff_idx), 0) if card_eff_idx >= 0 else 0,
            "cardEffectValueMax": to_int(cell(r, card_eff_max_idx), 0) if card_eff_max_idx >= 0 else 0,
            "cardHealIntervalSeconds": to_float(cell(r, card_heal_int_idx), 5.0) if card_heal_int_idx >= 0 else 5.0,
            "cardDefense": to_int(cell(r, card_def_idx), 0) if card_def_idx >= 0 else 0,
            "cardUnlockSource": s(cell(r, card_unlock_src_idx)) if card_unlock_src_idx >= 0 else "",
            "cardUnlockMethod": s(cell(r, card_unlock_mth_idx)) if card_unlock_mth_idx >= 0 else "",
            "cardPriceGold": to_int(cell(r, card_price_idx), 300) if card_price_idx >= 0 else 300,
            "cardAdsRequired": to_int(cell(r, card_ads_idx), 1) if card_ads_idx >= 0 else 1,
            "cardUnlockedByDefault": to_bool(cell(r, card_def_unlock_idx)) if card_def_unlock_idx >= 0 else False,
            "cardIsMainHero": to_bool(cell(r, card_main_hero_idx)) if card_main_hero_idx >= 0 else False,
            "cardUnlockWithIds": split_list(cell(r, card_unlock_with_idx)) if card_unlock_with_idx >= 0 else [],
            "cardTitle": s(cell(r, card_title_idx)) if card_title_idx >= 0 else "",
            "cardFaction": s(cell(r, card_faction_idx)) if card_faction_idx >= 0 else "",
            "cardDescription": s(cell(r, card_desc_idx)) if card_desc_idx >= 0 else "",
            "cardDetail": s(cell(r, card_detail_idx)) if card_detail_idx >= 0 else "",
            "cardSkillDetail": s(cell(r, card_skill_detail_idx)) if card_skill_detail_idx >= 0 else "",
            "hasBangHoiChucVu": (bang_hoi_idx >= 0 or chuc_vu_idx >= 0),
            "bangHoi": s(cell(r, bang_hoi_idx)) if bang_hoi_idx >= 0 else "",
            "chucVu": s(cell(r, chuc_vu_idx)) if chuc_vu_idx >= 0 else "",
        }
        characters.append(c_obj)
        char_by_id[cid] = c_obj

    for c_obj in characters:
        c_obj["linkedCardId"] = map_char_to_card(char_by_id, c_obj["linkedCardId"]) or c_obj["rewardCardId"]

    lv_hdr = level_rows[0] if level_rows else []
    locked_idx = find_header(lv_hdr, "lockedcardids")
    enemy_cards_idx = find_header(lv_hdr, "enemycardids")
    stage_bg_idx = find_header(lv_hdr, "stagebackground")
    stage_ground_idx = find_header(lv_hdr, "stagegroundy")
    levels = []
    level_by_id = {}
    default_player_fallback = arc_info.get("defaultPlayerId", "DauBu")

    for r in level_rows[1:]:
        lid = s(cell(r, 0))
        if not lid or lid in level_by_id:
            continue
        lv_obj = {
            "levelId": lid,
            "levelOrder": to_int(cell(r, 1), len(levels) + 1),
            "displayName": s(cell(r, 2)),
            "defaultPlayerId": s(cell(r, 3)) or default_player_fallback,
            "enemyId": s(cell(r, 4)),
            "finalStandEnemyHealth": clamp01(to_float(cell(r, 5), 0.0)),
            "itemRewardId": s(cell(r, 6)),
            "videoClipName": s(cell(r, 7)),
            "textJsonName": s(cell(r, 8)),
            "lockedCardIds": [map_char_to_card(char_by_id, x) for x in split_list(cell(r, locked_idx))] if locked_idx >= 0 else [],
            "hasEnemyCardIds": enemy_cards_idx >= 0,
            "enemyCardIds": [map_char_to_card(char_by_id, x) for x in split_list(cell(r, enemy_cards_idx))] if enemy_cards_idx >= 0 else [],
            "stageBackground": s(cell(r, stage_bg_idx)) if stage_bg_idx >= 0 else "",
            "stageGroundY": clamp01(to_float(cell(r, stage_ground_idx), 0.15)) if stage_ground_idx >= 0 else 0.15,
            "conversations": []
        }
        levels.append(lv_obj)
        level_by_id[lid] = lv_obj

    levels.sort(key=lambda x: x["levelOrder"])

    dlg_hdr = dlg_rows[0] if dlg_rows else []
    has_preview = len(dlg_hdr) > 8 and s(dlg_hdr[8]).lower() == "imagepreview"
    col_off = 1 if has_preview else 0
    video_idx = find_header(dlg_hdr, "videoclipname")
    enlarge_idx = find_header(dlg_hdr, "enlargeimage")

    group_map = {}
    total_lines = 0
    for idx, r in enumerate(dlg_rows[1:], start=2):
        lid = s(cell(r, 0))
        gid = s(cell(r, 1))
        trig = s(cell(r, 2))
        hthr = to_float(cell(r, 3), 0.0)
        delay = to_float(cell(r, 4), 0.0)
        lorder = to_int(cell(r, 5), 0)
        is_pl = to_bool(cell(r, 6))
        iid = s(cell(r, 7))
        speaker = s(cell(r, 8 + col_off))
        content = s(cell(r, 9 + col_off))
        c1 = s(cell(r, 10 + col_off))
        c2 = s(cell(r, 11 + col_off))
        c3 = s(cell(r, 12 + col_off))
        dp = s(cell(r, 14 + col_off))
        en = s(cell(r, 15 + col_off))
        lvid = s(cell(r, video_idx)) if video_idx >= 0 else ""
        enlarge = to_bool(cell(r, enlarge_idx)) if enlarge_idx >= 0 else False

        if not lid and not content and not iid and not lvid:
            continue
        target_lv = level_by_id.get(lid)
        if not target_lv:
            continue
        if dp:
            target_lv["defaultPlayerId"] = dp
        if en:
            target_lv["enemyId"] = en
        if not gid:
            gid = f"G_ROW_{idx}"
        if trig not in VALID_TRIGGERS:
            trig = "Start"

        gkey = f"{lid}||{gid}"
        conv = group_map.get(gkey)
        if not conv:
            conv = {
                "groupId": gid,
                "trigger": trig,
                "healthThreshold": clamp01(hthr) if trig in ("PlayerHealth", "EnemyHealth") else 0,
                "delaySeconds": max(0.0, delay) if trig == "TimeAfterFirstClick" else 0,
                "lines": []
            }
            group_map[gkey] = conv
            target_lv["conversations"].append(conv)

        rcards = [map_char_to_card(char_by_id, rc) for rc in (c1, c2, c3) if rc]
        conv["lines"].append({
            "lineOrder": lorder if lorder > 0 else len(conv["lines"]) + 1,
            "isPlayer": is_pl,
            "imageId": iid,
            "speaker": speaker,
            "content": content,
            "videoClipName": lvid,
            "enlargeImage": enlarge,
            "rewardCardIds": rcards
        })
        total_lines += 1

    for lv in levels:
        for conv in lv["conversations"]:
            conv["lines"].sort(key=lambda x: x["lineOrder"])

    payload = {
        "schemaVersion": to_int(arc_info.get("schemaVersion"), 1),
        "arcId": arc_info.get("arcId") or "DauBu",
        "arcName": arc_info.get("arcName") or "Đầu Bự — Cái giá của tình nghĩa",
        "outputFolder": arc_info.get("outputFolder") or "Assets/Project/Scenes/Data/DauBu",
        "arcsDataPath": arc_info.get("arcsDataPath") or "Assets/Project/Scenes/Data/ArcsData.asset",
        "defaultPlayerId": default_player_fallback,
        "imageCatalog": image_catalog,
        "characters": characters,
        "levels": levels
    }

    with open(OUT_JSON, "w", encoding="utf-8", newline="\n") as f:
        json.dump(payload, f, ensure_ascii=False, indent=2)

    print(f"Exported {OUT_JSON}: levels={len(levels)}, characters={len(characters)}, lines={total_lines}, images={len(image_catalog)}")


if __name__ == "__main__":
    main()
