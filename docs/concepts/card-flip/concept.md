# Concept Hoạt Ảnh Lật Thẻ — Màn "CHIÊU MỘ ĐỒNG ĐỘI MỚI!"

> **Prototype tương tác:** Mở [index.html](./index.html) trực tiếp trên trình duyệt (khung mobile `405×720`, hỗ trợ chuyển `1 / 2 / 3 thẻ`, chế độ `Chạm lật tay`, `0.25× Slow-Mo` và âm thanh mô phỏng).

---

## 1. Mục tiêu thiết kế

- **Hiện trạng:** Thẻ đồng đội chỉ pop-in bằng `DOTween` (`scale 0 → 1`, `Ease.OutBack`, `0.28s`, stagger `0.14s`) + fade. Không có mặt sau thẻ, không có nhịp tích lực (anticipation), nên thiếu cảm giác "mở thưởng" và không tôn lên màu hệ (**Tấn Công `#EB423D`** / **Hỗ Trợ `#33B8F5`**).
- **Đề xuất:** Bổ sung vòng đời lật thẻ 6 nhịp (Bay vào úp mặt → Tích lực rung/phát sáng → Lật 3D đổi mặt tại 90° kèm nổ hạt theo hệ → Vệt sáng quét mặt thẻ + bật badge `NEW` → Trạng thái chờ nổi nhẹ + phát sáng viền → Nút nhận hiện ra).
- **Giới hạn nhịp độ mobile:** Toàn bộ chuỗi mở **3 thẻ hoàn tất trong `1.92s`** (đuôi hạt tắt hẳn ở `~2.10s`, dưới ngưỡng `2.2s`), vừa đủ kịch tính nhưng không gây sốt ruột khi người chơi nhận thưởng nhiều lần.

---

## 2. Timeline chi tiết theo từng Beat

### 2.1. Tổng thời lượng theo số lượng thẻ (Chế độ Tự động / Auto Stagger)

| Số thẻ | Mốc bắt đầu lật từng thẻ (`flipStart`) | Nút Nhận bắt đầu hiện | Hoàn tất (tương tác được) |
| :--- | :--- | :--- | :--- |
| **1 thẻ** | `0.34s` | `1.10s` | **`1.40s`** |
| **2 thẻ** | `0.34s`, `0.62s` (stagger `0.28s`) | `1.38s` | **`1.68s`** |
| **3 thẻ** | `0.34s`, `0.60s`, `0.86s` (stagger `0.26s`) | `1.62s` | **`1.92s`** (`~2.10s` hết đuôi VFX) |

### 2.2. Bảng Beat-by-Beat (chuẩn cho 3 thẻ)

