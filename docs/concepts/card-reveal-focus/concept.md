# Concept Màn Mở Thẻ Đồng Đội — Thẻ Lớn Hơn & Bay Ra Giữa Màn Hình (Focus Reveal)

> **Đã chốt khi triển khai (2026-12-04), khác concept gốc ở các điểm sau:**
> - Bố cục 3 thẻ: `2 + 1` (`264×384`); bỏ khung panel `660×760` (nền tối toàn màn, shield alpha `0.9`).
> - Banner khi focus: **bỏ chip bang hội**, chỉ còn chip hệ + tên (viết hoa) + pill hiệu ứng.
> - **`MỞ HẾT` không mở tuần tự nữa:** lật tất cả thẻ còn úp **tại chỗ cùng lúc** (lệch `0.06s`), giống nút Back. Chỉ khi **chạm từng thẻ** thì thẻ mới bay ra giữa (mục 5.2, giữ `1.35s`). Các mục 5.3 và hold `1.10s` của chuỗi tuần tự không dùng.
> - Chạm thẻ úp khác khi đang focus: thẻ hiện tại về chỗ và **mở tiếp thẻ vừa chạm, chỉ khi thẻ đang focus đã lật và hiện được ≥ `1s`**; chạm sớm hơn bị bỏ qua. Chạm chỗ khác (hoặc chính thẻ đang focus) sau `0.3s` thì cho thẻ về chỗ sớm.
> - Toàn bộ layout + lớp focus dựng bằng code trong `TeammateCardRewardController` (không sửa prefab/builder). Ảnh chạy thử: `play-test/`.

> **Prototype tương tác:** Mở [index.html](./index.html) trên trình duyệt (khung mobile tỉ lệ chuẩn `720×1600`, hỗ trợ chuyển `1 / 2 / 3 thẻ`, so sánh bố cục `2+1` vs `1 hàng`, chạm mở từng thẻ, `MỞ HẾT` tuần tự, chạm skip, phím `Esc`/Back và `0.25× Slow-Mo`).
>
> **Ảnh mockup tham chiếu (`720×1600`):**
> - [01_layout_3_cards.png](./01_layout_3_cards.png) — 3 thẻ úp kích thước mới (`264×384`, bố cục `2+1`) + nút `MỞ HẾT`
> - [02_focus_center.png](./02_focus_center.png) — Thẻ đang focus giữa màn hình (`416×606`) sau khi lật + Info Banner + nền tối 80%
> - [03_all_revealed.png](./03_all_revealed.png) — Đã lật hết 3 thẻ (ô Bộ sưu tập không chữ + hiệu ứng dưới thẻ) + nút `XẾP ĐỘI HÌNH`
> - [04_layout_1_2_cards.png](./04_layout_1_2_cards.png) — So sánh bố cục 1 thẻ (`340×496`) và 2 thẻ (`296×432`)

---

## 1. Mục tiêu thiết kế & Hiện trạng cần khắc phục

- **Hiện trạng (`TeammateCardRewardScreen`):**
  - Canvas tham chiếu `720 × 1600` (dọc, `Screen Space - Overlay`, uGUI + DOTween), nhưng toàn bộ nội dung đang bị gom trong panel giữa `660 × 760` (chưa tới 48% chiều cao màn hình).
  - Thẻ gốc `184 × 268`, khi 3 thẻ bị `scale 0.88` xuống còn **`~162 × 236 px`** → quá nhỏ, nhân vật trên mặt thẻ (vốn là ô Bộ sưu tập chỉ có chân dung + viền neon) không đủ nổi bật.
  - Khi mở thẻ, thẻ lật tại chỗ; bấm `MỞ HẾT` lật nối tiếp nhanh (`stagger 0.16s`) khiến người chơi chưa kịp nhận diện từng đồng đội mới vừa chiêu mộ.
- **Mục tiêu mới:**
  1. **Tăng mạnh kích thước thẻ** ở cả 1, 2, 3 thẻ bằng cách **bỏ hộp panel 660×760** sang bố cục **toàn màn hình thoáng (Full-Stage Overlay)**.
  2. **Tạo điểm nhấn khoảnh khắc mở thẻ (Center Focus):** thẻ được chọn bay ra giữa màn hình phóng lớn (`416 × 606 px`), lật 3D kèm burst màu hệ, giữ **1.10s–1.35s** kèm bảng tên + hệ + hiệu ứng ngắn ngay bên dưới cho người chơi ngắm rõ, rồi bay về đúng ô của mình.
  3. **`MỞ HẾT` tuần tự:** từng thẻ lần lượt bay ra giữa → lật → giữ ngắm → về chỗ, không lật đồng loạt nữa.
  4. **Kiểm soát nhịp & bỏ qua linh hoạt:** tổng thời gian `MỞ HẾT` 3 thẻ giữ ở mức **`6.44s`** (sẵn sàng bấm Nhận ở **`6.80s`**), đồng thời hỗ trợ **chạm để về chỗ sớm / sang thẻ tiếp** và **nút Back để lật nhanh toàn bộ**.

