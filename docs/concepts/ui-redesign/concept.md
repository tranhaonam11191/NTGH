# NTGH — Concept Thiết Kế UI FINAL ("A Tinh Chỉnh" · Triad Tactile × HK 90s Neon Lightbox)

> **Trạng thái tài liệu:** **BẢN FINAL (Đã chốt 2026-12-04)** — áp dụng thống nhất trên toàn bộ mockup `01`–`09`, prototype tương tác `index.html` và bảng cắt sprite Unity uGUI (canvas dọc chuẩn **`720 × 1600`**). Toàn bộ sản phẩm chỉ nằm trong `docs/concepts/ui-redesign/`, chưa sửa đổi mã nguồn hay prefab Unity.

---

## 0. Các Quyết Định Đã Chốt (FINAL — 2026-12-04)

| # | Hạng mục | Quyết định FINAL đã chốt |
| :-: | :--- | :--- |
| **1** | **Font chữ** | Dùng thống nhất **họ Noto Sans** (có sẵn `Assets/Project/Font/NotoSans/NotoSans-Bold.ttf` kèm bản `JP / KR / Arabic` làm fallback đa ngôn ngữ). Tiêu đề & nút CTA dùng **Noto Sans Black / ExtraBold** (hoặc Condensed / TMP Bold-Dilate); nội dung & chỉ số dùng **Noto Sans Bold**. |
| **2** | **Màn Home** | Nút tính năng xếp **2 cột 3 + 3 ở nửa trên**, **CHỈ ICON, KHÔNG NHÃN CHỮ**, ô nút `124 × 124 px` (chuẩn `120–128 px` trên canvas `720`), icon lớn **`~75–80%`** ô nút (`94 × 94 px`), dùng chung 1 khung đồng giả cổ + màu nhấn riêng trên từng icon; giữ nguyên chấm đỏ thông báo. **`CHƠI`** cố định chính giữa đáy màn; **`NHÀ CỬA`** là nút icon vuông không chữ (`120 × 120 px`) đặt bên trái đáy. |
| **3** | **Dải tên màn trên `CHƠI`** | **Giữ nguyên** dải băng tên màn chơi (ví dụ `MÀN 5 · THẬP NHỊ ĐÊ HỒNG HƯNG`) gắn ngay phía trên nút `CHƠI`. |
| **4** | **Góc trang trí popup & thẻ lớn** | **Tái dùng trực tiếp** bộ 4 sprite góc rồng của màn Battle: `Assets/Project/Textures/UI/Battle/dragon_corner_{tl,tr,bl,br}.png` (`108 × 155 px`) cho mọi popup và khung thẻ lớn (không tạo sprite góc rồng mới). |
| **5** | **Biển tiêu đề Neon Lightbox** | **Giữ 3 màu theo ngữ cảnh:** **Ngọc `#2EE6B8`** (mặc định: Vũ khí, Trang phục, Đội hình, Bộ sưu tập, Cài đặt) · **Hổ phách `#F5A623`** (Chiến thắng, Không đủ tiền) · **Đỏ `#EB423D`** (Mua tim, Thất bại). |
| **6** | **Thứ tự triển khai Unity** | **Đợt 1:** Thẻ đồng đội + Bộ sưu tập + Đội hình (`TeammateSquadPopup`).<br>**Đợt 2:** UI Kit 9-slice (`Common/`) + Màn Home + `ItemSelectPopup` & 5 Popup hệ thống. |

---

## 1. Định Hướng Thiết Kế ("A Tinh Chỉnh")

Giữ trọn chất liệu vật lý mạnh mẽ của **Phương án A (Triad Tactile)** — nền sơn mài tối `#141A21`, viền đồng giả cổ `#D6A856`, đỏ chu sa `#B81D24` cho CTA và 4 góc rồng đồng tái dùng trực tiếp từ màn Battle (`board_frame_7x5.png`, `dragon_corner_*.png`, `bar_frame.png`) — đồng thời kết hợp hai điểm nhận diện nhanh của **Phương án B (Neon Street)**:

1. **Màu nhấn riêng chỉ đặt trên icon tính năng:** Toàn bộ nút tính năng ngoài Home dùng **chung một khung đồng giả cổ sơn mài**, chỉ phần biểu tượng lớn bên trong mang mã màu riêng để người chơi nhận diện tức thì mà không cần nhãn chữ.
2. **Biển hiệu hộp đèn Neon Hồng Kông trên đỉnh popup:** Tiêu đề popup thiết kế như hộp đèn kính tối viền neon gắn trên giá đỡ đồng giả cổ, mang đậm không khí phố đêm Vượng Giác / Đồng La Loan thập niên 90 và truyện gốc *Người Trong Giang Hồ* (`D:\NTGH`).