| Beat | Tên nhịp | Thời điểm (3 thẻ) | Thời lượng | Chuyển động & Hiệu ứng | Easing (DOTween) |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **Beat 0** | **Nền & Tiêu đề** | `0.00s → 0.24s` | Nền `0.18s`<br>Tiêu đề `0.20s` | Dim nền tối neon (`alpha 0 → 1`). Tiêu đề `"CHIÊU MỘ ĐỒNG ĐỘI MỚI!"` trượt nhẹ `y: +18 → 0`, `scale 0.92 → 1.0`, đường line neon giãn từ tâm (`scaleX 0 → 1`). | `Ease.OutQuad` (nền)<br>`Ease.OutCubic` (tiêu đề) |
| **Beat 1** | **Bay vào úp mặt** | `0.08s → 0.44s`<br>*(stagger `0.06s`)* | `0.24s` / thẻ | Thẻ ở trạng thái **mặt sau (Card Back)** bay từ dưới lên (`y: -140 → 0`), `scale 0.62 → 1.0`, xoay nhẹ theo quạt (`±7° → 0°`), `alpha 0 → 1`. | `Ease.OutCubic` (vị trí)<br>`Ease.OutBack(1.1)` (scale) |
| **Beat 2** | **Tích lực (Anticipation)** | Từ `flipStart`<br>(`0.34s / 0.60s / 0.86s`) | `0.26s` / thẻ<br>*(Manual: `0.20s`)* | Thẻ nâng nhẹ (`y: 0 → +10px`, `scale 1.0 → 1.065`), rung lắc tăng dần (`rotZ ±3.8°`, `x ±2px`), viền & lõi emblem mặt sau sáng gắt lên kèm hạt năng lượng hút vào tâm thẻ. | `Ease.OutQuad` (lift & scale)<br>Rung tăng biên độ theo `u²` |
| **Beat 3a** | **Lật nửa đầu (0° → 90°)** | `flipStart + 0.26s` | `0.14s` / thẻ | Tăng tốc xoay trục Y `0° → 90°` (hoặc `scaleX 1 → 0`), đồng thời nhấc cao nhất hướng về camera (`y: +10 → +18px`, `scale 1.065 → 1.13`), triệt tiêu rung. | `Ease.InCubic` (góc lật)<br>`Ease.OutQuad` (lift/scale) |
| **Mid** | **Đổi mặt tại 90° + Burst** | `flipStart + 0.40s` | Tức thời (`0.00s`) | **Ẩn Mặt Sau, hiện Mặt Trước.** Bật flash trắng chớp nhanh trên mặt thẻ (`alpha 0.72 → 0` trong `0.09s`), kích hoạt **Burst Particle + Radial Rays + Shockwave Ring** đúng màu hệ (`#EB423D` / `#33B8F5`), và rung camera/container cực nhẹ (`±3px`, tắt trong `0.12s`). | Callback tức thời |
| **Beat 3b** | **Lật nửa sau & Hãm đà (90° → 180°)** | `flipStart + 0.40s` | `0.24s` / thẻ | Mặt trước xoay `-90° → 0°` có **overshoot** lố qua `~+11°` rồi hồi về `0°`. Thẻ đáp xuống (`y: +18 → 0`, `scale 1.13 → 1.0`) tạo độ nặng dứt khoát. | `Ease.OutBack(1.55)` (lật)<br>`Ease.OutCubic` (vị trí)<br>`Ease.OutBack(1.25)` (scale) |
| **Beat 4** | **Light Sweep (Shine) + Badge `NEW`** | Shine: `+0.50s`<br>NEW: `+0.54s`<br>*(tính từ `flipStart`)* | Shine `0.36s`<br>NEW `0.22s` | Vệt sáng chéo quét qua mặt thẻ từ trái trên xuống phải dưới (đã mask theo khung thẻ). Ngay sau đó badge **`NEW`** bung lò xo `scale 0 → 1`. | `Ease.OutQuad` (shine)<br>`Ease.OutBack(2.2)` (`NEW`) |
| **Beat 5** | **Idle sau khi mở** | `flipStart + 0.64s` | Lặp vô hạn | Pha mượt vào dao động nổi nhẹ (`y: ±4.5px`, chu kỳ `~2.6s`, lệch pha giữa các thẻ) + nhịp thở ánh sáng viền neon theo màu hệ. | `Ease.InOutSine` (loop `Yoyo`) |
| **Beat 6** | **Hiện nút Nhận** | `lastFlipStart + 0.76s`<br>*(3 thẻ: `1.62s`)* | `0.30s` | Nút `"NHẬN ĐỒNG ĐỘI"` trượt lên (`y: -24 → 0`), `scale 0.90 → 1.0`, `alpha 0 → 1`, mở `interactable = true` khi đạt ~40% tiến trình. | `Ease.OutBack(1.25)` (scale)<br>`Ease.OutCubic` (vị trí/fade) |

---

## 3. Ánh xạ sang Unity uGUI + DOTween

### 3.1. Vấn đề Perspective trên uGUI: So sánh 2 phương án

