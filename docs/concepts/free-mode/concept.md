# NTGH — Concept Thiết Kế Chế Độ TỰ DO (Free Battle) & Màn Xếp Đội Hình

> **Trạng thái tài liệu:** Concept thiết kế chờ duyệt (2026-12-05) — kế thừa 100% ngôn ngữ hình ảnh **FINAL "A Tinh Chỉnh"** (`docs/concepts/ui-redesign/concept.md`): nền sơn mài tối `#141A21`, viền đồng giả cổ `#D6A856`, đỏ chu sa `#B81D24`, neon ngọc `#2EE6B8`, hổ phách `#F5A623`, tím QC `#8A42F5`, hộp đèn neon 90s Hồng Kông, tái dùng 4 góc rồng màn Battle (`dragon_corner_*.png`) và hệ font **Noto Sans** (Bold / ExtraBold / Black).
> **Phạm vi bàn giao:** Toàn bộ file nằm trong `docs/concepts/free-mode/`. Chưa chỉnh sửa `.cs`, `.prefab`, `.unity`, `.asset`, `.meta`.

---

## 1. Tóm Tắt Các Quyết Định Đã Chốt & Đề Xuất

| # | Hạng mục | Quy chuẩn áp dụng trong concept |
| :-: | :--- | :--- |
| **1** | **Điều kiện mở khóa** | Nút **`TỰ DO`** chỉ hiện sau khi người chơi **hoàn tất toàn bộ chuỗi tutorial ở Home** (bước cuối: tutorial VŨ KHÍ sau khi thắng Màn 5). Trước đó **ẩn hẳn** (không vẽ ổ khóa). Vừa mở khóa sẽ có 1 bước tutorial spotlight khoanh nút `TỰ DO` (dùng lại overlay khoét lỗ của tutorial Home). |
| **2** | **Chi phí Tim** | Tốn **1 tim / trận** như cốt truyện. Màn Xếp đội hình hiển thị pill Tim ở thanh trên; nút **`VÀO TRẬN`** và **`ĐẤU LẠI`** gắn badge chi phí **`[♥ -1]`**. Khi tim = `0/5`, bấm vào sẽ mở ngay `BuyHeartPopup` có sẵn. |
| **3** | **Phần thưởng** | Thưởng **tiền mặt (tờ tiền giấy)** như trận thường và có thể rơi thẻ đồng đội (nếu cấu hình thưởng cho phép). Popup kết quả hiển thị phần thưởng đầy đủ, **không tiến màn cốt truyện**. |
| **4** | **Quyền chọn thẻ & đấu thủ** | **Đấu thủ 2 bên:** chọn tự do từ toàn bộ danh sách `CharacterData` (14 nhân vật thật). Phe ta mặc định là **Đầu Bự** nhưng đổi được sang bất kỳ nhân vật nào.<br>**Thẻ đồng đội Phe ta (tối đa 4):** **chỉ dùng thẻ đã sở hữu**; không mua thẻ trong màn này.<br>**Thẻ đồng đội Đối thủ (tối đa 4):** chọn từ **toàn bộ 9 thẻ** (không cần sở hữu, không ràng buộc phe hay cốt truyện). |
| **5** | **Quy tắc duy nhất** | **Mỗi nhân vật chỉ xuất hiện 1 lần trong trận** (tính chung cả 2 đấu thủ và tối đa 8 thẻ đồng đội). Thẻ đang ở bên kia hiện nhãn đỏ `ĐỐI THỦ` / ngọc `PHE TA` và hỏi xác nhận chuyển bên khi bấm. Nhân vật đang làm đấu thủ bị khóa nhẹ ở bảng chọn thẻ. |
| **6** | **Chỉ số trang bị Phe ta** | Giả định **vũ khí + trang phục đang trang bị** của người chơi vẫn cộng vào chỉ số Đấu thủ Phe ta (hiển thị 2 chip trang bị nhỏ cạnh tên đấu thủ Phe ta). Đối thủ dùng chỉ số gốc `CharacterData` + buff từ 4 thẻ đồng đội. *(Đưa vào mục 7 để người dùng chốt lại nếu muốn tắt trang bị khi đổi đấu thủ khác Đầu Bự.)* |
| **7** | **Màu nút `TỰ DO` ở Home** | **Chọn preset Ngọc (`btn_confirm_jade` · `#2EE6B8` / `#15A37E` / `#0A4D3D`) bọc khung đồng mỏng `#D6A856`.** *(Xem phân tích chi tiết ở Mục 2.1.)* |
| **8** | **Thẻ chưa sở hữu ở bảng chọn Phe ta** | **Chọn phương án: ẩn thẻ chưa sở hữu khỏi lưới chọn chính, đặt 1 thanh gợi ý gọn ở cuối danh sách `"Còn X thẻ chưa sở hữu · Chiêu mộ ở ĐỘI HÌNH"`** (không giá vàng, không nút mua). *(Xem lý do ở Mục 3.3.)* |

---

## 2. Thiết Kế Màn Home — Cụm 2 Chế Độ (`01_home_modes.png`, `02_home_modes_locked.png`)