### Những điểm tuân thủ đúng logic thật của dự án
| Hạng mục | Quy chuẩn thực tế đã áp dụng |
| :--- | :--- |
| **Nền Home & căn nhà nâng cấp** | Dựng trực tiếp trên mặt tiền căn nhà thật của Đầu Bự (`Street.png` + `Wall/Door/Awning` 3 cấp `Dilapidated → Patched → Renovated`) theo đúng tọa độ anchor trong `Home.unity`. |
| **Tạo hình Đầu Bự** | Dùng đúng tạo hình thật (`OutfitPreview_Lv1_TuCuu.png`): đầu húi cua sát, mặt vuông, cơ bắp, áo thun xám, quần jean xanh đậm, giày vải đen. |
| **Không vẽ tính năng game không có** | Loại bỏ hoàn toàn: tab `CẬN CHIẾN / ĐẶC BIỆT`, thanh EXP / rank `TỨ CỬU` / khung avatar trên HUD Home, nút `VÀO TRẬN` trong Đội hình, nút `CHƠI LẠI` trong Cài đặt, 3 sao trên popup Thắng, nhãn điều kiện mở màn, độ hiếm (rarity) trên thẻ. |
| **Tiền tệ & vũ khí** | Tiền tệ dùng **icon tờ tiền giấy / đô xanh-vàng** (không dùng đồng xu); vũ khí chỉ là **vũ khí cận chiến đường phố** (`Ống Tuýp Sắt`, `Kiếm Nhật`, `Mã Loan`, `Dao Phay Đồng La Loan`). |
| **Ẩn/hiện theo FTUE** | Nút chưa mở khóa **ẩn hẳn** (không vẽ ổ khóa). Dù chỉ có nút `Cài đặt` + `CHƠI` (`02_home_new_player.png`) hay đủ toàn bộ nút (`01_home_full.png`), `CHƠI` vẫn neo cố định chính giữa đáy màn hình. |

---

## 2. Bảng Màu & Typography (FINAL)

### 2.1. Bảng Màu Cốt Lõi
| Nhóm | Tên màu | Mã Hex | Vai trò sử dụng |
| :--- | :--- | :--- | :--- |
| **Chất liệu nền** | Lacquer Charcoal | `#141A21` (sâu `#0B0F14`, sáng `#1C242E`) | Lòng popup, nền nút phụ, khay chứa nội dung |
| **Viền kim loại** | Brushed Antique Bronze | `#D6A856` (sáng `#F7E4A6`, tối `#5C3F14`) | Viền 9-slice, khung icon Home, khung thẻ, núm kéo |
| **Hành động chính** | Triad Crimson | `#B81D24` (sáng `#E6323B`, bóng `#6E0D12`) | Nút CTA (`CHƠI`, `CHƠI LẠI`), nút đóng `X`, nút gỡ `−`, chấm đỏ, tiêu đề Mua tim / Thất bại |
| **Xác nhận / Neon** | HK Neon Jade | `#2EE6B8` (nút `#15A37E`, sâu `#0A4D3D`) | Viền neon tiêu đề mặc định, nút chọn vật phẩm (chỉ icon `✓` lớn) / `+ THÊM` / `TIẾP TỤC`, nhãn `FULL`, `RA TRẬN` |
| **Tiền / Mua sắm** | Warm Amber | `#F5A623` (sáng `#FFE082`, bóng `#6B3C04`) | Nút mua bằng tiền (`500`, `NẠP ĐẦY`), số tiền HUD, tiêu đề Chiến thắng / Không đủ tiền |
| **Xem quảng cáo** | Royal Neon Violet | `#8A42F5` (sáng `#E3C7FF`, bóng `#321070`) | Preset riêng cho mọi nút Xem QC (`XEM QC (0/2)`, `XEM QC +1 TIM`, `XEM QC +500`, `XEM QC x2`) |
| **Trung tính / Khóa** | Lacquer Slate | `#3A4654` (tối `#171E26`, viền `#8D7444`) | Nút `ĐANG DÙNG`, `GỠ`, `VỀ HOME`, `ĐÓNG` |

### 2.2. Màu Hệ Thẻ Đồng Đội (3 Hệ Thật)
| Hệ (`m_cardType`) | Mã màu chính | Màu nền tối | Biểu tượng góc | Chỉ số đại diện |
| :--- | :--- | :--- | :--- | :--- |
| **Tấn công (`0`)** | `#EB423D` (Đỏ chu sa) | `#4A0D10` | Kiếm / Đao | `+X Công` |
| **Phòng thủ (`1`)** | `#33B8F5` (Xanh lam thép) | `#0A2842` | Khiên | `-X ST` (giảm X sát thương địch) |
| **Hồi máu (`2`)** | `#2EE68A` (Xanh lá ngọc) | `#0A3822` | Chữ thập y tế | `Hồi X–Y HP` |

### 2.3. Màu Nhấn Riêng Trên 7 Icon Tính Năng (Home — Không Chữ)
Khung nút giữ nguyên 1 mẫu đồng giả cổ duy nhất (`ui_feature_frame_bronze.png`); chỉ phần biểu tượng lớn bên trong (`~76%` ô nút) mang màu riêng:
- **Cài đặt (`settings`):** `#F0CE78` (Vàng đồng sáng — bánh răng)
- **Sự kiện (`event`):** `#FF5B4D` (Đỏ cam rực — lịch + ngọn lửa · hỗ trợ chấm đỏ)
- **Bộ sưu tập (`collection`):** `#38BDF8` (Xanh lam biển — 3 lá bài xòe quạt · hỗ trợ chấm đỏ)
- **Đội hình (`squad`):** `#2EE6B8` (Xanh ngọc neon — nhóm 3 anh em)
- **Trang phục (`outfit`):** `#E46BFF` (Tím hồng neon — áo khoác/áo thun)
- **Vũ khí (`weapon`):** `#FF7A3D` (Cam lửa cận chiến — song đao bắt chéo)
- **Nhà cửa (`house`):** `#F5B942` + mũi tên nâng cấp `#2EE6B8` (mặt tiền cửa cuốn + mũi tên lên)