Trên Unity uGUI, Canvas mặc định **`Screen Space - Overlay`** (hoặc `Camera` ở chế độ Orthographic) chiếu trực giao — không có phối cảnh 3D. Nếu xoay `localEulerAngles.y` trực tiếp trên Overlay Canvas, thẻ không bị rút ngắn cạnh xa mà chỉ co ngang thuần túy giống hệt `scaleX = cos(θ)`.

| Tiêu chí | Phương án A: `ScaleX → 0 → 1` trên Overlay Canvas *(kèm `ScaleY` punch + Lift)* | Phương án B: Xoay `RotateY` trên `Screen Space - Camera` *(Perspective Camera, FOV 35°–40°)* |
| :--- | :--- | :--- |
| **Cảm giác 3D** | Tốt (85–90% hiệu quả). Vì pha lật chỉ `0.38s` kèm flash + burst tại điểm 90°, mắt người ít nhận ra thiếu phối cảnh hình thang. Có thể gắn thêm 1 script `BaseMeshEffect` nhỏ (~15 dòng) bóp đỉnh Y nhẹ khi gần 90° nếu muốn giả lập perspective gần như thật. | **Xuất sắc (100% 3D thật).** Cạnh tiến gần camera phồng nhẹ tự nhiên, đặc biệt rõ khi overshoot `+11°` ở Beat 3b và góc nghiêng nhẹ ở Beat 5 Idle. |
| **Hiệu ứng Particle UI** | Cần plugin như `Coffee.UIExtensions.UIParticle` hoặc render qua RenderTexture để hạt nằm xen giữa lớp sau/trước thẻ. | **Tự nhiên 100%:** Đặt `ParticleSystem` trực tiếp trên cùng UI Camera với `Sorting Order` hoặc trục `Z` lệch `±5` unit so với thẻ. |
| **Độ phức tạp & Rủi ro tích hợp** | **Rất thấp.** Không đổi kiến trúc Canvas, không sợ vỡ `SortingOrder` với các popup khác, không bị méo tỉ lệ màn hình dài (20:9 / notch), Raycast UI chuẩn tuyệt đối. | **Trung bình – Cao.** Cần 1 UI Camera phụ (`Depth` cao hơn, `Clear Flags: Depth only`, Layer riêng) nếu toàn bộ game đang dùng Overlay; cần canh `planeDistance` và cẩn thận Z-clipping với SafeArea / các thẻ kế bên khi xoay Y. |
| **Hiệu năng mobile** | Cực nhẹ, 0 camera phụ, không tốn thêm pass render. | Tốn thêm 1 pass Camera nhỏ (chấp nhận được trên mobile hiện đại, nhưng thêm chi phí bảo trì). |

#### Khuyến nghị (Recommendation)

- **Chọn Phương án A (`DOScaleX` + `ScaleY` Lift + Midpoint Flash)** làm phương án **triển khai chính ngay lập tức** nếu toàn bộ UI hiện tại của game đang chạy `Screen Space - Overlay` (hoặc Orthographic Camera chung). Lý do: thời lượng lật trên mobile rất nhanh (`0.14s + 0.24s`), cảm giác "đã tay" đến 80% từ **nhịp tích lực (Beat 2) + tốc độ tăng tốc `InCubic` + điểm nổ flash/burst tại 90° + độ nảy `OutBack`**, và phương án A đảm bảo không gây lỗi camera/sorting trên hàng chục tỉ lệ màn hình Android/iOS.
- **Chỉ nâng cấp lên Phương án B (`Screen Space - Camera`, Perspective `FOV = 35°`)** nếu màn Reward đã là một Popup/Scene tách riêng và team muốn tận dụng luôn `ParticleSystem` chuẩn của Unity mà không cần cài `UIParticle`.

### 3.2. Cấu trúc DOTween cho 1 thẻ (Phương án A — áp dụng trực tiếp)

