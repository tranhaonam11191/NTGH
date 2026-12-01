# Handoff Specification cho Claude Opus 5 — Triển khai `KichBan.txt` (Lv1–Lv6), Blender Cutscenes & Inline Story Video

> **Người bàn giao**: Gemini 4 Neon (đã chuẩn bị sẵn bộ ảnh nhân vật & bối cảnh theo `Vol05_QuaDen_TieuDienHo_Chap149_219.txt`, tài liệu nền và skill `ntgh-story-pipeline`).
> **Phạm vi thực hiện**: Theo `KichBan.txt` — **tạm dừng ở Level 6** (`//note: tạm thời dừng ở lv6`).

---

## 1. Tài liệu & Skill cần đọc trước khi bắt đầu

1. **Skill mới (Pipeline tổng thể)**: [SKILL.md](file:///C:/Users/letua/.agents/skills/ntgh-story-pipeline/SKILL.md) (`ntgh-story-pipeline`)
2. **Skill UI bắt buộc (SS Framework)**: [SKILL.md](file:///C:/Users/letua/.codex/skills/ntgh-ss-ui/SKILL.md) (`ntgh-ss-ui`)
3. **Hướng dẫn Google Sheet & SO**: [NTGH_GoogleSheet_And_SO_Guide.md](file:///D:/Projects_UNITY/NTGH2/ntgh/Docs/NTGH_GoogleSheet_And_SO_Guide.md)
4. **Quy tắc màn chơi & trigger**: [du-lieu-man-choi.md](file:///D:/Projects_UNITY/NTGH2/ntgh/Docs/du-lieu-man-choi.md)
5. **Kịch bản mục tiêu**: [KichBan.txt](file:///D:/Projects_UNITY/NTGH2/ntgh/KichBan.txt)
6. **Nguồn truyện tham khảo**: [Vol05_QuaDen_TieuDienHo_Chap149_219.txt](file:///D:/Projects_UNITY/NTGH2/ntgh/Vol05_QuaDen_TieuDienHo_Chap149_219.txt)
7. **Mẫu Blender Intro**: [build_ntgh_intro.py](file:///D:/Projects_UNITY/NTGH2/ntgh/BlenderIntro/build_ntgh_intro.py) & `BlenderIntro/Full_Intro_Master/NTGH_Full_Intro_Clean_Lite.mp4`
8. **Mẫu phát VideoPlayer + RawImage trong NTGH**: [StoryVideoController.cs](file:///D:/Projects_UNITY/NTGH2/ntgh/Assets/Project/Scenes/StoryVideo/StoryVideoController.cs)

---

## 2. Bộ hình ảnh (Art Pack) do Gemini 4 Neon chọn lọc & tạo mới

Tất cả ảnh mới được đặt tại: **`ArtReferences/KichBan_Vol05_ArtPack/`**

### 2.1. Ảnh nhân vật mới tạo (cần copy vào `Assets/Project/Textures/LevelTextures/` & upload lên Drive `NTGH_Images`)
| File | Nhân vật | Mục đích sử dụng |
|---|---|---|
| `ArtReferences/KichBan_Vol05_ArtPack/Characters/tuong_chay_l01.png` | **Tường Chảy** (Hòa Hưng Hòa) | Portrait thoại + Enemy avatar cho **Lv1** & **Lv2** *(lưu ý tách nền trắng sang alpha PNG nếu cần)* |
| `ArtReferences/KichBan_Vol05_ArtPack/Characters/qua_den_silhouette.png` | **Quạ Đen (Silhouette)** | Dùng cho thoại **Lv2 trước khi Quạ Đen xưng tên** (`Note: Quạ Đen trước khi xưng tên, cần giữ dạng silhouette`) |
| `ArtReferences/KichBan_Vol05_ArtPack/Characters/han_han_l03_bar.png` | **Hân Hân** (trẻ trung / hộp đêm) | Portrait thoại **Lv3–Lv5** & avatar thẻ **Hân Hân** |

### 2.2. Ảnh nhân vật chọn lọc tái sử dụng từ `Assets/Project/Textures/LevelTextures/` (đã có sẵn trên Drive `NTGH_Images`)
| Nhân vật | `imageId` chọn lọc | Dùng ở Level |
|---|---|---|
| **Đầu Bự** | `dau_bu_l01_giao_bao`, `dau_bu_l02_cuu_anh`, `dau_bu_l03_vong_loai` | Lv1, Lv3, Lv4, Lv5, Lv6 |
| **A Dũng** | `a_dung_l01_giao_bao` (Lv1), `a_dung_l02_dong_anh` (Lv2–Lv3), `a_dung_l04_hop_bao` (Lv4–Lv5) | Lv1, Lv2, Lv3, Lv4, Lv5 |
| **Quạ Đen (lộ diện)** | `qua_den_dac_y` | Lv2 (từ câu xưng tên "Quạ Đen Đông Anh"), Lv5 cuối game, Lv6 |
| **Trần Hạo Nam** | `hao_nam_binh_tinh` | Lv3 (cảnh gặp + mở thẻ), Lv6 |
| **A Phúc** | `a_phuc_l02_bi_thuong` | Lv4 |
| **A Lạc** | `a_lac_l02_canh_cua` | Lv4 (Enemy) |
| **Đại Thiên Nhị** | `dai_thien_nhi_binh_thuong` (mở thẻ/nói chuyện), `dai_thien_nhi_cang_thang` (khi vào trận/mất máu) | Lv5 |
| **Tiếu Diện Hổ** | `tieu_dien_ho_dac_y` | Lv6 (Hắc Hổ Quyền Quán + thẻ support cho Quạ Đen) |

### 2.3. Bối cảnh dọc 9:16 mới tạo cho 3 đoạn phim Blender (720×1600)
| File | Cảnh phim trong `KichBan.txt` | Nội dung dàn dựng Blender |
|---|---|---|
| `ArtReferences/KichBan_Vol05_ArtPack/Backgrounds/bg_lv2_alley_surround.png` | **Lv2 — Cảnh phim** (`Cutscene_Lv2_Surround.mp4`, ~5s) | Hẻm đêm Hồng Kông: bóng đen đám đàn em Đông Anh + `qua_den_silhouette.png` + A Dũng từ hai bên từ từ tiến vào bao vây Tường Chảy ở giữa, camera dolly-in chậm + ánh neon nhấp nháy. |
| `ArtReferences/KichBan_Vol05_ArtPack/Backgrounds/bg_lv3_daubu_meets_thn.png` | **Lv3 — Cảnh phim** (`Cutscene_Lv3_MeetTHN.mp4`, ~5s) | Góc phố đêm mưa nhẹ: Đầu Bự đứng một bên, bóng Trần Hạo Nam bước tới dưới ánh đèn đường vàng, 2 nhân vật đối mặt nhau trong im lặng rồi fade sang thoại. |
| `ArtReferences/KichBan_Vol05_ArtPack/Backgrounds/bg_lv6_hacho_gym.png` | **Lv6 — Cảnh phim** (`Cutscene_Lv6_HacHoGym.mp4`, ~6s) | Hắc Hổ Quyền Quán: ánh đèn rọi gắt trên võ đài, Trần Hạo Nam & Đầu Bự tiến vào đối mặt Tiếu Diện Hổ & Quạ Đen (có thể thêm đoạn chuyển cảnh ngắn Đầu Bự cúi đầu xin theo Hạo Nam -> Level Up Hồng Côn). |

---

## 3. Checklist triển khai chi tiết cho Claude Opus 5

### Task 1 — Bổ sung `VideoClip` vào Conversation & `RawImage` phát video vào Screen `Story`
1. **`Assets/Project/Scripts/StoryConversation.cs`**:
   - Thêm trường `public VideoClip videoClip;` (cần `using UnityEngine.Video;`) vào `ConversationData`.
   - Cập nhật `HasDialogueContent` để trả `true` khi `videoClip != null` (không bị skip dòng chỉ có video!).
2. **`Assets/Project/Scenes/Story/Story.prefab` & `StoryController.cs`**:
   - Tuân thủ skill `ntgh-ss-ui`.
   - Thêm panel overlay chứa `RawImage` + `VideoPlayer` (và nút Skip/Tap tùy chọn) vào `Story.prefab`.
   - Trong `StoryController.cs`:
     - Khi gặp `ConversationData` có `videoClip != null`: phát video trên `RawImage` bằng runtime `RenderTexture` (tương tự `StoryVideoController.cs`), chờ phát hết hoặc user tap skip.
     - Nếu cùng dòng có thêm `content`: sau khi video xong thì hiện hộp thoại; nếu chỉ có `videoClip`: chuyển thẳng sang dòng tiếp theo (`TryShowPendingRewardsAndContinue()`).
     - Nhớ release `RenderTexture` và stop `VideoPlayer` trong `OnDisable()` / `OnDestroy()`.
3. **`Tools/ArcSheet/ArcSheetExporter.gs` & `Assets/Project/Editor/ArcJsonImporterWindow.cs`**:
   - Bổ sung cột `videoClipName` vào tab `Dialogues` của Google Sheet (và export/import vào `ConversationData.videoClip`).
   - Hỗ trợ tự tạo mới `CharacterData` nếu `characterId` chưa có asset (ví dụ `TuongChay.asset`, `QuaDen.asset`).

### Task 2 — Dựng 3 đoạn phim cắt cảnh ngắn bằng Blender 5.2.3 LTS
- Lưu script & `.blend` tại `BlenderIntro/KichBan_Cutscenes/`.
- Render 3 file MP4 **clean** (720×1600, 30fps, H.264 Lite, 4–6 giây/clip, không cháy chữ cứng):
  1. `Assets/Project/Videos/Cutscenes/Cutscene_Lv2_Surround.mp4`
  2. `Assets/Project/Videos/Cutscenes/Cutscene_Lv3_MeetTHN.mp4`
  3. `Assets/Project/Videos/Cutscenes/Cutscene_Lv6_HacHoGym.mp4`
- Kiểm tra frame đầu/giữa/cuối để đảm bảo không vỡ alpha, không méo tỉ lệ.

### Task 3 — Cập nhật Google Sheet (`1pmCkKezDFQ56PJN6PwLM2lf39SJFN2K6IZ-Cd3wl0Vo`) theo `KichBan.txt` (Lv1–Lv6) & Import lại Unity SO
- **Upload 3 ảnh nhân vật mới** (`tuong_chay_l01.png`, `qua_den_silhouette.png`, `han_han_l03_bar.png`) vào folder Drive `NTGH_Images` (`1_vYd9c7z3Yqw0ZfSNIKaV_rJC7g3t4-c`), cập nhật `Catalog_Images`.
- **Tạo/cập nhật `CharacterData` & `TeammateCardSO` còn thiếu**:
  - `CharacterData` cần có cho 6 level:
    - Lv1: Player = `DauBu`, Enemy = `TuongChay` *(tạo mới)*
    - Lv2: Player = `ADung` *(hoặc Đầu Bự chứng kiến — kịch bản ghi "A Dũng sẽ tay đôi với mày" → Player = `ADung`, Enemy = `TuongChay`)*
    - Lv3: Màn hội thoại/nhẹ hoặc đụng độ theo kịch bản (`=> Mở thẻ Hân Hân`, `=> Mở thẻ Trần Hạo Nam`)
    - Lv4: Player = `DauBu`, Enemy = `ALac`
    - Lv5: Player = `DaiThienNhi` *(hoặc `DauBu`)*, Enemy = `ADung` (`=> Mở thẻ Đại Thiên Nhị`)
    - Lv6 (Hard): Player = `DauBu` *(hoặc `TranHaoNam`)*, Enemy = `QuaDen` *(tạo lại `QuaDen.asset` kèm `equippedTeammates` gồm thẻ support **`Tiếu Diện Hổ`** và **`A Dũng`** theo line 127: `note: Quạ Đen, có thẻ support Tiếu Diện Hổ và A Dũng`!)*
  - `TeammateCardSO` cần kiểm tra/tạo mới nếu chưa có trong `Assets/Project/Data/Teammates/Cards/`:
    - `Card_HanHan` (mở ở Lv3)
    - `Card_TranHaoNam` (đã có — mở ở Lv3)
    - `Card_DaiThienNhi` (mở ở Lv5)
    - `Card_TieuDienHo` (support cho Quạ Đen ở Lv6)
    - `Card_ADung` (đã có — support cho Quạ Đen ở Lv6)
- **Điền đầy đủ 6 Level vào Google Sheet (`Levels` + `Characters` + `Dialogues`)**:
  - Mốc "enemy mất máu lần đầu" → `trigger = EnemyHealth`, `healthThreshold = 0.99`.
  - Mốc "player mất máu lần đầu" → `trigger = PlayerHealth`, `healthThreshold = 0.99`.
  - Mốc "Cuối game / Cuối lv" → `trigger = Victory`.
  - Gắn `videoClipName` tương ứng vào các dòng cảnh phim ở Lv2, Lv3, Lv6.
  - Gắn `qua_den_silhouette` cho các dòng Quạ Đen ở Lv2 trước câu *"Sau này đi theo tao, làm đàn em của Quạ Đen Đông Anh"*, rồi chuyển sang `qua_den_dac_y` ở câu xưng tên!
- **Export JSON từ Google Sheet → Import ngược lại Unity** bằng `ArcJsonImporterWindow.cs` → kiểm tra compile 0 lỗi & kiểm tra tất cả tham chiếu `LevelData`, `CharacterData`, `VideoClip`, `Sprite`, `TeammateCardSO`, `ArcsData`.