### 2.4. Hệ Thống Font Chính Thức (FINAL — Họ Noto Sans Đa Ngôn Ngữ)
| Vị trí sử dụng | Font chính thức | Nguồn / Asset Unity | Ghi chú dựng TMP & đa ngôn ngữ |
| :--- | :--- | :--- | :--- |
| **Tiêu đề popup, nút CTA (`CHƠI`), tên thẻ lớn, số HUD lớn** | **`Noto Sans Black` / `ExtraBold`** (hoặc `Noto Sans Condensed ExtraBold` nếu cần gọn ngang cho ngôn ngữ dài) | Nạp thêm `NotoSans-Black.ttf` / `NotoSans-ExtraBold.ttf` (SIL OFL 1.1) từ Google Fonts, **hoặc** dùng trực tiếp `NotoSans-Bold SDF.asset` kèm `Face Dilate +0.08..0.12` + `FontStyle.Bold` | Chữ in hoa, đậm, rõ nét tiếng Việt có dấu (`ĐỘI HÌNH`, `BỘ SƯU TẬP`, `CHIẾN THẮNG!`), không chạm viền. |
| **Nội dung mô tả, tên thẻ vừa/nhỏ, chỉ số, dòng phụ, nhãn pill** | **`Noto Sans Bold`** (`700`) | Có sẵn tại `Assets/Project/Font/NotoSans/NotoSans-Bold.ttf` và `NotoSans-Bold SDF.asset` | Dùng trực tiếp font sẵn có của dự án. |
| **Fallback đa ngôn ngữ (Nhật / Hàn / Ả Rập)** | **`NotoSansJP-Bold`**, **`NotoSansKR-Bold`**, **`NotoSansArabic-Bold`** | Có sẵn trong `Assets/Project/Font/NotoSans/` (`* SDF.asset`) | Đã khai báo làm TMP Fallback Font List để giữ đồng bộ hình thái chữ khi bản địa hóa. |

---

## 3. Quy Tắc Thiết Kế Từng Màn Hình

### 3.1. Màn Home (`01_home_full.png` & `02_home_new_player.png`)
- **Bối cảnh trung tâm:** Chừa trống hoàn toàn hành lang giữa (`x = 142..578`, rộng `436 px`) cho Đầu Bự và mặt tiền cửa cuốn của căn nhà nâng cấp (`Wall / Door / Awning`).
- **HUD trên (`y = 30..106`):** Gồm đúng 2 pill đồng–sơn mài cân xứng:
  - Trái: **Tim `5/5`** + chữ **`FULL`** màu ngọc khi đầy (hoặc đồng hồ hồi khi `< 5`) + nút **`+`** xanh ngọc (vùng chạm mở rộng `≥ 88 px`).
  - Phải: **Icon tờ tiền giấy** + số **`2,100`** + nút **`+`** hổ phách.
  - Không có avatar người chơi, không thanh EXP, không cấp bậc.
- **2 cột nút tính năng 3 + 3 ở nửa trên (`y = 142..550`, `left/right = 18px`):**
  - Cột trái: `Cài đặt` → `Sự kiện` (có chấm đỏ) → `Bộ sưu tập` (có chấm đỏ).
  - Cột phải: `Đội hình` → `Trang phục` → `Vũ khí`.
  - **Chỉ có icon, không có nhãn chữ.** Ô nút kích thước **`124 × 124 px`** trên canvas `720` (vượt chuẩn vùng chạm tối thiểu `88 px`), icon bên trong **`94 × 94 px`** (~**76%** ô nút), khung đồng chung + màu nhấn riêng của icon.
- **Cụm đáy (`bottom = 40px`):**
  - **Nút `CHƠI` cố định chính giữa đáy màn hình theo chiều ngang** (`width = 392px`, `height = 112px`, `x = 164..556`, neo `center-bottom`), giữ nguyên tọa độ ở cả trạng thái người mới (`02_home_new_player.png`) lẫn đủ nút (`01_home_full.png`).
  - **Dải tên màn chơi** (`MÀN 5 · THẬP NHỊ ĐÊ HỒNG HƯNG` / `MÀN 2 · CÔNG ĐẠO CỦA QUẠ ĐEN`) gắn căn giữa ngay phía trên nút `CHƠI`.
  - Khi đủ nút (`01_home_full.png`, nhà cấp `Patched`): nút **`NHÀ CỬA`** là **nút icon vuông không chữ** (`120 × 120 px`, icon `92 × 92 px` ~**77%**) đặt tại `left = 20px, bottom = 0` (cách `CHƠI` `24 px`, không làm lệch tâm `CHƠI`).
  - Khi người chơi mới (`02_home_new_player.png`, nhà cấp `Dilapidated`): ẩn hoàn toàn các nút chưa mở khóa kể cả `NHÀ CỬA`; chỉ còn HUD trên, nút icon `Cài đặt` ở góc trên trái và cụm `CHƠI` + dải tên màn ở chính giữa đáy.