> *Lưu ý:* Nếu dùng Phương án B, chỉ cần thay 2 dòng `DOScaleX` bằng `DOLocalRotate(new Vector3(0, 90, 0), ...)` và set `localEulerAngles = (0, -90, 0)` rồi `DOLocalRotate(Vector3.zero, ...)` tại callback đổi mặt.

```csharp
Sequence BuildCardFlipSequence(TeammateCardView card, float flipStart, int index)
{
    var seq = DOTween.Sequence();
    RectTransform mover = card.MoverRect;   // quản lý vị trí Y, scale, shake
    RectTransform flipper = card.FlipRect;  // quản lý scaleX (hoặc rotateY)

    // Beat 1: Fly-in úp mặt (0.24s)
    float flyStart = 0.08f + index * 0.06f;
    card.SetFaceDownImmediate();
    mover.anchoredPosition = new Vector2(0, -140f);
    mover.localScale = Vector3.one * 0.62f;
    card.CanvasGroup.alpha = 0f;

    seq.InsertCallback(flyStart, () => sfx.PlayDeal(index));
    seq.Insert(flyStart, mover.DOAnchorPosY(0f, 0.24f).SetEase(Ease.OutCubic));
    seq.Insert(flyStart, mover.DOScale(1f, 0.24f).SetEase(Ease.OutBack, 1.1f));
    seq.Insert(flyStart, card.CanvasGroup.DOFade(1f, 0.12f));

    // Beat 2: Tích lực - nâng thẻ, rung, sáng viền mặt sau (0.26s)
    seq.InsertCallback(flipStart, () => sfx.PlayCharge(index));
    seq.Insert(flipStart, mover.DOAnchorPosY(10f, 0.26f).SetEase(Ease.OutQuad));
    seq.Insert(flipStart, mover.DOScale(1.065f, 0.26f).SetEase(Ease.OutQuad));
    seq.Insert(flipStart, mover.DOShakeRotation(0.24f, new Vector3(0, 0, 5.5f), vibrato: 22, randomness: 45, fadeOut: false));
    seq.Insert(flipStart, card.BackChargeGlow.DOFade(1f, 0.26f).SetEase(Ease.InQuad));

    // Beat 3a: Nửa đầu lật 0° -> 90° (0.14s)
    float tFlip1 = flipStart + 0.26f;
    seq.Insert(tFlip1, flipper.DOScaleX(0f, 0.14f).SetEase(Ease.InCubic));
    seq.Insert(tFlip1, mover.DOAnchorPosY(18f, 0.14f).SetEase(Ease.OutQuad));
    seq.Insert(tFlip1, mover.DOScale(1.13f, 0.14f).SetEase(Ease.OutQuad));

    // Điểm giữa 90°: Đổi mặt + Flash + Burst Particle theo hệ + Rung nhẹ màn hình
    float tMid = tFlip1 + 0.14f;
    seq.InsertCallback(tMid, () => {
        card.SwapToFrontFace();
        card.PlayImpactFlash(0.09f);
        vfx.SpawnFlipBurst(card.transform.position, card.CardType); // #EB423D hoặc #33B8F5
        sfx.PlayFlipBurst(card.CardType, index);
        screenRoot.DOShakeAnchorPos(0.12f, strength: 4f, vibrato: 18);
    });

    // Beat 3b: Nửa sau 90° -> 180° + Overshoot/Settle (0.24s)
    seq.Insert(tMid, flipper.DOScaleX(1f, 0.24f).SetEase(Ease.OutBack, 1.55f));
    seq.Insert(tMid, mover.DOAnchorPosY(0f, 0.24f).SetEase(Ease.OutCubic));
    seq.Insert(tMid, mover.DOScale(1f, 0.24f).SetEase(Ease.OutBack, 1.25f));

    // Beat 4: Light Sweep (Shine) + Badge "NEW"
    float tShine = tMid + 0.10f;
    seq.Insert(tShine, card.ShineRect.DOAnchorPosX(card.Width * 1.4f, 0.36f)
        .From(new Vector2(-card.Width * 1.4f, 0)).SetEase(Ease.OutQuad));
    seq.Insert(tMid + 0.14f, card.NewBadgeRect.DOScale(1f, 0.22f).From(0f).SetEase(Ease.OutBack, 2.2f));

    // Beat 5: Chuyển sang Idle Loop sau khi đáp xong
    seq.InsertCallback(tMid + 0.26f, () => card.StartIdleFloatAndGlow(index));
    return seq;
}
```

