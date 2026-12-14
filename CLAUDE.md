# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

NTGH is a Unity match-3 RPG (story campaign + match-3 battles). `AGENTS.md` holds the project's contribution rules (written in Vietnamese). This file sums up what matters and adds architecture notes.

## Commands

Unity **6000.6.1f1** (must match `ProjectSettings/ProjectVersion.txt`). There is no CLI build script. Builds go through **File > Build Profiles**. The scene list is in `ProjectSettings/EditorBuildSettings.asset`.

```powershell
& $Unity -projectPath .                                   # open project
& $Unity -batchmode -projectPath . -runTests -testPlatform EditMode -testResults TestResults.xml -logFile TestRun.log
# PlayMode: -testPlatform PlayMode
# Single test/fixture: add -testFilter "GameRulesTests.Match_RemovesMatchedItems"
```

There are no test assemblies yet. New tests go in their own EditMode/PlayMode asmdef, with names like `GameRulesTests` / `Match_RemovesMatchedItems`. Game code compiles into the default `Assembly-CSharp`; there is no project asmdef. To check gameplay, run it by hand: press Play starting from `Assets/Project/Scenes/Intro.unity` (it loads `Main`). `Main/Main.unity` is the first scene in the build list.

## Architecture

**Boot flow:** `Intro` → `Main` (`MainController` plays the intro video, then `SOManager.LoadHome()`). `LoadHome` may first send the player to `StoryVideo` if the current level has an unwatched story video. Otherwise it loads `Home`. From Home, `SOManager.PlayCurrentLevel()` loads `StoryIntro` and then `Game` (`GameController`, about 1.4k lines, which holds the battle and match-3 logic).

**SS.UI framework (`Assets/Thirdparties/SS/UI`)** handles all scene and screen navigation. Call `SS.UI.Core.Init()` first. Then:
- `Core.Load<TController>(sceneName, mode, onSceneLoaded)` switches scenes. Legacy popups are additive scenes (`PopupReward`, `PopupYesNo`, `ShopWeapon`, …).
- `Core.Add<TController>(screenName, …)` opens a screen or popup prefab. Each one is referenced by `Assets/Resources/Screens/<Name>.asset`, and its prefab and controller live in `Assets/Project/Screens/<Name>/`. Controllers expose `const string ScreenResourceName`, and many implement `IKeyBack`.
- When creating or editing a scene, screen, or popup, read and follow the skill at `C:/Users/letua/.codex/skills/ntgh-ss-ui/SKILL.md` (required by AGENTS.md).

**SOManager** (`Assets/Project/Scenes/Scripts/SOManager.cs`) is a `DontDestroyOnLoad` singleton (`SOManager.instance`). It owns the ScriptableObject catalogs: `ArcsData` (ordered arcs → `LevelData`), weapon and outfit `ItemCatalogSO`, `TeammateCardDatabaseSO`, and `BoosterDatabaseSO`. It also tracks the current level index, which wraps modulo the total level count and is saved in `User.data.level`. It builds player and enemy `BattleLoadout`s and handles level advance (`AdvanceAfterWin`).

**Save data:** the static `User` class with `User.data : UserData` is serialized as JSON (Newtonsoft) into the PlayerPrefs key `USER_DATA` (`Assets/Thirdparties/UserData/UserData.cs`). `UserData` is a `partial` class split across feature files (`UserData_Core`, `_Hearts`, `_Home`, `_Settings`, `_Boosters`, `_Teammates`). Each file adds its own fields and `Ensure*Defaults()` helpers. A `RuntimeInitializeOnLoadMethod` bootstrap loads the data before any scene. Call `User.EnsureLoaded()` before reading data and `User.Save()` after changing it. Gold and hearts changes go out through `User.OnGoldChanged` and the related events. Legacy PlayerPrefs migration lives in `UserData_Core`. Add new persisted state as a new partial file with defaults instead of renaming existing JSON fields.

**Feature modules** under `Assets/Project/Scenes/Scripts/`:
- `Boosters/`: an abstract `BoosterBase` prefab with subclasses (Hammer, LineBlast, Shuffle, FreeSwap). Uses the `NTGH.Boosters` namespace.
- `Teammates/`: card database and loadout. Card data lives on `CharacterData` (the old `TeammateCardSO` was merged into it; a character has a card when its `m_id` is set). Uses the `NTGH.Teammates` namespace.
- `UI/`: shared views such as `NeonPopupBase` and currency/heart displays. Uses the `NTGH.UI` namespace.

**Content pipeline (arcs/levels/dialogue):** `LevelData` assets (Create > NTGH > Level Data) hold player and enemy `CharacterData`, rewards, an optional story video, and conversations triggered by start, HP threshold, or delay. Arcs are ordered in `Assets/Project/Scenes/Data/ArcsData.asset`; `docs/du-lieu-man-choi.md` gives the full authoring steps. Bulk authoring is also possible from a Google Sheet: `Tools/ArcSheet/ArcSheetExporter.gs` (Apps Script) exports arc JSON, and **NTGH > Arc > Import Arc from JSON** (`Assets/Project/Editor/ArcJsonImporterWindow.cs`) creates the assets.