### 3.2. Popup Chọn Vật Phẩm (`03_item_select_weapon.png` — `ItemSelectPopup`)
- Dùng chung cho **Vũ khí / Trang phục / Nhà cửa**, **không có tab lọc phân loại**, căn giữa theo chiều dọc, dùng biển tiêu đề **Ngọc** và **4 góc rồng Battle (`dragon_corner_*.png`)**.
- Thanh trên thân popup gồm mô tả ngắn + pill số tiền hiện có (`2,100`).
- Lưới 2 cột thoáng, mỗi ô vật phẩm có: ảnh cận chiến/vật phẩm, tên, dòng phụ (`subtitle`), badge chỉ số (`+X CÔNG` / `+X HP`) và nút hành động theo đúng 4 trạng thái thật:
  1. **Đang dùng:** Viền đồng–ngọc phát sáng + nhãn góc `ĐANG DÙNG` + nút xám `✓ ĐANG DÙNG`.
  2. **Đã mở khóa (chưa dùng):** Viền đồng trầm + nút **Ngọc chỉ có icon dấu tích `✓` lớn ở giữa** (không nhãn chữ).
  3. **Mua bằng tiền:** Nút **Hổ phách** kèm icon tờ tiền + giá (`500`).
  4. **Mở bằng xem QC:** Nút **Tím Xem QC** (`btn_ad_violet`) kèm icon video + tiến độ (`XEM QC (0/2)`).

### 3.3. Popup Đội Hình (`04_squad_popup.png` — `TeammateSquadPopup`)
- Biển tiêu đề **Ngọc** `ĐỘI HÌNH`, **4 góc rồng Battle**, đóng duy nhất bằng nút `X` góc trên phải (không có nút `VÀO TRẬN`).
- **Khay trên `ĐANG RA TRẬN (3/4)`:** 4 ô **Thẻ vừa (`142 × 204 px`)** kèm tổng chỉ số cộng thêm của đội (`+2 CÔNG · -3 ST · HỒI 1-3`). Ô có thẻ gắn nút gỡ đỏ `−` góc trên phải; ô trống viền đồng nét đứt + dấu `+ TRỐNG`.
- **Thanh lọc hệ (dữ liệu thật):** `TẤT CẢ` / `TẤN CÔNG` / `PHÒNG THỦ` / `HỒI MÁU`.
- **Lưới 3 cột bên dưới:** Mỗi thẻ kèm pill chỉ số nhỏ (`+2 CÔNG`, `-3 ST`, `Hồi 1–3 HP`) và đúng 1 trong 3 nút: xám **`GỠ`** (khi đang ra trận, thẻ giữ nhãn `RA TRẬN` + viền sáng), ngọc **`+ THÊM`** (đã có chưa ra trận), hoặc hổ phách **icon tiền + giá** (chưa sở hữu).

### 3.4. Bộ Sưu Tập & Màn Chi Tiết Thẻ (`05_collection.png`, `06_card_detail.png`)
- **Bộ sưu tập (`05_collection.png`):** Biển tiêu đề **Ngọc** `BỘ SƯU TẬP`, **4 góc rồng Battle**, bộ đếm `ĐÃ CÓ: 6 / 9`, lưới 3 cột **Ô nhỏ (`184 × 268 px`)**. Thẻ chưa có hiển thị bóng đen nhân vật + dấu `?` đồng + tên `???`.
- **Màn chi tiết thẻ (`06_card_detail.png`):** Căn giữa theo chiều dọc cả cụm `[Nhãn phe] + [Thẻ lớn 454 × 664 px gắn 4 góc rồng Battle] + [Khung kỹ năng & tiểu sử]`. Chạm thẻ trong `index.html` để lật xem mặt sau.

### 3.5. Bộ 5 Popup Hệ Thống (`07_system_popups.png`) — 100% Logic Thật & 3 Màu Tiêu Đề Theo Ngữ Cảnh
Tất cả 5 popup đều dùng chung khung 9-slice `ui_panel_lacquer_bronze.png` + **4 góc rồng Battle `dragon_corner_*.png`**:
- **Cài đặt (`SettingsPopup` — tiêu đề Ngọc):** Đúng 3 mục thật (`Nhạc nền`, `Âm thanh`, `Rung`), thanh trượt đồng–ngọc, công tắc `BẬT / TẮT`. Không có nút `CHƠI LẠI`.
- **Mua tim (`BuyHeartPopup` — tiêu đề Đỏ):** Tim `2 / 5`, đồng hồ hồi `14:32`, 2 nút đúng code: hổ phách **`NẠP ĐẦY (5/5)` giá `500` tiền giấy** và tím **`XEM QC (+1 TIM)`**.
- **Không đủ tiền (`NotEnoughGoldPopup` — tiêu đề Hổ phách):** Icon tờ tiền giấy, nút tím **`XEM QC (+500)`** và nút xám **`ĐÓNG`**.
- **Chiến thắng (`GameWinPopup` — tiêu đề Hổ phách):** Tên màn chơi, khay thưởng **tiền mặt (`+450`)** + **thẻ đồng đội mới** (nếu màn có thưởng thẻ), 2 nút đúng code: tím **`XEM QC x2`** và ngọc **`TIẾP TỤC`**. Không có 3 sao và không có nút `VỀ HOME`.
- **Thất bại (`GameLosePopup` — tiêu đề Đỏ):** Tên màn, lời nhắc ngắn nâng cấp vũ khí / xếp đội hình, nút xám **`VỀ HOME`** và nút CTA đỏ **`CHƠI LẠI`**.