### 2.1. Màu nút `TỰ DO` đã chọn & Lý do
Trong 5 preset nút đã chốt của UI Kit (`09_ui_kit.png`):
- **Đỏ CTA (`btn_cta_red`)**: giữ độc quyền cho **`CỐT TRUYỆN`** (nhánh tiến trình chính).
- **Hổ phách (`btn_buy_amber`)**: gắn chặt ngữ nghĩa **mua bằng tiền giấy**. Dùng cho `TỰ DO` sẽ gây hiểu nhầm nút tốn tiền.
- **Tím (`btn_ad_violet`)**: gắn chặt ngữ nghĩa **Xem quảng cáo**.
- **Xám (`btn_neutral_slate`)**: gắn ngữ nghĩa **khóa / hủy / đang dùng** — sẽ khiến `TỰ DO` trông như bị vô hiệu hóa và chìm vào mặt đường đêm.
- **Ngọc (`btn_confirm_jade` · `#2EE6B8` → `#15A37E` → `#0D6B53`) — LỰA CHỌN CHÍNH THỨC:**
  1. **Tái dùng đúng 100% preset UI Kit đã chốt** (`btn_confirm_jade_{normal|pressed}.png`), không phát sinh màu preset mới làm loãng nhận diện.
  2. **Tương phản hoàn hảo với `CỐT TRUYỆN` (Đỏ chu sa):** cặp màu nóng Đỏ ↔ lạnh Ngọc là bộ đôi nhận diện cốt lõi của phong cách *"HK 90s Neon Lightbox × Triad Tactile"*.
  3. **Liên kết thị giác trực tiếp** với chấm xanh ngọc trên dải tên màn và biển tiêu đề hộp đèn **`ĐẤU TỰ DO`** (cũng dùng sắc Ngọc).
  4. **Giữ rõ phân cấp chính / phụ:** `CỐT TRUYỆN` nằm trên, to hơn (`392 × 104 px`), có 4 góc đồng `ui_corner_mini.png` và dải tên màn; `TỰ DO` nằm ngay dưới, gọn hơn (`392 × 88 px`), kèm icon song đao đối đầu `icon_mode_free.png`.

### 2.2. Bố cục & Kích thước trên Canvas `720 × 1600`

| Thành phần | Trạng thái Đủ nút (`01_home_modes.png`) | Trạng thái Chưa mở Tự do (`02_home_modes_locked.png`) |
| :--- | :--- | :--- |
| **HUD trên** | Giữ nguyên: `y = 30..106`, 2 pill Tim (`5/5 FULL +`) và Tiền giấy (`2,100 +`). | Giữ nguyên 100%. |
| **2 cột tính năng 3 + 3** | Giữ nguyên: `124 × 124 px`, chỉ icon không chữ, `y = 142..550`, `left/right = 18 px`. | Ẩn các nút chưa mở khóa theo FTUE (VD trước khi xong tutorial Vũ khí: ẩn nút `Vũ khí`). |
| **Nút `NHÀ CỬA` (trái đáy)** | `120 × 120 px`, `left = 20 px`, `bottom = 32 px` (icon vuông không chữ, không làm lệch tâm cụm giữa). | Giữ nguyên `120 × 120 px`, `left = 20 px`, `bottom = 40 px` (hoặc ẩn nếu chưa mở Nhà cửa). |
| **Dải tên màn** | `ui_stage_ribbon.png`, căn giữa trên đỉnh `CỐT TRUYỆN` (`margin-bottom = -12 px`), VD `MÀN 6 · ĐẠI CHIẾN ĐÔNG ANH`. | Giữ nguyên, VD `MÀN 5 · THẬP NHỊ ĐÊ HỒNG HƯNG`. |
| **Nút `CỐT TRUYỆN` (trên)** | `392 × 104 px`, `x = 164..556`, neo `center-bottom`, cách đáy `132 px` (`32 + 88 + 12`). Font Noto Sans Black `34 px`. Preset **Đỏ CTA** + 4 góc `ui_corner_mini.png`. | `392 × 112 px`, `x = 164..556`, `bottom = 40 px`. Font `36 px`. Khớp 100% vị trí nút `CHƠI` cũ. |
| **Nút `TỰ DO` (dưới)** | `392 × 88 px`, `x = 164..556`, `bottom = 32 px` (cách `CỐT TRUYỆN` `12 px`). Preset **Ngọc** viền đồng `3 px`, icon `icon_mode_free.png` (`38 × 38 px`) + chữ **`TỰ DO`** `28 px`. | **Ẩn hoàn toàn (`SetActive(false)`), không vẽ ổ khóa.** |
| **Đầu Bự trung tâm** | Đứng trên hành lang giữa `x = 142..578`; `bottom = 278 px` (cao hơn `30 px` so với trạng thái 1 nút để chân không bị dải tên màn che). | `bottom = 248 px` như bản cũ. |

> **Tutorial mở khóa `TỰ DO`:** Ngay khi người chơi hoàn thành bước cuối chuỗi tutorial Home (tutorial VŨ KHÍ sau khi thắng Màn 5), lần đầu hiện nút `TỰ DO` kích hoạt 1 bước overlay tối khoét lỗ đúng khung `392 × 88 px` của nút `TỰ DO` kèm hộp thoại ngắn: *"ĐÃ MỞ ĐẤU TỰ DO! TỰ CHỌN ĐẤU THỦ VÀ ĐỘI HÌNH CẢ HAI BÊN ĐỂ SO TÀI."*

---

## 3. Luồng Màn Hình & Quy Tắc Chế Độ Tự Do