---

## 4. Asset mới cần chuẩn bị

Tổng cộng chỉ cần **4 nhóm asset gọn nhẹ** (tất cả đều tái sử dụng được cho nhiều màn thưởng/gacha sau này):

1. **Card Back Sprite (`spr_card_back_neon.png` — 3:4, ~384×512px):**
   - Nền tối obsidian/navy đậm (`#090E1D → #182342`), họa tiết lưới/mạch neon mờ, viền neon xanh lam-tím phát sáng, và biểu tượng (emblem) trung tâm sắc nét.
   - Tách thêm 1 lớp **`spr_card_back_glow.png`** (hoặc dùng 9-slice soft glow trắng) đặt Material **Additive** để tween `alpha 0 → 1` ở Beat 2.
2. **Light Sweep / Shine Sprite (`spr_ui_shine_diagonal.png` — 128×256px, grayscale):**
   - Dải sáng chéo mềm (trắng ở tâm, mờ dần ra 2 cạnh), đặt bên trong `RectMask2D` của mặt trước thẻ với Material **Additive** để lướt qua mà không tràn viền.
3. **Burst Particle Prefab (`PF_CardRevealBurst.prefab` — 1 prefab dùng chung, đổi màu động qua code):**
   - Gồm 3 Sub-ParticleSystem (tất cả dùng Texture trắng + Material Additive, set `startColor` theo hệ `#EB423D` / `#33B8F5` + điểm nhấn trắng `#FFFFFF`):
     - `PS_RadialRays` (nằm **sau** thẻ): 10–12 tia sáng dài tỏa từ tâm, nở nhanh trong `0.45s` rồi mờ dần.
     - `PS_ShockwaveRing` (nằm **sau** thẻ): 1 vòng tròn neon giãn rộng nhanh trong `0.35s`.
     - `PS_Sparks` (nằm **trước** thẻ): 25–35 hạt tia lửa stretched billboard văng tròn có `drag` + trọng lực nhẹ, sống `0.35–0.65s`.
   - *Lưu ý:* Nếu giữ Overlay Canvas (Phương án A), gắn component `UIParticle` (gói `Coffee.UIExtensions.UIParticle`) lên prefab để render đúng thứ tự UI Canvas.
4. **Hiệu ứng phụ (không cần vẽ mới):**
   - **Impact Flash:** 1 `Image` trắng toàn thẻ (`alpha 0`, Additive) dùng sprite vuông trắng mặc định.
   - **Idle Rim Glow:** 1 `Image` 9-slice viền mờ phía sau mặt trước thẻ, tint đúng màu `#EB423D` / `#33B8F5` và lặp `DOFade(0.35f → 0.85f)` kiểu `Yoyo`.

---

## 5. Kịch bản Âm thanh (SFX Cues)