---

## 4. Hệ Thống Thẻ Đồng Đội (`08_card_sheet.png`)

### 4.1. Quyết Định Kỹ Thuật: 3 Bộ Sprite Khung Riêng Theo Hệ (Không Tint Từ Trắng)
- **Lựa chọn:** Dùng **3 sprite khung riêng theo hệ** (`card_frame_atk`, `card_frame_def`, `card_frame_heal`) + **3 nền phố HK mờ theo hệ** (`card_bg_atk`, `card_bg_def`, `card_bg_heal`) + 1 khung khóa (`card_frame_locked`).
- **Lý do:** Giữ nguyên chất kim loại **đồng giả cổ ấm (`#D6A856`)** ở khung ngoài trong khi lòng viền và dải tên chuyển sắc theo màu hệ (`#EB423D` / `#33B8F5` / `#2EE68A`). Nếu tint từ sprite trắng, phần viền đồng sẽ bị nhuộm sai màu.

### 4.2. Cấu Trúc 6 Lớp Prefab Unity (100% Chữ Là TMP Noto Sans)
1. **`L1 · CardBg` (`Image`):** Nền phố đêm Hồng Kông mờ + chấm halftone + rim light theo hệ (`card_bg_{atk|def|heal}`).
2. **`L2 · PortraitMask` (`RectMask2D` + `Image` + `FoilSheen`):** Ảnh nhân vật 3:4 thật (`TeammateCardSO.m_avatar`) + lớp `card_foil_sheen.png` nhẹ (tắt khi `unowned`; đặt `Color.black`, `alpha = 0.88` khi `unowned`).
3. **`L3 · Frame` (`Image`):** Khung kim loại đồng dày + dải tên gradient theo hệ (`card_frame_{atk|def|heal}` hoặc `card_frame_locked`).
4. **`L4 · ElementBadge & Corners`:**
   - Huy hiệu hệ đồng góc trên trái (`badge_el_{atk|def|heal}`).
   - **Thẻ lớn (`454 × 664`) & Mặt sau thẻ:** Gắn 4 góc rồng tái dùng từ Battle (`Assets/Project/Textures/UI/Battle/dragon_corner_{tl,tr,bl,br}.png`) ở 4 góc con (không 9-slice, giữ tỉ lệ `108:155`).
   - **Ô nhỏ (`184 × 268`) & Thẻ vừa (`142 × 204`):** Góc đồng gọn tích hợp sẵn trong khung để giữ độ sắc nét ở kích thước nhỏ.