---

## 2. Kích thước thẻ & Bố cục trên Canvas `720 × 1600`

### 2.1. Phân vùng màn hình (Bỏ khung panel `660 × 760`)

Thay vì nhốt thẻ trong hộp `660 × 760`, màn `TeammateCardRewardScreen` dùng **nền tối toàn màn hình** (`#060A15`, alpha `0.90` + quầng sáng tâm dịu + lưới cyber rất nhẹ). Lợi ích:
- Giải phóng **`910 px`** chiều cao cho vùng thẻ (`y: 290 → 1200`), tăng diện tích thẻ lên **2.5× – 2.65×**.
- Khi thẻ bay ra giữa màn hình để focus, cảm giác hoàn toàn tự nhiên, không bị cảm giác "nhảy ra khỏi viền hộp".

| Vùng trên Canvas `720 × 1600` | Tọa độ Y (từ đỉnh) | Chiều cao | Nội dung |
| :--- | :--- | :--- | :--- |
| Safe Top | `0 → 110` | `110 px` | Chừa notch / thanh trạng thái |
| **Header** | `110 → 265` | `155 px` | Tiêu đề `"CHIÊU MỘ ĐỒNG ĐỘI MỚI!"` / `"ĐỒNG ĐỘI MỚI GIA NHẬP!"` (`36px`), đường neon mảnh, dòng phụ (`22px`) |
| **Cards Stage** | `280 → 1210` | `930 px` | Hàng/cụm thẻ + dòng mô tả hiệu ứng dưới mỗi thẻ (và mô tả nhân vật khi 1 thẻ) |
| **Bottom Action** | `1245 → 1455` | `210 px` | Nút chính `440 × 86 px` (`MỞ HẾT` màu cam `#ED8C29` → đổi sang `XẾP ĐỘI HÌNH` / `ĐÓNG` / `MỞ TIẾP (n)` màu xanh cyan) + gợi ý nhỏ phía dưới |
| Safe Bottom | `1455 → 1600` | `145 px` | Chừa thanh điều hướng cử chỉ mobile |

### 2.2. Kích thước thẻ đề xuất (tỉ lệ chuẩn `1 : 1.455` khớp thẻ Bộ sưu tập)

| Chế độ | Kích thước thẻ (px) | So với hiện tại | Bố cục đề xuất | Khoảng cách & Mô tả hiệu ứng |
| :--- | :--- | :--- | :--- | :--- |
| **1 thẻ** | **`340 × 496`** | Hiện `217 × 316`<br>(**+57% rộng**, diện tích **×2.46**) | 1 thẻ căn giữa sân khấu | Tâm thẻ tại `(0, +65)` so với tâm màn hình. Dưới thẻ: dòng hiệu ứng nổi bật (`w: 540px`, `26px`) + dòng mô tả cốt truyện (`w: 580px`, `22px`, tối đa 2 dòng). |
| **2 thẻ** | **`296 × 432`** | Hiện `184 × 268`<br>(**+61% rộng**, diện tích **×2.59**) | 1 hàng ngang 2 thẻ cân đối | Gap ngang **`36 px`** → tổng rộng `628 px` (lề mỗi bên `46 px`). Dưới mỗi thẻ có dòng hiệu ứng riêng (`w: 290px`, `21px`, tối đa 2 dòng). |
| **3 thẻ *(Khuyến nghị: 2+1)*** | **`264 × 384`** | Hiện `162 × 236`<br>(**+63% rộng**, diện tích **×2.65**) | **Kim tự tháp ngược `2 + 1`**<br>*(Hàng trên 2 thẻ, hàng dưới 1 thẻ giữa)* | Hàng trên: 2 thẻ, gap ngang **`44 px`** (tổng rộng `572 px`, lề mỗi bên `74 px`). Hàng dưới: 1 thẻ căn giữa. Khoảng cách dọc giữa 2 hàng thẻ **`84 px`** (chừa trọn `58 px` cho text hiệu ứng của hàng trên + `26 px` đệm thoáng). Tổng cao cụm = `896 px`, nằm gọn trong vùng `930 px`. |
| **3 thẻ *(Phương án B: 1 hàng)*** | **`212 × 308`** | Hiện `162 × 236`<br>(**+31% rộng**, diện tích **×1.71**) | 1 hàng ngang 3 thẻ *(giữ nguyên `HorizontalLayoutGroup`)* | Gap ngang **`18 px`** → tổng rộng `672 px` (lề mỗi bên `24 px`). Nhỏ hơn `2+1` khoảng 20% và text hiệu ứng dưới thẻ hẹp (`206 px`, dễ rớt 3 dòng), nhưng ít sửa cấu trúc container hơn. |
| **Thẻ Focus (giữa màn hình)** | **`416 × 606`** | Mới | Nổi trên `FocusOverlayLayer`, tâm ở `(0, +90)` | Chiếm **57.8%** chiều rộng màn hình — đủ lớn để tôn trọn nét vẽ nhân vật mà vẫn chừa đủ khoảng bên dưới cho **Focus Info Banner** và không gian nổ hạt 4 phía. |