```mermaid
flowchart TD
    Home["HOME: Bấm nút TỰ DO"] --> Setup["Màn XẾP ĐỘI HÌNH TỰ DO (720×1600, không cuộn)"]
    Setup -->|"Bấm ô Đấu thủ (Trên/Dưới)"| FighterPicker["Bảng CHỌN ĐẤU THỦ (14 nhân vật CharacterData)"]
    Setup -->|"Bấm ô thẻ + (Trên/Dưới)"| CardPicker["Bảng CHỌN THẺ (Phe ta: đã sở hữu · Địch: tất cả 9 thẻ)"]
    CardPicker -->|"Nhấn giữ thẻ"| CardDetail["Màn CHI TIẾT THẺ LỚN (tái dùng 06_card_detail)"]
    CardPicker -->|"Chọn thẻ đang ở bên kia"| SwapConfirm["Hộp thoại xác nhận CHUYỂN BÊN"]
    Setup -->|"Bấm VÀO TRẬN (Tim >= 1 & đã có Đối thủ)"| Battle["Scene GAME (Trừ 1 Tim · Đấu Match-3)"]
    Setup -->|"Bấm VÀO TRẬN (Tim = 0)"| BuyHeart["BuyHeartPopup (tái dùng)"]
    Battle --> Result["Popup KẾT QUẢ TỰ DO (Thắng / Thua)"]
    Result -->|"ĐẤU LẠI (-1 Tim)"| Battle
    Result -->|"ĐỔI ĐỘI HÌNH"| Setup
    Result -->|"VỀ HOME"| Home
```

### 3.1. Màn Xếp Đội Hình Tự Do (`03_free_setup_empty.png`, `04_free_setup_filled.png`)

**Nguyên tắc:** Toàn màn hình **không cuộn** trên `720 × 1600` (SS.UI full-screen `FreeBattleSetupScreen`). Nền là `Bgr_HongKong_Night_90s.jpg` tối mờ chia 2 vùng ánh sáng đối cực: **Đỏ chu sa trầm (trên · ĐỐI THỦ)** và **Ngọc trầm (dưới · PHE TA)**.

#### Bảng ngân sách chiều dọc (Tổng = `1600 px`, vừa khít không cuộn)

| Vùng | Tọa độ `y` (px) | Chiều cao | Chi tiết thành phần & Kích thước |
| :--- | :---: | :---: | :--- |
| **Safe top** | `0 .. 22` | `22 px` | Khoảng đệm thanh trạng thái. |
| **TopBar — Hàng 1** | `22 .. 96` | `74 px` | Nút **Quay lại** (`72 × 72 px`, vùng chạm mở rộng `88 × 88 px`, `x = 20`) + **Biển tiêu đề hộp đèn Ngọc `ĐẤU TỰ DO`** (`380 × 72 px`, căn giữa ngang `x = 170..550`). |
| **TopBar — Hàng 2** | `104 .. 164` | `60 px` | 2 pill HUD tái dùng từ Home (`x = 20..700`, `gap = 14 px`): **Pill Tim** (`5/5 FULL` + nút `+` ngọc) và **Pill Tiền** (tờ tiền giấy `2,100` + nút `+` hổ phách). |
| **Khu ĐỐI THỦ (Trên)** | `176 .. 736` | `560 px` | Khung 9-slice `ui_panel_side_enemy.png` (`680 × 560 px`, `x = 20..700`, viền đồng–đỏ `#EB423D`):<br>• **Header khu (`44 px`)**: Nhãn `ĐỐI THỦ (X/4)` bên trái · nút **`NGẪU NHIÊN`** (icon xúc xắc, `162 × 42 px`) & **`XÓA`** (`96 × 42 px`) bên phải.<br>• **Hàng Đấu thủ + Tổng chỉ số (`176 px`)**: Ô Đấu thủ bên trái (`156 × 168 px`, bấm mở `Chọn đấu thủ · Đối thủ`) + bên phải gồm Tên & Phe, chỉ số gốc đấu thủ (`MÁU · CÔNG`), và **4 chip Tổng chỉ số đội** (`MÁU`, `CÔNG`, `GIẢM ST`, `HỒI MÁU`).<br>• **Khay 4 thẻ đồng đội (`228 px`)**: 4 ô **Thẻ vừa (`148 × 212 px`, `gap = 10 px`)**. Thẻ có nút gỡ đỏ `−` (`36 × 36 px`) góc trên phải; ô trống viền nét đứt đỏ–đồng + dấu `+` + chữ `THÊM THẺ`. |
| **Dải phân cách `VS`** | `736 .. 810` | `74 px` | Đường tia neon ngang đỏ ↔ ngọc + **Huy hiệu `VS`** (`116 × 78 px`) nổi giữa màn (`badge_vs_emblem.png`). |
| **Khu PHE TA (Dưới)** | `810 .. 1396` | `586 px` | Khung 9-slice `ui_panel_side_player.png` (`680 × 586 px`, `x = 20..700`, viền đồng–ngọc `#2EE6B8`):<br>• **Header khu (`44 px`)**: Nhãn `PHE TA (X/4)` bên trái · nút **`DÙNG ĐỘI HÌNH`** (`196 × 42 px`, nạp nhanh 4 thẻ đang xếp ở `TeammateSquadPopup`, tự lọc trùng nếu nhân vật đang ở bên Địch) & **`XÓA`** (`96 × 42 px`) bên phải.<br>• **Hàng Đấu thủ + Trang bị + Tổng chỉ số (`202 px`)**: Ô Đấu thủ bên trái (`156 × 180 px`, mặc định **Đầu Bự**, bấm để đổi) + bên phải gồm Tên & Phe, **hàng 2 chip trang bị đang dùng** (icon Vũ khí `+2 CÔNG` & Trang phục `+20 MÁU`), và **4 chip Tổng chỉ số đội** (`MÁU`, `CÔNG`, `GIẢM ST`, `HỒI MÁU`).<br>• **Khay 4 thẻ đồng đội (`228 px`)**: 4 ô **Thẻ vừa (`148 × 212 px`, `gap = 10 px`)**, chỉ chọn từ thẻ đã sở hữu. |
| **Thanh đáy CTA** | `1408 .. 1564` | `156 px` | • Dòng trạng thái nhỏ (`28 px`): nhắc chọn Đối thủ khi chưa đủ điều kiện, hoặc ghi chú khi sẵn sàng.<br>• Nút lớn **`VÀO TRẬN`** (`560 × 104 px`, `x = 80..640`, vượt chuẩn ≥ 88 px): **Đỏ CTA** khi đã chọn đấu thủ 2 bên, **Xám khóa** khi chưa chọn đấu thủ Đối thủ. Gắn pill chi phí **`[♥ -1]`** ngay trong nút. |
| **Safe bottom** | `1564 .. 1600` | `36 px` | Khoảng đệm đáy màn hình. |