5. **`L5 · StateOverlay`:** Viền sáng `card_deployed_glow` + nhãn `RA TRẬN` (hoặc nút gỡ `−` trong khay Đội hình); dấu `?` TMP cho trạng thái chưa sở hữu.
6. **`L6 · Texts (`TextMeshProUGUI`):** Toàn bộ tên, danh hiệu, phe, chỉ số, mô tả dùng họ **Noto Sans** (không vẽ chết chữ vào sprite).

### 4.3. 3 Biến Thể Kích Thước & Mặt Sau
| Biến thể | Kích thước trên canvas 720 | Thành phần hiển thị |
| :--- | :---: | :--- |
| **Ô nhỏ (Small · Lưới Bộ sưu tập / Đội hình)** | `184 × 268 px` | Ảnh 3:4 + foil nhẹ, khung đồng–màu hệ, huy hiệu hệ góc trên trái, dải tên gradient màu hệ (ở Đội hình kèm pill chỉ số gọn), nhãn `RA TRẬN` nếu đang dùng. |
| **Thẻ vừa (Medium · Khay 4 ô Đội hình)** | `142 × 204 px` | Ảnh 3:4 + foil nhẹ, khung đồng–màu hệ, huy hiệu hệ, dải tên + pill chỉ số (`+2 CÔNG`, `-3 ST`, `Hồi 1–3 HP`), nút gỡ `−` góc trên phải. |
| **Thẻ lớn (Large · Chi tiết / Mở thẻ)** | `454 × 664 px` | Khung đồng dày + **4 góc rồng Battle (`dragon_corner_*.png`)**, huy hiệu + tên hệ, thẻ phe (`HỒNG HƯNG` / `ĐÔNG ANH`), ảnh 3:4 rộng + rim light + foil chéo, dải tên gradient + danh hiệu + pill chỉ số viền đồng. |
| **Mặt sau thẻ (`card_back.png`)** | `512 × 748 px` | Sơn mài tối, lưới kim cương mờ, viền đồng kép + chỉ ngọc mờ, **4 góc rồng Battle** và **ấn triện song đao hoa sen bang hội gốc** (không dùng chữ bản quyền). |

---

## 5. Lộ Trình Triển Khai & Danh Sách Sprite Cần Cắt (FINAL · `09_ui_kit.png`)

### 5.1. Thứ Tự Triển Khai Đã Chốt (2 Đợt)
- **Đợt 1 — Hệ thống Thẻ đồng đội + Bộ sưu tập + Đội hình:**
  1. Cắt & import toàn bộ sprite thẻ trong `Assets/Project/Textures/UI/TeammateCards/` (mục 5.2).
  2. Dựng lại prefab thẻ 6 lớp (`Small`, `Medium`, `Large`, `CardBack`) gắn TMP **Noto Sans** và tái dùng `dragon_corner_*.png` cho `Large` / `CardBack`.
  3. Cập nhật màn **Bộ sưu tập**, **Màn chi tiết / Mở thẻ** và **Popup Đội hình (`TeammateSquadPopup`)** (kèm tab lọc 3 hệ, khay 4 ô, trạng thái `GỠ / + THÊM / Giá tiền`).
- **Đợt 2 — UI Kit 9-Slice + Màn Home + Popup Hệ Thống:**
  1. Cắt & import bộ UI Kit 9-slice, 5 preset nút × 2 trạng thái, 7 icon tính năng không chữ, pill HUD, slider/toggle trong `Assets/Project/Textures/UI/Common/` (mục 5.3).
  2. Cập nhật `NeonPopup_Base` dùng 1 Image 9-slice (`ui_panel_lacquer_bronze.png`) + 4 góc `dragon_corner_*.png` + biển tiêu đề 3 màu theo ngữ cảnh (`jade / amber / red`).
  3. Cập nhật màn **Home** (2 cột 3+3 chỉ icon `124×124`, `NHÀ CỬA` icon vuông `120×120` bên trái, `CHƠI` neo giữa đáy + dải tên màn, đúng logic ẩn FTUE).
  4. Áp dụng UI Kit lên `ItemSelectPopup` (Vũ khí / Trang phục / Nhà cửa) và 5 Popup hệ thống (`SettingsPopup`, `BuyHeartPopup`, `NotEnoughGoldPopup`, `GameWinPopup`, `GameLosePopup`).

### 5.2. Danh Sách Sprite Cần Cắt — ĐỢT 1 (`Assets/Project/Textures/UI/TeammateCards/`)
| Sprite cũ (nếu có) | Sprite cần cắt / tái dùng | Kích thước nguồn (px) | 9-Slice Border (`L / R / T / B`) | Ghi chú kỹ thuật uGUI |
| :--- | :--- | :---: | :---: | :--- |
| `card_frame_attack.png` | **`card_frame_atk.png`**<br>**`card_bg_atk.png`** | `512 × 748`<br>`512 × 748` | `0 / 0 / 0 / 0`<br>`0 / 0 / 0 / 0` | Khung đồng–đỏ `#EB423D` cố định tỉ lệ `3:4.4` + nền phố HK bokeh đỏ. |
| `card_frame_support.png` | **`card_frame_def.png`** + **`card_bg_def.png`**<br>**`card_frame_heal.png`** + **`card_bg_heal.png`** | `512 × 748` (mỗi file) | `0 / 0 / 0 / 0` | Tách hẳn 2 hệ Phòng thủ (`#33B8F5`) và Hồi máu (`#2EE68A`) thay cho 1 khung `support` cũ. |
| *(Mới)* | **`card_frame_locked.png`** | `512 × 748` | `0 / 0 / 0 / 0` | Khung xám chì trung tính cho trạng thái Chưa có (`unowned`). |
| *(Mới)* | **`card_back.png`** | `512 × 748` | `0 / 0 / 0 / 0` | Mặt sau thẻ (lưới kim cương + ấn triện bang hội gốc). |
| *(Mới)* | **`card_foil_sheen.png`** | `512 × 748` | `0 / 0 / 0 / 0` | Vệt sáng foil chéo bán trong suốt phủ trên vùng ảnh chân dung. |
| *(Mới)* | **`card_deployed_glow.png`** | `256 × 374` | `36 / 36 / 36 / 36` | Viền hào quang ngọc bật khi thẻ đang ra trận (`9-slice` dùng chung mọi cỡ thẻ). |
| *(Mới)* | **`badge_el_atk.png`**, **`badge_el_def.png`**, **`badge_el_heal.png`** | `96 × 96` (mỗi file) | `0 / 0 / 0 / 0` | Huy hiệu đồng vát nổi chứa icon kiếm / khiên / chữ thập (góc trên trái thẻ). |
| *(Tái dùng Battle)* | **`UI/Battle/dragon_corner_{tl,tr,bl,br}.png`** | `108 × 155` (sẵn có) | `0 / 0 / 0 / 0` | **Không cắt mới.** Đặt ở 4 góc con của **Thẻ lớn (`454×664`)** và mặt sau thẻ, giữ đúng tỉ lệ `108:155`, nhô viền ngoài `~11–12 px`. |

