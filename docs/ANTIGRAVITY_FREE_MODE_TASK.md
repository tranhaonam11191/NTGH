# Task: concept chế độ chơi TỰ DO (Free Battle) + màn Xếp đội hình

Người giao: Claude Opus. Antigravity chỉ làm **concept thiết kế** (mockup PNG + mô tả + prototype HTML tùy chọn) để người dùng duyệt. Không sửa file `.cs`, `.prefab`, `.unity`, `.asset`, `.meta`. Không commit.

## Bối cảnh
Hiện game chỉ có một chế độ: bấm `CHƠI` ở Home → chơi màn tiếp theo của cốt truyện (`SOManager.PlayCurrentLevel()` → `StoryIntro` → `Game`). Người dùng muốn:

1. Đổi chế độ cũ thành **`CỐT TRUYỆN`** (Story).
2. Thêm chế độ **`TỰ DO`** nằm **ngay dưới** nút Cốt truyện ở Home.
3. Trong chế độ Tự do có thêm **màn Xếp đội hình**: người chơi chọn thẻ **tự do**, không bị ràng buộc bởi phe ta / phe địch hay tiến độ cốt truyện; **đội địch cũng do người chơi tự chọn**.

Phải giữ đúng phong cách UI đã chốt: **`docs/concepts/ui-redesign/concept.md`** (bản FINAL "A tinh chỉnh": nền sơn mài `#141A21`, viền đồng `#D6A856`, đỏ chu sa `#B81D24` CTA, neon ngọc `#2EE6B8`, hổ phách `#F5A623`, biển tiêu đề hộp đèn neon, góc rồng `Assets/Project/Textures/UI/Battle/dragon_corner_*.png`, font họ **Noto Sans**). Xem các mockup `docs/concepts/ui-redesign/01_home_full.png`, `04_squad_popup.png`, `08_card_sheet.png`, `09_ui_kit.png` và tái dùng đúng khung thẻ, nút, pill, tab ở đó. Tông: phố đêm Hồng Kông thập niên 90, bang hội, manhua gai góc (truyện gốc trong `D:\NTGH`, xem các trang `Chap-*`, thư mục `Image/`, chân dung đã duyệt trong `Art_Vol05_DauBu*/Portraits`, tóm tắt `D:\NTGH\Vol05_QuaDen_TieuDienHo_Chap149_219.txt`).

## Dữ liệu thật (không bịa thêm)
- **Một trận đấu** = 2 đấu thủ (nhân vật chính bên ta và bên địch), mỗi bên có máu, Công, vũ khí, trang phục và **tối đa 4 thẻ đồng đội** (`MaxSquadSlots = 4`). Bàn match-3 nằm giữa, HUD battle đã có.
- **Thẻ đồng đội** (9 thẻ hiện có, sẽ thêm dần): `ADung` (A Dũng), `DaiThienNhi` (Đại Thiên Nhị), `DieuDuong`, `HanHan` (Hàn Hàn), `HatTieu` (Hạt Tiêu), `QuaDen` (Quạ Đen), `ThaiTu` (Thái Tử), `TieuDienHo` (Tiếu Diện Hổ), `TranHaoNam` (Trần Hạo Nam). Mỗi thẻ có ảnh, tên, danh hiệu, phe (`faction`), **hệ** `TẤN CÔNG` (đỏ `#EB423D`, `+X Công`) / `PHÒNG THỦ` (xanh `#33B8F5`, giảm X sát thương) / `HỒI MÁU` (xanh lá `#2EE68A`, hồi X–Y máu mỗi lần ăn ô hoặc theo thời gian). Không có độ hiếm.
- **Nhân vật đấu được** (`CharacterData`): Đầu Bự, A Dũng, A Lạc, Cửu Ca, Đại Thiên Nhị, Hàn Hàn, Hạt Tiêu, Lăng Khánh, Quạ Đen, Sát Thủ, Tên Đầu Xoăn, Tiếu Diện Hổ, Trần Hạo Nam, Tướng Chạy, Thái Tử…
- Ảnh để đặt vào mockup: `Assets/Project/Textures/Characters/` (`TranHaoNam.png`, `QuaDen.png`, `ThaiTu.png`, `DieuDuong.png`, `KimMaoHo.png`, `LapHoa.png`, `dau_bu_l01_giao_bao.png`, `a_dung_l01_giao_bao.png`…), `Assets/Project/Textures/LevelTextures/hat_tieu.png`, và avatar thẻ đang dùng (đã tra sẵn, không cần tìm):
  - A Dũng: `Assets/Project/Textures/Characters/a_dung_l01_giao_bao.png`
  - Đại Thiên Nhị: `Assets/Project/Textures/LevelTextures/dai_thien_nhi_binh_thuong.png`
  - Diệu Dương: `Assets/Project/Textures/Characters/DieuDuong.png`
  - Hàn Hàn: `Assets/Project/Textures/LevelTextures/han_han_l03_bar.png`
  - Hạt Tiêu: `Assets/Project/Textures/LevelTextures/hat_tieu.png`
  - Quạ Đen: `Assets/Project/Textures/Characters/QuaDen.png`
  - Thái Tử: `Assets/Project/Textures/Characters/ThaiTu.png`
  - Tiếu Diện Hổ: `Assets/Project/Textures/LevelTextures/tieu_dien_ho_dac_y.png`
  - Trần Hạo Nam: `Assets/Project/Textures/Characters/TranHaoNam.png`
  - Đầu Bự: `Assets/Project/Textures/Characters/dau_bu_l01_giao_bao.png`