**Localization:** `Localizes` (`Assets/Thirdparties/LocalizationTools`, ported from CoffeeMania) reads `Assets/Resources/MasterData/LocalizedData.json` (English default, Vietnamese, Chinese (Simplified), Thai, Indonesian). The source of truth is the Claude Sheet [NTGH Localization](https://claude.ai/artifact/4AiG3aP4W9VC9RkrgWGX1K): add or change text there, then sync it to the JSON. Use `Localizes.GetString(LocalizedKey.X)` / `LocalizedTMproText` instead of hard-coded UI text in new or edited screens; the first-run language comes from the device country (`DeviceCountry`), is saved in `User.data.user_language`, and can be changed in the Settings popup. See `docs/Localization/Localization.md`. Game data (dialogue, characters, video subtitles and clips, items) is translated through `LocalizedContent` tables keyed per asset: see `docs/Localization/Content.md`; display properties such as `CharacterData.DisplayName` are localized, so match and save with the source values (`SourceDisplayName`, `Character.Name`).

**FTUE:** read `docs/FTUE/FTUE.md` before touching the new-player flow: the Level 1 direct-to-battle entry, Home buttons hidden until their unlock level (squad after Lv2, house Lv3, outfit Lv4, weapon Lv5), forced return to Home after an unlock level, and the Home tutorial chain. Gates live in `TeammateFeatureGate` and `HomeFeatureGate`; save flags live in `UserData_TeammateOnboarding` and `UserData_HomeFeatures`. Update that doc whenever the flow changes.

**Art/design work:** for creating or editing images (card avatars, dialogue portraits, icons, UI concepts), delegate to the **Antigravity CLI** (`agy -p "<task>" --add-dir D:\NTGH`). Write the brief to `docs/ANTIGRAVITY_<NAME>_TASK.md` and always point it to the story archive `D:\NTGH` (chapter pages `Chap-*`, `Image/`, approved portraits in `Art_Vol05_DauBu*/Portraits`) and the plot summary files (e.g. `D:\NTGH\Vol05_QuaDen_TieuDienHo_Chap149_219.txt`). Keep `.meta` files when overwriting images and back up the old ones.

**Docs:** project docs live in `docs/`, one subfolder per topic (e.g. `docs/FTUE/`).

**Editor builders:** many UI prefabs and layouts are generated by menu commands in `Assets/Project/Editor/` (**NTGH > UI > …**, e.g. battle result popups, Debug screen, game HUD layout, settings popup, teammate system). If a prefab was generated by a builder, update the builder too so that re-running it doesn't wipe out your edits. **AllTool > ClearPlayerPrefs** resets the save.

Legacy match-3 assets are in `Assets/MathThreeGame/`. Third-party libraries include DOTween (`Assets/Demigiant`), GoogleMobileAds (`AdsController`), and a large number of FX and icon packs at the `Assets/` root.

## Conventions

- Match the surrounding C# style and use 4-space indents. Use PascalCase for types and methods, camelCase for locals, and an `m_` prefix for serialized fields. Each MonoBehaviour file name must match its class name.
- Never rename serialized fields unless you add `[FormerlySerializedAs]` or another way to keep the data.
- New UI text uses TextMeshPro. Cache component lookups. Kill DOTween tweens in `OnDestroy`/`OnDisable`.
- Keep `.meta` files in step with their assets. Don't commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, build outputs (`*.apk`, `build/`), or signing material (`user.keystore`, passwords).
- After each task, update the backlog at https://claude.ai/artifact/6Gho5acuvy33aBZroRNQpW (Claude Sheets, via the Claude Docs connector; see README). On sheet `Backlog`, add or update the feature's row: version (current `bundleVersion`, or `Chưa xếp` if not planned), status, area, commit hash (written as text with a leading `'`), date, and a note on how to test. When `bundleVersion` changes, add a row to sheet `Phiên bản`.
- After editing code, the reply must list every change by file and line: a clickable link per change (`[StoryController.cs:168-180](Assets/Project/Scenes/Story/StoryController.cs#L168-L180)`) with one short line on what changed there. Use the line numbers of the file after the edit.
- Versions are managed by branch: work for a release goes on `version/<x.y.z>` (current: `version/1.6.0`). Each version has a change log at `docs/ReleaseNotes/<x.y.z>.md`, including the short Google Play text (at most 500 characters per language); add player-visible changes there as they land.
- Commits are short imperative sentences (`Fix game layout`), one change each. PRs should describe the behavior change and how it was tested, with screenshots for UI changes.