### 5.3. Danh Sách Sprite Cần Cắt — ĐỢT 2 (`Assets/Project/Textures/UI/Common/`)
| Sprite cũ hiện có | Sprite cần cắt / tái dùng | Kích thước nguồn (px) | 9-Slice Border (`L / R / T / B`) | Ghi chú kỹ thuật uGUI |
| :--- | :--- | :---: | :---: | :--- |
| `ui_neon_panel_fill.png`<br>`ui_neon_border_outer.png`<br>`ui_neon_border_inner.png` | **`ui_panel_lacquer_bronze.png`** | `256 × 256` | `44 / 44 / 44 / 44` | Gộp nền sơn mài + viền đồng vát cạnh + chỉ ngọc mờ thành **1 Image 9-slice** trên `NeonPopup_Base`. |
| *(Tái dùng Battle)* | **`UI/Battle/dragon_corner_{tl,tr,bl,br}.png`** | `108 × 155` (sẵn có) | `0 / 0 / 0 / 0` | **Không cắt mới.** Đặt 4 góc con của mọi popup (`78×112 px` trên canvas `720`, nhô `~13–14 px`). *Lưu ý kỹ thuật:* sprite gốc của Battle có đoạn thanh viền xám-xanh ngắn (`~35 px`) dưới đuôi rồng; trên nền tối `#141A21` đoạn này hòa khá tự nhiên, nhưng nếu đội Unity muốn viền popup sắc tuyệt đối có thể tẩy nhẹ thanh đuôi trên bản copy hoặc giữ nguyên file Battle dùng chung. |
| `ui_neon_label_fill.png`<br>`ui_neon_label_border.png` | **`ui_header_lightbox_jade.png`**<br>**`ui_header_lightbox_amber.png`**<br>**`ui_header_lightbox_red.png`** | `560 × 104` (3 file) | `64 / 64 / 28 / 28` | Biển tiêu đề hộp đèn neon rời (3 màu theo ngữ cảnh), neo trên đỉnh popup, rộng tối đa `620 px`. |
| `NeonButton_Base` (tint trắng cũ) | **5 preset × 2 trạng thái (10 sprite riêng):**<br>• `btn_cta_red_{normal\|pressed}.png`<br>• `btn_confirm_jade_{normal\|pressed}.png`<br>• `btn_buy_amber_{normal\|pressed}.png`<br>• `btn_ad_violet_{normal\|pressed}.png` *(Xem QC)*<br>• `btn_neutral_slate_{normal\|pressed}.png` | `256 × 96` (10 file) | `32 / 32 / 24 / 28` | **Không tint từ trắng** để giữ đúng ánh sáng vát cạnh trên & bóng đáy. Dùng Unity Button `SpriteSwap`. Vùng bấm tối thiểu `≥ 88 px`. |
| *(Mới — nút CHƠI Home)* | **`ui_corner_mini.png`** (4 góc đồng nhỏ nút `CHƠI`)<br>**`ui_stage_ribbon.png`** (dải tên màn trên `CHƠI`) | `32 × 32`<br>`320 × 48` | `0 / 0 / 0 / 0`<br>`24 / 24 / 12 / 12` | Gắn trên cụm nút `CHƠI` (`392 × 112 px`) neo cố định giữa đáy Home. |
| `ui_neon_circle_fill.png`<br>`ui_neon_circle_border.png` | **`ui_feature_frame_bronze.png`** (khung vuông nút Home dùng chung)<br>**`btn_circle_close.png`** (nút `X` đỏ viền đồng)<br>**`btn_circle_plus_jade.png`**, **`btn_circle_plus_amber.png`**<br>**`btn_circle_minus_red.png`** (gỡ thẻ Đội hình) | `128 × 128` (khung)<br>`96 × 96` (nút tròn) | `28 / 28 / 28 / 28` (khung)<br>`0 / 0 / 0 / 0` (nút tròn) | Trên Home: khung hiển thị `124×124 px` (6 nút 2 cột 3+3) và `120×120 px` (`NHÀ CỬA`), **không chữ**. Vùng chạm tối thiểu `≥ 88 px`. |
| `icon_neon_settings.png`<br>`icon_neon_event.png`<br>`icon_neon_weapon.png`<br>`icon_neon_outfit.png`<br>`icon_neon_house.png`<br>*(+ Đội hình, Bộ sưu tập)* | **`icon_feat_settings.png`** (`#F0CE78`)<br>**`icon_feat_event.png`** (`#FF5B4D`)<br>**`icon_feat_collection.png`** (`#38BDF8`)<br>**`icon_feat_squad.png`** (`#2EE6B8`)<br>**`icon_feat_outfit.png`** (`#E46BFF`)<br>**`icon_feat_weapon.png`** (`#FF7A3D`)<br>**`icon_feat_house.png`** (`#F5B942` + `#2EE6B8`) | `128 × 128` (7 file) | `0 / 0 / 0 / 0` | Màu nhấn nướng sẵn trong icon; đặt lên `ui_feature_frame_bronze.png` ở kích thước **`94×94 px` (~76%)** (riêng `NHÀ CỬA` `92×92 px` ~77%) để rõ nghĩa tuyệt đối khi không có chữ. |
| `frame_gold_pill.png` | **`ui_hud_pill.png`** | `192 × 74` | `38 / 38 / 20 / 20` | Dùng cho pill Tim, pill Tiền trên HUD Home và pill Tiền trong `ItemSelectPopup`. |
| `icon_gold_coin.png`<br>`icon_neon_dollar.png` | **`icon_cash_bill.png`** (tờ tiền giấy xanh-vàng) | `128 × 128` | `0 / 0 / 0 / 0` | Thay đồng xu ở mọi màn (HUD, giá vật phẩm, thưởng thắng, popup thiếu tiền). |
| `icon_neon_heart.png` | **`icon_heart_crystal.png`** | `128 × 128` | `0 / 0 / 0 / 0` | Trái tim pha lê đỏ ánh sáng cạnh trên. |
| `icon_neon_badge_dot.png`<br>`icon_neon_close.png`<br>`icon_neon_plus.png`<br>`icon_neon_ad.png`<br>`icon_neon_check.png`<br>`icon_neon_lock.png` | **`icon_badge_dot.png`**, **`icon_close.png`**, **`icon_plus.png`**, **`icon_ad.png`**, **`icon_check.png`**, **`icon_lock.png`** | `64 × 64` (dot)<br>`128 × 128` (icons) | `0 / 0 / 0 / 0` | Đồng bộ nét dày & viền kem/đồng nổi bật trên nền tối. |
| *(Mới cho `SettingsPopup`)* | **`ui_slider_track.png`**, **`ui_slider_fill.png`**, **`ui_slider_knob.png`**<br>**`ui_toggle_on.png`**, **`ui_toggle_off.png`**, **`ui_toggle_knob.png`** | `160 × 28` (track/fill)<br>`64 × 64` (knob)<br>`128 × 56` (toggle) | `14 / 14 / 8 / 8` (track/fill)<br>`0 / 0 / 0 / 0` (knob/toggle) | Khớp component `Slider` và `Toggle` chuẩn uGUI. |