- **Nhân vật chọn được cho cả hai bên** (đã tra sẵn từ `CharacterData`, tên · Công · Máu · ảnh):
  - A Dũng · 8 · 100 · `Assets/Project/Textures/LevelTextures/a_dung_l05_quyen_vuong.png`
  - A Lạc · 17 · 150 · `Assets/Project/Textures/LevelTextures/a_lac_l02_canh_cua.png`
  - Cửu Ca · 26 · 215 · `Assets/Project/Textures/LevelTextures/cuu_ca_l07_khieu_khich.png`
  - Đại Thiên Nhị · 9 · 110 · `Assets/Project/Textures/LevelTextures/dai_thien_nhi_cang_thang.png`
  - Hân Hân · 5 · 80 · `Assets/Project/Textures/LevelTextures/han_han_l03_bar.png`
  - Hạt Tiêu · 5 · 80 · `Assets/Project/Textures/LevelTextures/hat_tieu.png`
  - Lang Khánh · 10 · 90 · `Assets/Project/Textures/LevelTextures/lang_khanh_l03.png`
  - Quạ Đen · 25 · 155 · `Assets/Project/Textures/LevelTextures/qua_den_dac_y.png`
  - Sát Thủ · 20 · 300 · `Assets/Project/Textures/LevelTextures/sat_thu_l09.png`
  - Tên Đầu Xoăn · 6 · 55 · `Assets/Project/Textures/LevelTextures/ten_dau_xoan_l01.png`
  - Tiếu Diện Hổ · 10 · 120 · `Assets/Project/Textures/LevelTextures/tieu_dien_ho_dac_y.png`
  - Trần Hạo Nam · 12 · 140 · `Assets/Project/Textures/LevelTextures/hao_nam_binh_tinh.png`
  - Tướng Chạy · 6 · 70 · `Assets/Project/Textures/LevelTextures/tuong_chay_l01.png`
  - Đầu Bự · 7 · 100 · `Assets/Project/Textures/Characters/dau_bu_l01_giao_bao.png`

**Mọi dữ liệu cần thiết đã có trong brief này: không cần nghiên cứu thêm, không giao việc cho agent/subagent khác** (chạy headless, phiên sẽ kết thúc trước khi subagent xong). Tự làm trực tiếp và chỉ kết thúc khi đã ghi xong các file.

**Lưu ý công cụ:** chạy ở chế độ headless, **không được dùng lệnh terminal/Bash/PowerShell** (sẽ bị từ chối và dừng). Chỉ dùng công cụ đọc file, liệt kê thư mục, ghi file và tạo/sửa ảnh.
- Tiền là **tờ tiền giấy** (không phải đồng xu). Tim tối đa 5. Vũ khí chỉ là vũ khí cận chiến đường phố.