> **Khuyến nghị chốt bố cục 3 thẻ:** Chọn **`2 + 1` (`264 × 384 px`)**. Lý do: màn hình dọc `720 × 1600` rất dư chiều cao nhưng hẹp chiều ngang; xếp `2+1` giúp mỗi thẻ to vượt trội (**+63% rộng**), không bị che mép như xếp quạt, và dòng hiệu ứng dưới mỗi thẻ có `264 px` chiều ngang để đọc gọn trong 1–2 dòng. *(Có thể bật thử nút chuyển `2+1 / 1 hàng` ngay trong [index.html](./index.html) để so sánh trực quan).*

### 2.3. Mặt trước thẻ, Màu hệ & Focus Info Banner

- **Mặt trước thẻ trong hàng (giống ô Bộ sưu tập):** chỉ gồm ảnh nhân vật trong khung viền bo tròn `16 px` phát sáng màu hệ + nền gradient tối nhẹ + badge **`NEW`** (đỏ `#F53847`, chữ vàng `#FFF5B8`) ở góc trên trái nếu là thẻ lần đầu nhận. **Không in chữ đè lên mặt thẻ.**
  - **Tấn Công (`Attack`):** `#EB423D` (đỏ crimson)
  - **Phòng Thủ (`Defender`):** `#33B8F5` (xanh cyan)
  - **Hồi Máu (`HealOnMatch` / `HealOverTime`):** `#5CF285` (xanh lá neon)
- **Mặt sau thẻ:** giữ phong cách neon tối (nền navy đậm `#0D1429`, khung mạch điện mờ, emblem trung tâm phát sáng cyan `#6BF0FF`, dòng `"CHẠM ĐỂ LẬT"` nhấp nháy nhẹ ở đáy).
- **Focus Info Banner (chỉ hiện khi thẻ đang focus ở giữa màn hình):**
  - Đặt ngay dưới thẻ focus (`y ≈ 1040 → 1225`, tức `anchoredPosition.y ≈ -330` tính từ tâm màn hình), tách biệt khỏi mặt thẻ để không che chân dung.
  - Gồm 3 tầng gọn gàng:
    1. **Chip hệ & bang hội:** pill màu hệ (vd `TẤN CÔNG • HỒNG HƯNG` / `PHÒNG THỦ • ĐÔNG ANH` / `HỒI MÁU • HỒNG HƯNG`).
    2. **Tên nhân vật:** chữ lớn `42 px` đậm, màu vàng kim gradient (`#FFF4C4 → #F7C948`) đồng bộ màn xem thẻ lớn Bộ sưu tập (`02_card_view.png`).
    3. **Hiệu ứng ngắn:** pill bán trong suốt viền màu hệ (vd `Tăng +2 Công`, `Giảm 5 sát thương mỗi đòn địch`, `Hồi 1–3 máu mỗi lần ăn ô`).

---

## 3. Quyết định thứ tự: Bay ra giữa RỒI mới lật

**Quyết định khuyến nghị:** **Bay ra giữa khi còn úp → Tích lực + Lật tại giữa màn hình → Giữ ngắm → Bay về chỗ.**

So sánh với phương án ngược lại (*Lật tại chỗ rồi mới bay ra*):