#### Hành vi nút nhanh & Lưu trạng thái
- **`NGẪU NHIÊN` (Đối thủ):** Chọn ngẫu nhiên 1 đấu thủ Đối thủ (không trùng Đấu thủ & Thẻ Phe ta) + tối đa 4 thẻ đồng đội Đối thủ từ 9 thẻ (không trùng Đấu thủ 2 bên và không trùng thẻ Phe ta).
- **`DÙNG ĐỘI HÌNH` (Phe ta):** Nạp tối đa 4 thẻ đang gắn trong `TeammateSquadPopup`. Nếu thẻ nào đang được dùng làm Đấu thủ hoặc Thẻ bên Đối thủ → bỏ qua thẻ đó và hiện toast ngắn `"Bỏ qua 1 thẻ đang ở bên Đối thủ"`.
- **`XÓA`:** Bên Đối thủ xóa cả 4 thẻ (giữ hoặc xóa luôn Đấu thủ — đề xuất **xóa cả 4 thẻ + bỏ chọn Đấu thủ Đối thủ** để người chơi dọn sạch 1 chạm). Bên Phe ta xóa 4 thẻ và đưa Đấu thủ về mặc định **Đầu Bự**.
- **Ghi nhớ lần trước:** Lưu vào `PlayerPrefs` (JSON `FreeBattleLastSetup`: `playerFighterId`, `playerCardIds[]`, `enemyFighterId`, `enemyCardIds[]`). Lần sau mở màn `ĐẤU TỰ DO` tự nạp lại đội hình gần nhất (tự lọc lại nếu thẻ nào không hợp lệ).

---

### 3.2. Bảng Chọn Thẻ Đồng Đội (`05_card_picker.png` — `FreeCardPickerSheet`)

- **Hình thức:** Bottom sheet trượt lên cao `1340 px`, rộng `696 px` (`x = 12..708`, neo đáy `bottom = 0`), dùng khung 9-slice `ui_panel_lacquer_bronze.png` + 4 góc rồng `dragon_corner_*.png` + nút `X` đóng (`btn_circle_close.png`).
- **Biển tiêu đề hộp đèn theo ngữ cảnh:**
  - Chọn cho Phe Ta → **Ngọc** (`ui_header_lightbox_jade.png`): **`CHỌN THẺ · PHE TA`**
  - Chọn cho Đối Thủ → **Đỏ** (`ui_header_lightbox_red.png`): **`CHỌN THẺ · ĐỐI THỦ`**
- **Thanh lọc hệ (`FilterBar`, cao `48 px`):** Tái dùng y hệt `TeammateSquadPopup`: `TẤT CẢ` / `TẤN CÔNG` / `PHÒNG THỦ` / `HỒI MÁU`.
- **Lưới thẻ 3 cột (cuộn dọc):** Dùng **Thẻ ô nhỏ `184 × 268 px`** chuẩn `08_card_sheet.png` (kèm pill chỉ số gọn), khoảng cách `gap = 14 px`, 3 cột = `184×3 + 28 = 580 px` căn giữa trong lòng sheet `652 px`.
- **4 trạng thái thẻ trong lưới:**
  1. **Có thể chọn:** Sáng chuẩn, viền đồng. Chạm → thêm vào ô trống đầu tiên của bên đang chọn (nếu đã đủ 4/4 thẻ → hiện toast `"Đã đủ 4 thẻ, gỡ bớt 1 thẻ trước"`).
  2. **Đang ở bên này:** Bật viền hào quang `card_deployed_glow.png` (ngọc cho Phe ta / đỏ cho Đối thủ) + badge tròn `✓` + nhãn góc `ĐANG CHỌN`. Chạm lại → gỡ khỏi khay bên này.
  3. **Đang ở bên kia:** Phủ viền nhấn màu phe đối diện + nhãn góc đỏ **`ĐỐI THỦ`** (hoặc ngọc **`PHE TA`**) + icon đổi bên `icon_swap_sides.png` (`⇄`). Chạm → mở hộp thoại xác nhận nhỏ: *"Chuyển **[Tên thẻ]** từ ĐỐI THỦ sang PHE TA?"* với 2 nút **Ngọc `CHUYỂN SANG`** và **Xám `HỦY`**.
  4. **Không dùng được (đang làm ĐẤU THỦ):** Giảm độ sáng 50%, phủ dải nhãn đồng–xám **`ĐẤU THỦ`** giữa thẻ. Chạm → rung nhẹ + toast `"Nhân vật này đang làm đấu thủ trong trận"`.