| Cue ID | Mốc kích hoạt | Đặc tính âm thanh | Lưu ý triển khai |
| :--- | :--- | :--- | :--- |
| `sfx_card_deal` | Beat 1 (`0.08s`, stagger `0.06s`) | Tiếng *whoosh* gọn, sắc kiểu lá bài công nghệ lướt không khí (`~0.10s`). | Tăng nhẹ pitch `+0.04` mỗi thẻ (`1.00 → 1.04 → 1.08`). |
| `sfx_card_charge` | Beat 2 (`flipStart`) | Tiếng tụ năng lượng ngắn (*riser hum / synth swell*, `~0.22s`), âm lượng vừa phải để không đè tiếng nổ sau. | Cắt ngay nếu người chơi Skip. |
| `sfx_card_flip_atk` / `sfx_card_flip_sup` | Midpoint 90° (`flipStart + 0.40s`) | Lớp 1: tiếng *snap/punch* gãy gọn. Lớp 2: hợp âm chuông neon (*Attack* trầm lực hơn, *Support* trong sáng hơn). | **Pitch escalation:** nhân pitch `1.00 → 1.07 → 1.14` theo chỉ số thẻ để chuỗi 3 thẻ nghe như một đoạn nhạc leo cao đầy thỏa mãn. |
| `sfx_claim_ready` | Beat 6 (`1.62s`, khi nút Nhận hiện) | 2 nốt chuông nhẹ tinh tế xác nhận đã có thể bấm Nhận (`~0.25s`). | Không phát chồng nếu vừa bấm Skip. |
| `sfx_reveal_skip` | Khi người chơi chạm Skip | 1 tiếng *flash-chime* tổng hợp gọn gàng thay cho tất cả cue còn dang dở. | Dừng các cue `charge` đang chạy để tránh loạn âm. |

---

## 6. Hành vi "Chạm để bỏ qua" (Tap to Skip) theo từng Beat

> **Guard chống bấm nhầm:** Bỏ qua mọi cú chạm trong **`0.15s` đầu tiên** kể từ khi mở màn hình (tránh trường hợp người chơi đang tap liên tục ở màn Match-3 trước đó làm skip mất toàn bộ hoạt ảnh).

| Thời điểm người chơi chạm màn hình | Hành vi mong muốn (Auto Stagger Mode) |
| :--- | :--- |
| **Beat 0 – Beat 1** (`0.15s → 0.44s`) *(Thẻ đang bay vào)* | **Skip thẳng về cuối:** `masterSeq.Complete(withCallbacks: false)` → gọi hàm `SnapAllCardsToRevealed()`: đặt toàn bộ thẻ vào đúng vị trí cuối ở mặt trước, bật badge `NEW`, kích 1 đợt burst mini đồng loạt cho các thẻ chưa lật, chạy Idle float/glow và hiện ngay nút `"NHẬN ĐỒNG ĐỘI"` (`interactable = true`). |
| **Beat 2 – Beat 3a** *(Đang tích lực hoặc chưa qua 90°)* | Tương tự trên: hủy tween rung/lật đang dở (`Kill()`), đổi ngay sang mặt trước + kích 1 đợt burst mini cho các thẻ chưa kịp nổ (những thẻ trước đó đã nổ thì giữ nguyên, không nổ lại lần 2), hiện ngay nút Nhận. |
| **Beat 3b – Beat 4** *(Thẻ cuối đã qua 90°, đang hãm đà / chạy Shine)* | Hoàn tất nhanh góc lật về `0°`, giữ vệt Shine tự chạy nốt hoặc ẩn sạch, bật ngay badge `NEW` ở `scale = 1` và hiện tức thì nút Nhận mà không cần nổ burst thêm. |
| **Beat 5 – Beat 6** *(Toàn bộ thẻ đã mở & nút Nhận đã hiện)* | **Không xử lý Skip** khi chạm nền (tránh đóng nhầm màn hình trước khi người chơi kịp đọc chỉ số đồng đội). Chỉ nút `"NHẬN ĐỒNG ĐỘI"` mới kích hoạt đóng màn hình và nhận thưởng. |
| *(Tùy chọn mở rộng)* **Chế độ Manual Flip** | Dùng cho gói chiêu mộ đặc biệt/thẻ hiếm: chạm vào **thẻ đang úp** sẽ lật riêng thẻ đó (`chargeDur` rút gọn còn `0.20s` cho phản hồi tức thì); chạm vào **vùng nền trống** sẽ kích hoạt lật nhanh nối tiếp toàn bộ thẻ còn lại (stagger `0.14s`). |