## Quyết định đã chốt (người dùng, 2026-12-05)
1. **Mở khóa:** chế độ Tự do mở sau khi người chơi **đã xong toàn bộ chuỗi tutorial ở Home** (bước cuối là tutorial VŨ KHÍ, sau khi thắng Màn 5). Trước đó nút `TỰ DO` ẩn hẳn. Khi vừa mở, có thể có một bước tutorial nhẹ khoanh nút `TỰ DO` (cùng kiểu overlay khoét lỗ của các tutorial Home).
2. **Tốn tim** như chơi cốt truyện (1 tim mỗi trận). Màn Xếp đội hình phải hiện pill tim; nút `VÀO TRẬN` có hiển thị chi phí tim (ví dụ icon tim `-1`). Hết tim thì bấm `VÀO TRẬN` mở popup Mua tim có sẵn.
3. **Có thưởng bình thường** (tiền thưởng như trận thường, có thể có thẻ). Popup kết quả hiện phần thưởng.
4. **Phe ta chỉ dùng thẻ đã sở hữu.** Thẻ chưa có không xuất hiện trong bảng chọn của phe ta (hoặc chỉ hiện mờ ở cuối danh sách kèm gợi ý "Chiêu mộ ở ĐỘI HÌNH"; chọn một cách và nêu lý do). Không có mua thẻ trong màn này.
5. **Đấu thủ của cả hai bên đều chọn từ danh sách nhân vật** (`CharacterData`, danh sách ở trên): người chơi tự chọn nhân vật cầm quân cho phe ta và nhân vật làm đối thủ, rồi chọn tối đa 4 thẻ đồng đội cho mỗi bên. Thẻ của đối thủ được chọn từ **toàn bộ thẻ** (không cần sở hữu), không phụ thuộc phe hay cốt truyện.
6. **Đấu thủ phe ta không cố định**: người chơi chọn bất kỳ nhân vật nào trong danh sách (mặc định là Đầu Bự). Thẻ đồng đội phe ta vẫn **chỉ dùng thẻ đã sở hữu**; thẻ đối thủ chọn từ **toàn bộ thẻ**. Đã chốt: chỉ số vũ khí + trang phục người chơi đang trang bị vẫn cộng cho đấu thủ phe ta, dù chọn nhân vật nào.
7. **Màu nút `TỰ DO`:** Antigravity tự quyết trong concept (trong các preset đã chốt hoặc đề xuất preset mới), nêu lý do.

## Luồng (vẽ theo luồng này; chỗ nào thấy nên khác thì ghi vào mục "Điểm cần người dùng chọn")

### 1. Home: hai nút chế độ
- Thay nút `CHƠI` hiện tại bằng **cụm 2 nút xếp dọc, neo chính giữa đáy màn** (giữ nguyên nút `NHÀ CỬA` vuông bên trái):
  - Trên: **`CỐT TRUYỆN`** (preset Đỏ CTA, nút chính, to hơn), giữ **dải tên màn** phía trên (ví dụ `MÀN 5 · THẬP NHỊ ĐÊ HỒNG HƯNG`).
  - Dưới: **`TỰ DO`** (nút phụ, nhỏ/thấp hơn, màu do bạn chọn), có icon gợi ý "đối đầu tự chọn" (hai thanh mã tấu bắt chéo / hai thẻ đối mặt).
- Người chưa mở khóa: chỉ có `CỐT TRUYỆN`, nút `TỰ DO` **ẩn hẳn** (không vẽ ổ khóa). Bố cục vẫn đẹp ở cả hai trạng thái.

### 2. Màn Xếp đội hình Tự do (màn mới, toàn màn hình, canvas dọc 720 × 1600)
Bố cục đề xuất kiểu **"đối đầu"** (VS), chia đôi trên/dưới:
- **Nửa trên: ĐỐI THỦ** (viền/nhấn đỏ), **nửa dưới: PHE TA** (viền/nhấn ngọc), ở giữa là huy hiệu **`VS`** bằng đồng/neon.
- **Đối thủ:** ô đấu thủ lớn (bấm để chọn nhân vật từ danh sách nhân vật; hiện tên, Máu, Công), khay 4 ô thẻ (thẻ có nút gỡ, ô trống `+`), dòng tổng chỉ số, nút **`NGẪU NHIÊN`** (xúc xắc: random nhân vật + thẻ đối thủ) và **`XÓA`**.
- **Phe ta:** ô đấu thủ lớn (bấm để chọn nhân vật từ danh sách, mặc định Đầu Bự; hiện tên, Máu, Công, kèm icon nhỏ vũ khí + trang phục đang dùng), khay 4 ô thẻ (chỉ thẻ đã sở hữu), dòng tổng chỉ số, nút **`DÙNG ĐỘI HÌNH`** (nạp nhanh 4 thẻ đang xếp ở popup Đội hình) và **`XÓA`**.
- Dòng tổng chỉ số mỗi bên: `Máu`, `Công`, `Giảm ST`, `Hồi máu`.
- Thanh trên: nút quay lại, tiêu đề hộp đèn neon **`ĐẤU TỰ DO`**, pill tim + tiền như Home.
- Đáy: nút lớn **`VÀO TRẬN`** (Đỏ CTA) kèm chi phí `-1` tim. Bị mờ (Xám khóa) khi chưa chọn đối thủ.
- Ghi nhớ đội hình lần trước khi quay lại màn này.