| Tiêu chí | Bay ra giữa rồi mới lật *(Khuyến nghị)* | Lật tại chỗ rồi bay ra |
| :--- | :--- | :--- |
| **Đỉnh cảm xúc (Climax)** | Khoảnh khắc 90° đổi mặt + flash + nổ hạt diễn ra ngay **tâm màn hình ở cỡ `416×606`** → hiệu ứng bất ngờ đạt 100%. | Người chơi đã thấy mặt nhân vật ở kích thước nhỏ tại góc màn hình rồi mới phóng to → bị "hụt" cảm giác mở quà. |
| **Không gian VFX** | Shockwave ring + 14 tia sáng + 24 hạt sparks bung trọn vẹn 360° ở giữa màn hình, không bị cạnh trái/phải cắt mất. | Thẻ nằm sát mép trái/phải nên một nửa burst bị cắt ra ngoài màn hình. |
| **Điểm nhìn mắt** | Mắt đuổi theo thẻ úp vào tâm (`0.26s`) → khóa chặt vào tâm cho cả pha lật và đọc tên/hiệu ứng bên dưới. | Mắt phải nhìn ở góc để xem lật, rồi lại dịch sang tâm màn hình để đọc. |
| **Xử lý chạm Skip** | Rất sạch: chạm trước 90° sẽ lật ngay tại tâm (không bỏ lỡ mặt thẻ); chạm sau 90° sẽ cho về chỗ sớm. | Dễ gây rối khi người chơi chạm giữa chừng lúc thẻ đã lật nhưng chưa kịp bay ra giữa. |

---

## 4. Trạng thái lớp nền & các thẻ khác khi đang Focus

Khi 1 thẻ đang ở trạng thái Focus trên `FocusOverlayLayer`:
- **`FocusBackdrop`:** tấm nền đen xanh `#03060D`, tween `alpha: 0 → 0.80` trong `0.22s` (`Ease.OutQuad`), `raycastTarget = true` để bắt cú chạm bỏ qua.
- **`FocusAmbientGlow`:** quầng sáng tròn phía sau thẻ focus (`680 × 680 px`). Trong pha F1–F2 mang màu tích lực cyan `#6BF0FF` (`alpha 0.25 → 0.55`); tại khoảnh khắc 90° đổi ngay sang **màu hệ của thẻ** (`alpha 0.72 → 0.42` thở nhẹ trong pha Hold).
- **Các thẻ khác trong `CardsStage`:** giảm `CanvasGroup.alpha` về `0.35` và `localScale` về `0.92` (`0.22s`, `Ease.OutQuad`) — tạo chiều sâu tương phản mà **không cần shader blur** (tiết kiệm GPU mobile).
- **Header & nút `MỞ HẾT`:** giảm `alpha` về `0.20` và tạm tắt `blocksRaycasts` trong suốt lúc focus để tập trung hoàn toàn vào thẻ trung tâm.
- **Lưu ý riêng cho chuỗi `MỞ HẾT`:** giữ nguyên `FocusBackdrop` ở `alpha 0.80` và các thẻ khác ở trạng thái mờ xuyên suốt thẻ 1 → thẻ 2 → thẻ 3; chỉ fade tắt `FocusBackdrop` khi **thẻ cuối cùng** bắt đầu bay về chỗ (tránh màn hình chớp tối-sáng liên tục 3 lần).

---

## 5. Timeline Beat-by-Beat (Số giây & DOTween Easing)

### 5.1. Pha mở màn (Intro Fly-In — kế thừa concept cũ)

| Beat | Mốc (3 thẻ) | Thời lượng | Chuyển động | DOTween Easing |
| :--- | :--- | :--- | :--- | :--- |
| **Beat 0** | `0.00s → 0.22s` | `0.22s` | Nền tối fade `0 → 1`. Header trượt nhẹ `y: +24 → 0`, `scale 0.94 → 1.0`, đường line neon giãn `scaleX 0 → 1`. | `Ease.OutQuad` / `Ease.OutCubic` |
| **Beat 1** | `0.08s → 0.44s` | `0.24s` / thẻ<br>*(stagger `0.06s`)* | Thẻ úp mặt bay từ dưới lên (`y: -140 → 0`), `scale 0.62 → 1.0`, nghiêng nhẹ `±6° → 0°`, fade `0 → 1`. Hoàn tất ở `0.44s` → bật chữ `"CHẠM ĐỂ LẬT"` nhấp nháy + hiện nút `MỞ HẾT` (`0.22s`). | `Ease.OutCubic` (pos)<br>`Ease.OutBack(1.1)` (scale) |

### 5.2. Chu kỳ Focus & Lật của 1 thẻ (Single Card Reveal Cycle)

> Tách thời lượng **Giữ ngắm (`Hold`)** làm 2 mức gọn tay:
> - **Chạm mở từng thẻ (Manual):** `Hold = 1.35s` (tổng thời gian ngắm mặt thẻ sau khi qua 90° = `0.23s + 1.35s = 1.58s`).
> - **`MỞ HẾT` tuần tự (Auto Queue):** `Hold = 1.10s` (tổng thời gian ngắm mặt thẻ = `1.33s`) + gối đầu `0.08s` khi chuyển sang thẻ kế tiếp.