---

## 6. Bộ Sản Phẩm FINAL Trong `docs/concepts/ui-redesign/`

| File | Kích thước (px) | Nội dung đã đồng bộ FINAL |
| :--- | :---: | :--- |
| `concept.md` | — | Tài liệu thiết kế FINAL: 6 quyết định đã chốt, quy chuẩn Noto Sans, lộ trình 2 đợt, bảng cắt sprite & border 9-slice. |
| `index.html` | `720 × 1600` (tương tác) | Prototype bấm thử Home → toàn bộ popup & lật mặt sau thẻ; dùng trực tiếp `NotoSans-Bold.ttf` + `dragon_corner_*.png` của Battle. |
| `01_home_full.png` | `1440 × 3200` | Home đủ nút (nhà `Patched`), 2 cột 3+3 chỉ icon (`124×124`, icon ~76%), chấm đỏ, `NHÀ CỬA` vuông không chữ bên trái, `CHƠI` neo giữa + dải tên màn. |
| `02_home_new_player.png` | `1440 × 3200` | Home người mới (nhà `Dilapidated`), chỉ có HUD + icon `Cài đặt` + `CHƠI` cố định chính giữa + dải tên màn. |
| `03_item_select_weapon.png` | `1440 × 3200` | `ItemSelectPopup` Vũ khí 4 trạng thái (Đang dùng / nút Ngọc chỉ icon `✓` / Mua tiền giấy / Tím Xem QC), góc rồng Battle, tiêu đề Ngọc. |
| `04_squad_popup.png` | `1440 × 3200` | `TeammateSquadPopup` (khay 4 ô + tab lọc 3 hệ + lưới thẻ có nút `GỠ / + THÊM / giá tiền`), góc rồng Battle, tiêu đề Ngọc. |
| `05_collection.png` | `1440 × 3200` | Lưới Bộ sưu tập 3 cột (6 sở hữu + 3 bóng đen `?`), góc rồng Battle, tiêu đề Ngọc. |
| `06_card_detail.png` | `1440 × 3200` | Màn chi tiết Thẻ lớn (`454×664`) gắn 4 góc rồng Battle + khung kỹ năng & tiểu sử căn giữa dọc. |
| `07_system_popups.png` | `2160 × 1390` | Bộ 5 popup hệ thống đúng 100% logic code, góc rồng Battle, tiêu đề 3 màu theo ngữ cảnh (Ngọc / Đỏ / Hổ phách). |
| `08_card_sheet.png` | `2160 × 1780` | Bảng quy chuẩn thẻ: 3 hệ × 3 cỡ, mặt sau, chưa có, đang ra trận; Thẻ lớn & mặt sau gắn góc rồng Battle. |
| `09_ui_kit.png` | `2160 × 1740` | UI Kit FINAL: khung 9-slice + 4 góc rồng Battle, 3 biển tiêu đề theo ngữ cảnh, 5 preset nút × 2 trạng thái (có Tím Xem QC), 7 nút Home chỉ icon không chữ, pill HUD, slider/toggle và quy chuẩn font Noto Sans. |