### 3. Bảng chọn thẻ (mở khi bấm ô `+`)
- Bottom sheet hoặc popup kéo lên, tiêu đề cho biết đang chọn cho bên nào (`CHỌN THẺ · PHE TA` / `CHỌN THẺ · ĐỐI THỦ`).
- Phe ta: chỉ thẻ đã sở hữu. Đối thủ: toàn bộ thẻ. Không giá vàng, không mua.
- Tab lọc theo hệ `TẤT CẢ / TẤN CÔNG / PHÒNG THỦ / HỒI MÁU`.
- Trạng thái thẻ trong lưới: **Có thể chọn**, **Đang ở bên này** (viền sáng + ✓), **Đang ở bên kia** (nhãn nhỏ đỏ `ĐỐI THỦ` / ngọc `PHE TA`), **Không dùng được** (thẻ chính là nhân vật đang làm đấu thủ của một trong hai bên). Quy tắc: **mỗi nhân vật chỉ xuất hiện 1 lần trong trận**; bấm thẻ đang ở bên kia thì hỏi chuyển sang. Vẽ rõ các trạng thái.
- Nhấn giữ thẻ để xem chi tiết (dùng lại màn chi tiết thẻ lớn).

### 4. Bảng chọn đấu thủ (mở khi bấm ô đấu thủ của bên nào thì chọn cho bên đó)
- Lưới chân dung nhân vật (tên, Máu, Công; có thể kèm phe). Tiêu đề `CHỌN ĐẤU THỦ · PHE TA` / `CHỌN ĐẤU THỦ · ĐỐI THỦ`. Nhân vật đang được dùng ở bên kia (làm đấu thủ hoặc thẻ) hiện trạng thái "đang ở PHE TA" / "đang ở ĐỐI THỦ".

### 5. Kết quả trận Tự do
- Popup Thắng/Thua dùng lại khung popup hệ thống, hiện phần thưởng như trận thường. Nút: **`ĐẤU LẠI`** (giữ đội, tốn tim), **`ĐỔI ĐỘI HÌNH`** (về màn xếp), **`VỀ HOME`**. Không tiến màn cốt truyện.

## Sản phẩm cần giao (đặt trong `docs/concepts/free-mode/`)
1. `concept.md` (tiếng Việt): luồng màn hình, quy tắc chọn thẻ, bố cục và kích thước từng thành phần (px trên canvas 720), preset nút/màu dùng ở đâu, sprite nào **tái dùng** từ UI kit hiện có và sprite nào **cần làm mới** (kèm kích thước và border 9-slice), danh sách điểm cần người dùng chọn.
2. Mockup PNG **720 × 1600** (hoặc 1440 × 3200):
   - `01_home_modes.png`: Home đủ nút, cụm `CỐT TRUYỆN` + `TỰ DO`.
   - `02_home_modes_locked.png`: Home trước khi mở Tự do (đang giữa chuỗi tutorial), chỉ có `CỐT TRUYỆN`.
   - `03_free_setup_empty.png`: màn Xếp đội hình lúc mới vào (hai bên trống, `VÀO TRẬN` mờ).
   - `04_free_setup_filled.png`: hai bên đủ đấu thủ + 4 thẻ, có tổng chỉ số, `VÀO TRẬN` sáng.
   - `05_card_picker.png`: bảng chọn thẻ phe ta (chỉ thẻ đã sở hữu), đủ các trạng thái và tab hệ.
   - `06_fighter_picker.png`: bảng chọn đấu thủ (vẽ cho phe ta).
   - `07_free_result.png` (có thể ghép Thắng + Thua cạnh nhau): popup kết quả Tự do.
3. Tùy chọn: `index.html` prototype bấm thử Home → Xếp đội hình → chọn thẻ → kết quả (khung 720 × 1600 thu nhỏ vừa màn).
4. Nếu có sprite mới (huy hiệu `VS`, icon Tự do, icon xúc xắc, icon đổi bên): xuất bản xem trước `08_new_sprites.png`, chưa cần cắt file.

## Ràng buộc kỹ thuật (để dựng được bằng Unity uGUI + SS.UI)
- Khung dựng bằng **9-slice**, góc rồng là ảnh tách riêng; chữ là TMP (Noto Sans), không vẽ chết chữ vào ảnh.
- Nút dùng đúng 4 preset đã chốt (Đỏ CTA / Ngọc / Hổ phách / Xám) + Tím cho xem QC; vùng bấm tối thiểu 88 px.
- Lưới thẻ dùng thẻ ô nhỏ ~184 × 268 px của `08_card_sheet.png`; khay ra trận dùng thẻ vừa.
- Phải vừa màn 720 × 1600 không cuộn cho màn Xếp đội hình (bảng chọn thẻ được cuộn).
- Chữ tiếng Việt có dấu đầy đủ, in hoa, đậm.

## Báo lại
Liệt kê file đã tạo, màu đã chọn cho nút `TỰ DO` và lý do, những chỗ khác với luồng ở trên và lý do, sprite cần làm mới, và các điểm còn cần người dùng chọn.