| Beat | Tên nhịp | Mốc (từ lúc bắt đầu thẻ) | Thời lượng | Chuyển động & Hiệu ứng | DOTween Easing |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **F1** | **Bay ra giữa (Fly-to-Center)** | `0.00s → 0.26s` | `0.26s` | Re-parent `Mover` sang `FocusCardAnchor` (giữ world pos). Bay về tâm `(0, +90)`, phóng lên `focusScale` (`416×606`), xoay về `0°`. Ẩn `"CHẠM ĐỂ LẬT"`. Bật `FocusBackdrop` (`0 → 0.80`) & làm mờ/thu nhỏ (`0.92`) các thẻ còn lại. | `Ease.OutCubic` (pos)<br>`Ease.OutBack(1.15)` (scale)<br>`Ease.OutQuad` (dim) |
| **F2** | **Tích lực tại tâm (Charge)** | `0.26s → 0.44s` | `0.18s` | Nâng nhẹ `y: +12px`, `scale ×1.04`, rung tăng dần (`DOShakeRotation ±4.8°`, `vibrato: 24`), viền/lõi mặt sau sáng gắt màu `#6BF0FF` (`alpha → 1.0`), `FocusAmbientGlow` tụ sáng. | `Ease.OutQuad` (lift/scale)<br>`Ease.InQuad` (glow) |
| **F3a** | **Lật nửa đầu (0° → 90°)** | `0.44s → 0.57s` | `0.13s` | `Flipper.DOScaleX(0f, 0.13f)`, nhấc thêm `+8px`, `scale ×1.09`, dừng rung (`rotZ = 0°`). | `Ease.InCubic` (scaleX)<br>`Ease.OutQuad` (scale/lift) |
| **Mid** | **Đổi mặt 90° + Burst** | **`0.57s`** | `0.00s` | Ẩn `CardBack`, bật `CollectionTile` (mặt trước không chữ). Flash trắng toàn mặt thẻ (`0.78 → 0` trong `0.11s`). Nổ **2 Shockwave Ring + 14 Radial Rays + 24 Sparks** đúng màu hệ (`#EB423D` / `#33B8F5` / `#5CF285`) trên `FocusFxBack` & `FocusFxFront`. Đổi màu `FocusAmbientGlow` theo hệ + rung nhẹ màn (`±5px`, `0.14s`). | Callback tức thời |
| **F3b** | **Lật nửa sau & Hãm đà (90° → 180°)** | `0.57s → 0.80s` | `0.23s` | `Flipper.DOScaleX(1f, 0.23f)` có overshoot đàn hồi, `Mover` đáp gọn về `focusScale` và vị trí `(0, +90)`. | `Ease.OutBack(1.55)` (scaleX)<br>`Ease.OutCubic` (pos)<br>`Ease.OutBack(1.25)` (scale) |
| **F4** | **Shine + Badge `NEW` + Info Banner** | `0.65s → 1.01s` | Shine `0.36s`<br>NEW `0.22s`<br>Info `0.24s` | Vệt sáng chéo quét qua mặt thẻ (`0.65s`). Badge **`NEW`** bung lò xo góc trên trái (`0.69s`). **Focus Info Banner** (Chip Hệ + Tên nhân vật + Hiệu ứng ngắn) trượt lên `y: -24 → 0` & fade `0 → 1` (`0.67s`). | `Ease.OutQuad` (shine)<br>`Ease.OutBack(2.2)` (`NEW`)<br>`Ease.OutCubic` (info) |
| **F5** | **Giữ ngắm (Hold Showcase)** | Manual: `0.80s → 2.15s`<br>`MỞ HẾT`: `0.80s → 1.90s` | **Manual: `1.35s`**<br>**`MỞ HẾT`: `1.10s`** | Thẻ lơ lửng dịu (`y: ±5px`, chu kỳ `1.5s`), viền neon + quầng sáng nền thở nhịp màu hệ. Hiện dòng gợi ý mờ `"Chạm để tiếp tục"` ở đáy màn hình. | `Ease.InOutSine` (loop `Yoyo`) |
| **F6** | **Bay về vị trí trong hàng (Return-to-Slot)** | Manual: `2.15s → 2.45s`<br>`MỞ HẾT`: `1.90s → 2.20s` | **`0.30s`**<br>*(khi skip: `0.20s`)* | Ẩn nhanh **Focus Info Banner** (`0.14s`). Tween `Mover` về đúng tọa độ & tỉ lệ của `Slot` gốc. Nếu là thẻ lẻ hoặc thẻ cuối của `MỞ HẾT`: tắt `FocusBackdrop` (`0.80 → 0`), trả các thẻ khác về `scale 1.0` & `alpha 1.0`. Khi đáp: re-parent `Mover` về `Slot`, nhún đáp nhẹ (`1.0 → 0.96 → 1.0`, `0.10s`), fade hiện dòng hiệu ứng dưới thẻ (`0.20s`), vào Idle float/glow. | `Ease.InOutCubic` (pos/scale)<br>`Ease.OutQuad` (fade)<br>`Ease.OutQuad` (settle) |