- **Nhấn giữ (`long-press ≥ 0.4s`):** Mở lại màn **Chi tiết thẻ lớn (`06_card_detail`)** sẵn có (chỉ xem kỹ năng & tiểu sử, không mua).
- **Lý do chọn ẩn thẻ chưa sở hữu ở bảng chọn Phe Ta (Quyết định #4):**
  - Bảng chọn Phe Ta vốn đã có tới **4 trạng thái trực quan** (Có thể chọn / Đang ở bên này / Đang ở bên kia / Đang làm Đấu thủ). Nếu thêm trạng thái thứ 5 là "Chưa sở hữu (mờ)" sẽ khiến người chơi khó phân biệt ngay giữa thẻ *bị khóa do đang làm đấu thủ* và thẻ *chưa mua*.
  - Đồng thời tuân thủ chặt nguyên tắc **không có mua thẻ trong màn Tự do**. Thay vào đó, đặt 1 thanh gợi ý mảnh ở cuối danh sách (bên dưới hàng thẻ cuối): **`Còn 3 thẻ chưa sở hữu · Chiêu mộ thêm ở ĐỘI HÌNH`**. Nếu người chơi chưa có thẻ nào, hiển thị thông báo rỗng kèm gợi ý tương tự.

---

### 3.3. Bảng Chọn Đấu Thủ (`06_fighter_picker.png` — `FreeFighterPickerSheet`)

- **Hình thức:** Bottom sheet cùng khung chuẩn (`696 × 1340 px`, 9-slice + 4 góc rồng Battle + nút `X`), cuộn dọc mượt qua toàn bộ **14 nhân vật `CharacterData`**.
- **Biển tiêu đề hộp đèn:**
  - **Ngọc:** **`CHỌN ĐẤU THỦ · PHE TA`**
  - **Đỏ:** **`CHỌN ĐẤU THỦ · ĐỐI THỦ`**
- **Dòng ghi chú ngắn dưới tiêu đề:**
  - Phe ta: *"Chọn nhân vật cầm quân · Vũ khí & trang phục đang dùng vẫn được cộng thêm"*
  - Đối thủ: *"Chọn đấu thủ đối diện · Chỉ số gốc nhân vật + buff từ thẻ đối thủ"*
- **Lưới 3 cột ô Đấu thủ (`196 × 248 px`, `gap = 12 px`):**
  - Ảnh chân dung thật từ `CharacterData` (crop 4:4 / 3:3.5 lấy mặt + vai rõ nét).
  - Thanh tên đậm in hoa (Noto Sans Bold `16 px`).
  - Hàng 2 chỉ số nền tối dưới tên: `♥ [Máu]` (màu hồng đỏ) · `⚔ [Công]` (màu hổ phách cam).
- **4 trạng thái trong lưới Đấu thủ:**
  1. **Đang làm Đấu thủ bên này:** Viền phát sáng ngọc (hoặc đỏ) + badge `✓ ĐANG CHỌN`.
  2. **Có thể chọn:** Sáng chuẩn; chạm là đổi ngay đấu thủ và đóng sheet.
  3. **Đang làm Đấu thủ bên kia:** Viền màu phe kia + nhãn góc **`ĐỐI THỦ`** (hoặc **`PHE TA`**) + icon `⇄`. Chạm → hỏi xác nhận *"Đổi vị trí đấu thủ với bên kia?"* (hoặc đổi chỗ 2 đấu thủ).
  4. **Đang là Thẻ đồng đội (ở Phe ta hoặc Đối thủ):** Nhãn góc **`THẺ · PHE TA`** (ngọc) hoặc **`THẺ · ĐỐI THỦ`** (đỏ). Chạm → hỏi xác nhận *"Dùng **[Tên]** làm Đấu thủ? Thẻ đồng đội của nhân vật này sẽ tự gỡ khỏi khay."*

---

### 3.4. Popup Kết Quả Trận Tự Do (`07_free_result.png`)

Dùng lại 100% khung popup hệ thống (`ui_panel_lacquer_bronze.png` + `dragon_corner_*.png`), **không tiến màn cốt truyện**, **không có 3 sao**.

| Thành phần | Popup THẮNG Tự do | Popup THUA Tự do |
| :--- | :--- | :--- |
| **Biển tiêu đề Neon** | **Hổ phách (`ui_header_lightbox_amber.png`)**: `CHIẾN THẮNG!` | **Đỏ (`ui_header_lightbox_red.png`)**: `THẤT BẠI` |
| **Dòng phụ cặp đấu** | Pill nhỏ `ĐẤU TỰ DO` + tên cặp đấu: `ĐẦU BỰ vs QUẠ ĐEN` | Pill nhỏ `ĐẤU TỰ DO` + tên cặp đấu: `ĐẦU BỰ vs QUẠ ĐEN` |
| **Nội dung giữa** | **Khay phần thưởng:** Hộp Tiền mặt (tờ tiền giấy `+350`) + nút **Tím `XEM QC x2`** gọn ngay cạnh/trong vùng thưởng (có thể thêm ô Thẻ đồng đội nếu trận có thưởng thẻ). | Hộp thông báo đỏ trầm: *"Đầu Bự đã gục ngã trước Quạ Đen. Thử đổi đấu thủ hoặc sắp lại 4 thẻ đồng đội rồi tái đấu!"* |
| **Nút hành động (≥ 88 px)** | • Hàng trên: **Đỏ CTA `ĐẤU LẠI [♥ -1]`** (`full width` hoặc `1.2fr`) + **Ngọc `ĐỔI ĐỘI HÌNH`** (`1fr`).<br>• Hàng dưới: **Xám `VỀ HOME`** (toàn chiều rộng hoặc cạnh `XEM QC x2`). | • Hàng trên: **Đỏ CTA `ĐẤU LẠI [♥ -1]`** (rộng toàn phần, cao `92 px`).<br>• Hàng dưới (2 nút): **Ngọc `ĐỔI ĐỘI HÌNH`** + **Xám `VỀ HOME`** (cao `88 px`). |

---

## 4. Quy Hoạch Sprite: Tái Dùng vs Làm Mới (`08_new_sprites.png`)

### 4.1. Danh sách Sprite TÁI DÙNG trực tiếp từ UI Kit hiện có (`docs/concepts/ui-redesign/`)
Không cần vẽ lại — dùng trực tiếp khi dựng Unity uGUI + SS.UI:
- **Khung & Góc:** `ui_panel_lacquer_bronze.png` (9-slice `44/44/44/44`), `Assets/Project/Textures/UI/Battle/dragon_corner_{tl,tr,bl,br}.png` (`108 × 155`), `ui_corner_mini.png` (`32 × 32`), `ui_stage_ribbon.png` (`320 × 48`).
- **Biển tiêu đề Neon:** `ui_header_lightbox_{jade|amber|red}.png` (`560 × 104`, 9-slice `64/64/28/28`).
- **5 Preset Nút × 2 trạng thái:** `btn_cta_red_*`, `btn_confirm_jade_*`, `btn_buy_amber_*`, `btn_ad_violet_*`, `btn_neutral_slate_*` (`256 × 96`, 9-slice `32/32/24/28`).
- **HUD & Icon chung:** `ui_hud_pill.png`, `btn_circle_close.png`, `btn_circle_plus_{jade|amber}.png`, `btn_circle_minus_red.png`, `icon_heart_crystal.png`, `icon_cash_bill.png`, `icon_ad.png`, `icon_check.png`, `icon_plus.png`, `icon_close.png`, `ui_feature_frame_bronze.png` + 7 icon tính năng Home.
- **Hệ thống thẻ đồng đội:** `card_frame_{atk|def|heal}.png`, `card_bg_{atk|def|heal}.png`, `card_foil_sheen.png`, `card_deployed_glow.png`, `badge_el_{atk|def|heal}.png`.

### 4.2. Danh sách Sprite CẦN LÀM MỚI (`Assets/Project/Textures/UI/FreeBattle/`)

| # | Tên file đề xuất | Kích thước nguồn (px) | 9-Slice Border (`L / R / T / B`) | Mục đích & Ghi chú Unity uGUI |
| :-: | :--- | :---: | :---: | :--- |
| **1** | **`badge_vs_emblem.png`** | `256 × 192` | `0 / 0 / 0 / 0` | Huy hiệu **`VS`** bát giác đồng giả cổ, tia neon đỏ (trên) & ngọc (dưới), đặt ở giữa màn Xếp đội hình. *(Có thể tách riêng chữ `VS` bằng TMP nếu cần bản địa hóa, nhưng `VS` là ký hiệu quốc tế nên có thể nướng ánh kim 3D trực tiếp).* |
| **2** | **`icon_mode_free.png`** | `128 × 128` | `0 / 0 / 0 / 0` | Icon trên nút **`TỰ DO`** ở Home: song đao mã tấu bắt chéo trên 2 lá thẻ đối mặt, sắc kem–đồng nổi trên nền nút Ngọc. |
| **3** | **`icon_dice_random.png`** | `96 × 96` | `0 / 0 / 0 / 0` | Icon xúc xắc cho nút **`NGẪU NHIÊN`** ở khu Đối thủ. |
| **4** | **`icon_swap_sides.png`** | `96 × 96` | `0 / 0 / 0 / 0` | Icon mũi tên đổi bên `⇄` (hai màu đỏ/ngọc hoặc trắng kem) cho thẻ đang ở bên kia và hộp thoại xác nhận chuyển bên. |
| **5** | **`icon_back_arrow.png`** | `96 × 96` | `0 / 0 / 0 / 0` | Icon mũi tên quay lại dày sắc nét, đặt trên khung đồng `ui_feature_frame_bronze.png` ở góc trên trái màn Xếp đội hình. |
| **6** | **`ui_panel_side_enemy.png`** | `256 × 256` | `36 / 36 / 36 / 36` | Khung 9-slice khay nửa trên (**ĐỐI THỦ**): nền sơn mài `#141A21` + viền đồng mảnh + chỉ neon đỏ chu sa `#EB423D`. |
| **7** | **`ui_panel_side_player.png`** | `256 × 256` | `36 / 36 / 36 / 36` | Khung 9-slice khay nửa dưới (**PHE TA**): nền sơn mài `#141A21` + viền đồng mảnh + chỉ neon ngọc `#2EE6B8`. |
| **8** | **`ui_fighter_slot_frame.png`** | `256 × 256` | `28 / 28 / 28 / 28` | Khung ô chân dung đấu thủ dùng chung trong màn Xếp đội hình và lưới Chọn đấu thủ (viền đồng vát cạnh; không tint để giữ màu đồng, đổi viền trạng thái bằng overlay). |
| **9** | **`ui_fighter_slot_empty.png`** | `256 × 256` | `28 / 28 / 28 / 28` | Khung ô đấu thủ trống nét đứt + bóng người mờ cho trạng thái chưa chọn Đối thủ. |

---

## 5. Khác Biệt Nhỏ So Với Luồng Gốc Trong Brief & Lý Do

1. **Thanh trên màn Xếp đội hình chia 2 hàng gọn (`[Back] [ĐẤU TỰ DO]` ở hàng 1, `[Pill Tim] [Pill Tiền]` ở hàng 2):**
   - *Lý do:* Trên canvas hẹp `720 px`, đặt chung nút Quay lại + biển hộp đèn neon `ĐẤU TỰ DO` + 2 pill Tim & Tiền trên **cùng 1 hàng ngang** sẽ làm biển tiêu đề bị bóp nhỏ hoặc cắt chữ tiếng Việt. Tách 2 hàng (`74 px + 60 px`) vừa giữ đúng kích thước pill Tim/Tiền như Home, vừa giữ biển hộp đèn neon rộng rãi (`380 px`), mà tổng màn vẫn gọn trong `1600 px` không cần cuộn.
2. **Ẩn thẻ chưa sở hữu khỏi lưới chọn Phe Ta (chỉ hiện 1 dòng gợi ý cuối danh sách):**
   - *Lý do:* Tránh trùng lắp thị giác giữa 5 trạng thái khác nhau (đặc biệt là phân biệt thẻ "đang làm Đấu thủ" với thẻ "chưa sở hữu") và giữ sạch quy tắc không bán thẻ trong màn Tự do.
3. **Thay vì để cả 2 đấu thủ trống ở `03_free_setup_empty.png`, Phe Ta mặc định chọn sẵn Đầu Bự (còn 4 ô thẻ trống), Đối thủ trống hoàn toàn và nút `VÀO TRẬN` bị mờ:**
   - *Lý do:* Khớp đồng thời Quyết định #6 (*"mặc định là Đầu Bự"*) và yêu cầu nút `VÀO TRẬN` khóa mờ khi chưa chọn Đối thủ — giảm 1 thao tác thừa cho người chơi muốn đấu nhanh với Đầu Bự.

---

## 6. Bộ Sản Phẩm Trong `docs/concepts/free-mode/`

| File | Mô tả nội dung |
| :--- | :--- |
| `concept.md` | Tài liệu concept đầy đủ: luồng màn hình, quy tắc chọn thẻ/đấu thủ, kích thước px trên canvas `720 × 1600`, preset màu, danh sách sprite tái dùng & làm mới, điểm cần duyệt. |
| `index.html` | Prototype tương tác đầy đủ (khung `720 × 1600` co giãn vừa màn hình): bấm thử trọn luồng **Home (Mở / Khóa) → Xếp đội hình (Trống / Đủ / Ngẫu nhiên / Dùng đội hình / Xóa) → Chọn đấu thủ → Chọn thẻ (kèm xác nhận chuyển bên & giữ để xem chi tiết) → Kết quả Thắng/Thua → Mua tim khi hết tim**. |
| `01_home_modes.png` | Mockup Home đủ nút với cụm 2 chế độ **`CỐT TRUYỆN`** (Đỏ CTA) + **`TỰ DO`** (Ngọc) neo giữa đáy, giữ nguyên `NHÀ CỬA` vuông bên trái. *(Bản sinh ảnh gốc: `C:\Users\letua\.gemini\antigravity-cli\brain\da3bc434-ed45-42fc-9d4c-15ed3932ec7a\01_home_modes_1796481991626.jpg`)* |
| `02_home_modes_locked.png` | Mockup Home trước khi mở Tự do (giữa chuỗi tutorial, chưa xong tutorial Vũ khí): chỉ có **`CỐT TRUYỆN`**, nút `TỰ DO` ẩn hẳn. *(Bản sinh ảnh gốc: `C:\Users\letua\.gemini\antigravity-cli\brain\da3bc434-ed45-42fc-9d4c-15ed3932ec7a\02_home_modes_locked_1796481990276.jpg`)* |
| `03_free_setup_empty.png` | Mockup màn Xếp đội hình lúc mới vào: Đối thủ trống, Phe ta mặc định Đầu Bự + 4 ô thẻ trống, nút `VÀO TRẬN [♥ -1]` mờ Xám khóa. *(Bản sinh ảnh gốc: `C:\Users\letua\.gemini\antigravity-cli\brain\da3bc434-ed45-42fc-9d4c-15ed3932ec7a\03_free_setup_empty_1796482004200.jpg`)* |
| `04_free_setup_filled.png` | Mockup màn Xếp đội hình đủ 2 bên (Quạ Đen + 4 thẻ vs Đầu Bự + 4 thẻ), đầy đủ tổng chỉ số `Máu / Công / Giảm ST / Hồi máu`, nút `VÀO TRẬN [♥ -1]` Đỏ CTA sáng. *(Bản sinh ảnh gốc: `C:\Users\letua\.gemini\antigravity-cli\brain\da3bc434-ed45-42fc-9d4c-15ed3932ec7a\04_free_setup_filled_v2_1796482091309.jpg`)* |
| `05_card_picker.png` | Mockup bảng chọn thẻ Phe Ta (`CHỌN THẺ · PHE TA`), chỉ thẻ đã sở hữu, tab lọc 4 hệ, hiện đủ 4 trạng thái (Có thể chọn / Đang ở Phe Ta ✓ / Đang ở Đối Thủ / Đang làm Đấu thủ). *(Bản sinh ảnh gốc: `C:\Users\letua\.gemini\antigravity-cli\brain\da3bc434-ed45-42fc-9d4c-15ed3932ec7a\05_card_picker_v2_1796482347606.jpg`)* |
| `06_fighter_picker.png` | Mockup bảng chọn đấu thủ Phe Ta (`CHỌN ĐẤU THỦ · PHE TA`), lưới 14 nhân vật thật kèm Máu & Công và trạng thái đang ở Phe Ta / Đối Thủ / Thẻ đồng đội. *(Bản sinh ảnh gốc: `C:\Users\letua\.gemini\antigravity-cli\brain\da3bc434-ed45-42fc-9d4c-15ed3932ec7a\06_fighter_picker_v3_1796482382467.jpg`)* |
| `07_free_result.png` | Mockup ghép cạnh nhau Popup **Thắng** & **Thua** chế độ Tự do, có thưởng tiền giấy và 3 nút `ĐẤU LẠI [♥ -1]`, `ĐỔI ĐỘI HÌNH`, `VỀ HOME`. *(Bản sinh ảnh gốc: `C:\Users\letua\.gemini\antigravity-cli\brain\da3bc434-ed45-42fc-9d4c-15ed3932ec7a\07_free_result_fixed_1796482315892.jpg`)* |
| `08_new_sprites.png` | Bảng xem trước toàn bộ 9 sprite cần làm mới (`badge_vs_emblem`, `icon_mode_free`, `icon_dice_random`, `icon_swap_sides`, `icon_back_arrow`, khung 9-slice 2 phe, khung đấu thủ). *(Bản sinh ảnh gốc: `C:\Users\letua\.gemini\antigravity-cli\brain\da3bc434-ed45-42fc-9d4c-15ed3932ec7a\08_new_sprites_1796482280520.jpg`)* |

---

## 7. Các Điểm Còn Cần Người Dùng Chọn / Xác Nhận

1. **Màu nút `TỰ DO` ở Home:** Duyệt dùng **Preset Ngọc (`btn_confirm_jade`)** viền đồng, hay muốn đổi sang một biến thể khác (ví dụ Xám đồng ánh xanh thép riêng cho chế độ phụ)?
2. **Vũ khí & Trang phục khi đổi Đấu thủ Phe Ta khác Đầu Bự:** Khi người chơi đổi Đấu thủ Phe Ta từ Đầu Bự sang nhân vật khác (ví dụ Trần Hạo Nam hoặc Cửu Ca), có **vẫn cộng chỉ số Vũ khí + Trang phục đang trang bị** của người chơi (như giả định hiện tại), hay **chỉ cộng cho Đầu Bự** (nhân vật khác dùng chỉ số gốc `CharacterData` để giữ cân bằng)?
3. **Nút `XÓA` ở khu Đối thủ:** Nên xóa **chỉ 4 thẻ** (giữ nguyên Đấu thủ Đối thủ), hay xóa **cả Đấu thủ lẫn 4 thẻ** để dọn trắng 1 chạm?
4. **Hành vi bấm nhân vật đang làm Đấu thủ bên kia trong `Bảng chọn đấu thủ`:** Nên **hoán đổi 2 đấu thủ với nhau** (1 chạm kèm xác nhận), hay **chặn không cho chọn** và yêu cầu đổi bên kia trước?
5. **Thưởng trận Tự do & Chống farm tiền quá dễ:** Người chơi có thể chọn Đối thủ yếu (VD `Tên Đầu Xoăn · 55 HP · 6 Công`, 0 thẻ) để đánh rất nhanh lấy tiền. Có cần **tính tiền thưởng theo tổng sức mạnh đội Đối thủ** (đối thủ càng mạnh / càng nhiều thẻ thì thưởng càng cao), hay giữ mức thưởng cố định cho mọi trận Tự do?
6. **Nút `XEM QC x2` trên Popup Thắng Tự do:** Có giữ nút Tím **`XEM QC x2`** (nhân đôi tiền thưởng) giống `GameWinPopup` cốt truyện không, hay chỉ giữ đúng 3 nút `ĐẤU LẠI`, `ĐỔI ĐỘI HÌNH`, `VỀ HOME`?
7. **Thẻ chưa sở hữu ở `Bảng chọn thẻ · Phe ta`:** Chốt phương án **ẩn khỏi lưới + 1 dòng gợi ý cuối danh sách** như concept, hay muốn **hiện mờ ở cuối lưới** kèm nhãn `"Chiêu mộ ở ĐỘI HÌNH"`?
