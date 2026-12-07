# Nhân vật đứng ở Home

Home hiển thị **một ảnh nguyên con** cho nhân vật đang đứng, kèm tween thở/lắc nhẹ neo ở chân. Hệ rig cắt phần (2D Animation bone, Sprite Library) đã bỏ.

## Ai đứng ở Home

`HomeHero.CurrentCard` quyết định:

1. Người chơi đã tự chọn (`home_hero_manual = true`) → thẻ `home_hero_card_id` nếu còn sở hữu và có trang phục; id rỗng là Đầu Bự.
2. Chưa tự chọn → `heroCard` của arc chứa màn hiện tại (`ArcsData.Arc.heroCard`, để trống = Đầu Bự). Nhân vật chính của arc hiện ra kể cả khi chưa sở hữu thẻ.
3. **Sang arc mới** thì lựa chọn thủ công bị bỏ, nên Home tự đổi sang nhân vật chính của arc mới. Người chơi vẫn chọn lại được.
4. Không có ai ở trên → thẻ nhân vật chính (`Card_DauBu`, `m_isMainHero = true`).

## Thẻ Đầu Bự

`Card_DauBu` (`tm_dau_bu`) là thẻ nhân vật chính:

- Có sẵn từ đầu game, cả với save cũ (`EnsureTeammateDefaults` thêm vào `unlocked_teammate_ids`, không cần qua onboarding).
- Không vào đội hình: màn Đội hình bỏ qua thẻ này, và nó không làm lệch luồng tự xếp thẻ mặc định.
- Hiện trong Bộ sưu tập; mở chi tiết để đặt Đầu Bự về Home.
- `m_outfits` trỏ tới 5 `OutfitData` cấp của Đầu Bự. Trang phục Đầu Bự vẫn chạy hệ cấp cũ (`outfit_rank`, `current_outfit_id`) và cộng máu trong trận.

## Chọn nhân vật ra Home

Màn **chi tiết thẻ** (`CardDetailScreen`) mở được từ mọi `TeammateCardView`: Đội hình, Bộ sưu tập, màn nhận thẻ. Ô "NHÂN VẬT Ở HOME" nằm đầu danh sách, chỉ có một nút:

| Trạng thái | Nút |
|---|---|
| Chưa sở hữu thẻ | CHƯA SỞ HỮU (khóa) |
| Sở hữu, chưa ở Home | ĐẶT RA HOME |
| Đang đứng ở Home | ĐÃ ĐẶT RA HOME (khóa) |

Không có nút "đổi về Đầu Bự": muốn về Đầu Bự thì mở thẻ Đầu Bự và bấm ĐẶT RA HOME. Mặc đồ không đổi nhân vật.

Ô này được dựng lúc chạy (`CardHomeHeroPanel.Create`) bằng cách nhân bản `BoxUnlock` và nút xác nhận của prefab, nên không cần sửa prefab.

### Tutorial
Lần đầu mở chi tiết một thẻ đã sở hữu, có trang phục và chưa ở Home: chữ vàng "MỚI!…" và nút nhấp nháy, tới khi bấm nút (`home_hero_tutorial_done`). Xem thêm `docs/FTUE/FTUE.md` mục 6.

## Mua trang phục

Nút **TRANG PHỤC** trên Home mở `HomeCustomizePopup`, tab trang phục bán **trang phục của nhân vật đang đứng ở Home** (`HomeHeroView.CurrentProgression`). Tiêu đề ghi tên nhân vật, ví dụ "TRANG PHỤC · TRẦN HẠO NAM".

- Đầu Bự: 5 bộ theo cấp, như trước (vàng hoặc quảng cáo, cộng máu).
- Nhân vật khác: bộ đầu tiên trong `m_outfits` là mặc định, có sẵn. Các bộ còn lại mua theo `m_unlockMethod` và `m_priceGold` của từng `OutfitData` (vàng, quảng cáo hoặc miễn phí), mua xong thì mặc luôn. Chỉ đổi hình, không cộng chỉ số.

## Dữ liệu