### 5.3. Tổng thời gian chuỗi `MỞ HẾT` (Tuần tự, không bỏ qua)

| Số thẻ còn úp | Thẻ 1 | Thẻ 2 *(gối đầu `0.08s`)* | Thẻ 3 *(gối đầu `0.08s`)* | Đáp xong hết | Nút Nhận sẵn sàng |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **1 thẻ** | `0.00s → 2.20s` | — | — | **`2.20s`** | **`2.56s`** |
| **2 thẻ** | `0.00s → 2.20s` | `2.12s → 4.32s` | — | **`4.32s`** | **`4.68s`** |
| **3 thẻ** | `0.00s → 2.20s` | `2.12s → 4.32s` | `4.24s → 6.44s` | **`6.44s`** | **`6.80s`** |

- **Đánh giá nhịp độ:** `6.44s` cho 3 thẻ tuần tự (tính từ lúc bấm `MỞ HẾT`) đảm bảo **mỗi nhân vật được ngắm trọn vẹn `1.33s`** (sau khi lật xong), không bị vội vàng nhưng cũng dưới ngưỡng `7s`. Nếu người chơi chạm skip từng thẻ sau khi nhìn mặt (`~0.75s`/thẻ), toàn bộ 3 thẻ hoàn tất chỉ trong **`~2.5s`**.

---

## 6. Cơ chế Bỏ qua (Skip), Nút Back & Tương tác chéo

### 6.1. Chạm màn hình khi đang Focus (Tap-to-Advance)

> **Anti-accidental-tap guard:** Bỏ qua cú chạm trong **`0.18s` đầu** của pha F1 để tránh double-tap lúc vừa bấm mở thẻ làm nhảy mất hoạt ảnh bay lên.

| Thời điểm chạm trên `FocusBackdrop` | Hành vi xử lý |
| :--- | :--- |
| **Pha F1 – F3a (`0.18s → 0.57s`)** *(Chưa qua điểm lật 90°)* | **Nhảy tới ngay trạng thái đã lật tại tâm:** đặt thẻ ở `(0, +90)` `focusScale`, đổi ngay mặt trước (`SwapToFront`), kích burst mini + hiện ngay **Focus Info Banner** + badge `NEW`, chuyển sang pha **Hold** (rút ngắn nhẹ còn `0.95s` để chờ tap kế tiếp). Người chơi không bao giờ bị lỡ mặt nhân vật vừa mở. |
| **Pha F3b – F5 (`0.57s → hết Hold`)** *(Thẻ đã mở mặt, đang giữ ngắm)* | **Cho về chỗ sớm ngay lập tức:** kết thúc Hold, chạy pha **F6 rút gọn (`0.20s`)**. Nếu đang ở chuỗi `MỞ HẾT`, thẻ tiếp theo bay ra giữa sau `0.14s`. |
| **Pha F6** *(Đang bay về chỗ)* | Tăng tốc `timeScale = 1.8f` cho pha bay về để cảm giác phản hồi tức thì, không cắt giật khung hình. |

### 6.2. Khi chưa lật hết mà người chơi chạm VÀO THẺ KHÁC trong lúc đang Focus

Khi 1 thẻ đang ở giữa màn hình, `FocusBackdrop` phủ toàn màn hình (`raycastTarget = true`) phía trên `CardsStage`. Có 2 cách xử lý cho trường hợp người chơi chạm đúng vị trí 1 thẻ úp khác phía sau:

- **Phương án 1 *(Khuyến nghị — Mặc định trong prototype)*: Ưu tiên hoàn tất thẻ đang Focus.**
  - Mọi cú chạm lên `FocusBackdrop` (bất kể tọa độ) đều thực hiện **Tap-to-Advance** ở mục 6.1 (cắt Hold → cho thẻ hiện tại bay về nhanh `0.20s`). Sau khi thẻ về chỗ xong, người chơi chạm thẻ tiếp theo.
  - *Lý do:* Khi nền tối 80%, đa số người chơi chạm bất kỳ đâu để "tiếp tục"; nếu tự động mở luôn thẻ nằm sau ngón tay rất dễ gây bấm nhầm ngoài ý muốn.
- **Phương án 2 *(Tùy chọn)*: Smart Queue khi chạm trúng thẻ úp khác (chỉ áp dụng chế độ mở tay).**
  - Dùng `RectTransformUtility.RectangleContainsScreenPoint` kiểm tra xem tọa độ chạm có rơi trúng 1 thẻ úp khác không; nếu có, lập tức cho thẻ hiện tại bay về (`0.20s`) và **tự động mở tiếp thẻ vừa chạm** sau `0.14s`.

### 6.3. Hành vi Nút Back (`IKeyBack` / Android Back)

> **Guard đầu màn hình:** Bỏ qua Back trong `0.15s` đầu khi màn mới hiện.

1. **Khi chưa mở hết thẻ (hoặc đang chạy chuỗi Focus / `MỞ HẾT`):**
   - **Không** chạy `MỞ HẾT` tuần tự 6.4s (vì người bấm Back muốn đi nhanh).
   - Kích hoạt **`RevealAllImmediate()`**: dừng toàn bộ hàng đợi Focus, trả thẻ đang focus (nếu có) về thẳng `Slot` ở mặt trước, lật nhanh đồng loạt các thẻ còn úp tại chỗ kèm 1 đợt burst mini nhẹ, hiện toàn bộ chữ hiệu ứng dưới thẻ và hiện ngay nút Nhận (`XẾP ĐỘI HÌNH` / `ĐÓNG` / `MỞ TIẾP (n)`).
2. **Khi toàn bộ thẻ đã lật xong (`m_canClaim == true`):**
   - Gọi `OnClickClaim()` đóng màn / mở batch tiếp theo, giống hệt hành vi hiện tại.

### 6.4. Chạm thẻ ĐÃ LẬT sau khi về chỗ

- Khi không có thẻ nào đang focus, chạm vào bất kỳ thẻ nào đã lật mặt → mở **Collection Card Viewer** lớn (ảnh + tên + nút `i`, khớp `02_card_view.png`), kể cả khi các thẻ khác trong cùng lượt vẫn đang úp.

---

## 7. Ánh xạ kỹ thuật Unity uGUI + DOTween (`TeammateCardRewardController`)

### 7.1. Cấu trúc Hierarchy đề xuất

```text
TeammateCardRewardScreen (RectTransform stretch 720×1600)
├── ScreenBackdrop               (Image tối #060A15 alpha 0.90 + radial spotlight nhẹ)
├── SafeContent                  (RectTransform — chừa top/bottom safe area)
│   ├── HeaderGroup              (CanvasGroup: m_txtTitle, NeonLine, m_txtSubtitle)
│   ├── CardsStage               (CanvasGroup — quản lý bố cục 1 / 2 / 2+1)
│   │   ├── RowTop               (HorizontalLayoutGroup: Slot 0, Slot 1)
│   │   └── RowBottom            (HorizontalLayoutGroup: Slot 2 — chỉ bật khi count == 3)
│   ├── SingleDescription        (CanvasGroup — chỉ bật khi count == 1)
│   └── BottomActions            (CanvasGroup chứa BtnOpenAll & BtnClaim + TxtHint)
└── FocusOverlayLayer            (RectTransform stretch full — SIBLING CUỐI CÙNG)
    ├── FocusBackdrop            (Image #03060D alpha 0→0.80 + Button bắt tap skip)
    ├── FocusAmbientGlow         (Image radial glow đổi màu theo hệ thẻ đang focus)
    ├── FocusFxBack              (RectTransform tại (0, +90) — Ring & Rays cỡ lớn)
    ├── FocusCardAnchor          (RectTransform tại (0, +90) — nhận rig.Mover khi focus)
    ├── FocusFxFront             (RectTransform tại (0, +90) — Sparks cỡ lớn phía trước)
    ├── FocusInfoBanner          (CanvasGroup tại (0, -330): TypeChip, NameTMP, EffectPill)
    └── FocusSkipHint            (CanvasGroup tại đáy: "Chạm để tiếp tục")
```

### 7.2. Quy tắc Re-parent `rig.Mover` an toàn (Không vỡ LayoutGroup, Không bị Mask cắt)