| Ở đâu | Trường | Ý nghĩa |
|---|---|---|
| `OutfitData` (`Assets/Project/Data/Outfits/`, mỗi nhân vật một thư mục con) | `m_outfitId`, `m_displayName`, `m_rankTitle`, `m_priceGold`, `m_unlockMethod`, `m_adsRequired`, `m_bonusHealth`, `m_homeSprite`, `m_previewSprite` | Một trang phục. `m_homeSprite` là ảnh nguyên con, `m_previewSprite` là icon chỉ có quần áo. **Không đổi `m_outfitId`** sau khi phát hành. Dòng phụ trong shop là `m_rankTitle` (thêm "+HP" khi có cộng máu). |
| `CharacterData` (phần thẻ đồng đội) | `m_outfits[]` | Kéo các `OutfitData` của nhân vật vào; mục đầu là mặc định. Trống = thẻ không ra Home được. |
| | `m_isMainHero` | Chỉ bật cho `DauBu` (`Character/DauBu/DauBu.asset`). |
| `ArcsData.Arc` | `heroCard` | Nhân vật chính của arc. |
| `HomeHeroView` (Home scene) | `m_outfits` | Danh sách trang phục Đầu Bự theo cấp (cùng 5 asset với `DauBu.asset`). |
| Save (`Home/UserData_HomeHero.cs`) | `home_hero_manual`, `home_hero_card_id`, `home_hero_arc_index`, `home_hero_outfits` (cardId → outfitId đang mặc), `home_hero_tutorial_done` | Trang phục đã mua của mọi nhân vật nằm chung trong `unlocked_outfit_ids` (`UserData_Home`). |

Thêm trang phục cho một nhân vật: tạo `OutfitData` (Create > NTGH > Outfit Data), gán ảnh và icon, rồi kéo vào `m_outfits` của thẻ.

## Ảnh

- Quy cách: PNG nền trong suốt, 640 × 1536, nguyên con, chân sát mép dưới; icon 256 × 256 trong `<Thư mục>/thumbs/<tên>_thumb.png`.
- Tạo ảnh: `python -P Tools/HomeHeroArt/meshy_generate.py` (Meshy Image-to-Image, key lấy từ biến môi trường `MESHY_API_KEY`; `--only`, `--file`, `--force`, `--thumbs-only`, `--reclean`). Script tự làm sạch alpha (lấp lỗ nhỏ, bỏ mảnh vụn, bỏ mảng nền sáng còn sót, viền cứng, khử màu nền lem) rồi đặt lên canvas. Bước tự động cố ý thận trọng để không ăn vào đồ trắng (đế giày, dây giày, áo trắng). Mảng nền nào còn sót thì thêm một khung `(x0, y0, x1, y1)` theo toạ độ ảnh 640 × 1536 vào `CLEAN_FIX` trong script, rồi chạy `--reclean` (không tốn credit). Brief gốc (Antigravity): `docs/ANTIGRAVITY_HOME_HERO_OUTFITS_TASK.md`.
- Import: `python -P Tools/HomeHeroArt/import_home_hero_art.py` (thêm `--dry-run` để xem trước). Script chép ảnh vào `Assets/Project/Textures/HomeHeroes/`, tạo `.meta` (Sprite, không mipmap, **ASTC 6x6** trên Android/iOS, GUID cố định theo tên file), gán ảnh cho `OutfitData` của Đầu Bự và shop, tạo `OutfitData` cho nhân vật khác (lần sau chỉ cập nhật ảnh, giữ giá đã chỉnh trong Unity) và điền `m_outfits` của thẻ. Thêm nhân vật mới: thêm dòng vào bảng `CARD_ART` trong script.
- Dung lượng: khoảng 0,45 MB mỗi ảnh khi nén ASTC 6x6, so với khoảng 3,2 MB mỗi bộ đồ của rig cũ (để không nén).

## Kiểm tra

1. Save mới: Bộ sưu tập có thẻ Đầu Bự, đã sở hữu; màn Đội hình không có thẻ Đầu Bự.
2. Home Đầu Bự: TRANG PHỤC bán 5 bộ Đầu Bự, mặc bộ nào Home đổi bộ đó.
3. Chi tiết thẻ Trần Hạo Nam (đã sở hữu) → ĐẶT RA HOME → nút thành ĐÃ ĐẶT RA HOME, bấm không được → về Home: Hạo Nam đứng ở Home.
4. Bấm TRANG PHỤC: tiêu đề "TRANG PHỤC · TRẦN HẠO NAM", bộ Thường Ngày đang mặc, 4 bộ có giá; mua một bộ → trừ vàng, Home đổi hình; thiếu vàng thì báo.
5. Chi tiết thẻ Đầu Bự → ĐẶT RA HOME → Home về Đầu Bự với bộ cấp đang mặc.
6. Đặt `heroCard` cho arc 2 rồi nhảy sang màn đầu arc 2 (Debug screen): Home hiện nhân vật của arc 2 dù trước đó đã chọn người khác.