1. **Giữ `Slot` làm placeholder cố định:** Mỗi `CardSlot` giữ `RectTransform` cố định (kèm `LayoutElement` với `preferredWidth/Height` bằng kích thước thẻ: `340×496`, `296×432`, hoặc `264×384`). Khi `rig.Mover` rời khỏi `Slot`, `RowTop` / `RowBottom` không bị co lại hay nhảy vị trí.
2. **Đưa lên `FocusCardAnchor` không giật frame:**
   ```csharp
   // 1. Lưu lại vị trí & scale của slot tính trong hệ tọa độ của FocusCardAnchor
   Vector2 slotPosInFocus = FocusCardAnchor.InverseTransformPoint(
       rig.Slot.TransformPoint(rig.BasePos));
   float slotScaleInFocus = rig.Slot.lossyScale.x / FocusCardAnchor.lossyScale.x;
   float focusScale = FocusCardWidth / rig.Size.x; // 416f / slotWidth

   // 2. Re-parent sang lớp trên cùng (ngoài mọi LayoutGroup & Mask)
   rig.Mover.SetParent(FocusCardAnchor, worldPositionStays: true);
   rig.Mover.SetAsLastSibling();

   // 3. Bay ra giữa & phóng to (F1)
   seq.Insert(0f, rig.Mover.DOAnchorPos(Vector2.zero, 0.26f).SetEase(Ease.OutCubic));
   seq.Insert(0f, rig.Mover.DOScale(focusScale, 0.26f).SetEase(Ease.OutBack, 1.15f));
   ```
3. **Lật bằng `DOScaleX` như cũ:**
   - Vẫn giữ hoàn toàn kiến trúc **`Screen Space - Overlay`** và `rig.Flipper.DOScaleX(0f → 1f)` (`InCubic` `0.13s` + `OutBack(1.55)` `0.23s`). Không cần thêm camera phụ hay thay đổi sorting của SS UI.
   - Tại điểm `Mid (0.57s)`: gọi `SpawnBurst` vào `FocusFxBack` / `FocusFxFront` với `strength = focusScale` để vòng shockwave, tia sáng và sparks nở tương xứng với thẻ lớn `416×606`.
4. **Trả về `Slot` sau pha F6:**
   ```csharp
   // Tính lại đích trước khi chạy F6 (an toàn nếu màn hình đổi tỉ lệ/SafeArea)
   Vector2 targetInFocus = FocusCardAnchor.InverseTransformPoint(
       rig.Slot.TransformPoint(rig.BasePos));
   float targetScale = rig.Slot.lossyScale.x / FocusCardAnchor.lossyScale.x;

   returnSeq.Insert(0f, rig.Mover.DOAnchorPos(targetInFocus, dur).SetEase(Ease.InOutCubic));
   returnSeq.Insert(0f, rig.Mover.DOScale(targetScale, dur).SetEase(Ease.InOutCubic));
   returnSeq.OnComplete(() =>
   {
       rig.Mover.SetParent(rig.Slot, worldPositionStays: false);
       rig.Mover.SetSiblingIndex(1); // nằm giữa FxBack (0) và FxFront (2)
       rig.Mover.anchoredPosition = rig.BasePos;
       rig.Mover.localScale = Vector3.one;
       rig.Mover.localEulerAngles = Vector3.zero;
   });
   ```
5. **Cleanup bắt buộc khi Skip / Back / `OnDestroy`:**
   - Luôn có biến `FlipRig m_focusedRig` và hàng đợi `Queue<FlipRig> m_focusQueue`.
   - Khi `RevealAllImmediate()` hoặc `OnDestroy()` được gọi: kill mọi tween focus, gọi `RestoreFocusedRigImmediate(m_focusedRig)` để trả `Mover` về `Slot` trước khi snap mặt trước hoặc hủy object.
   - Khi `m_focusedRig != null`, tạm chặn `OnTapCardFace` trên các thẻ đã lật phía sau (đã có `FocusBackdrop` chặn raycast, nhưng vẫn nên guard thêm trong code).

### 7.3. Gợi ý SFX (Tận dụng âm thanh sẵn có + mở rộng nhẹ)

| Mốc | Gợi ý SFX |
| :--- | :--- |
| F1 — Bay ra giữa | Whoosh nâng cao nhẹ (`pitch 1.05`) |
| F2 — Tích lực | Synth swell ngắn `0.18s` (cắt ngay nếu skip) |
| Mid 90° — Lật & Nổ | Snap/punch + hợp âm theo hệ (`Attack` trầm lực / `Defender` vang trong / `Heal` ấm sáng); tăng nhẹ pitch `+0.06` theo thứ tự thẻ khi `MỞ HẾT` |
| F6 — Bay về & Đáp | Whoosh ngược gọn + tiếng "tách" đáp slot nhẹ |
| Hiện nút Nhận | 2 nốt chuông xác nhận gọn |
