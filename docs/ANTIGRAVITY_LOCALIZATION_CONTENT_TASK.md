# Task: dịch dữ liệu game (tên nhân vật, hội thoại, phụ đề video, vật phẩm) sang 4 ngôn ngữ

Người giao: Claude Opus. Claude đã làm xong phần code (bảng dịch, key, công cụ xuất/nhập). Antigravity làm **nghiên cứu và dịch**.
Không sửa file `.cs`, `.asset`, `.meta`, `.json` trong `Assets/`. Chỉ ghi các file ở mục *Đầu ra*.

Ngôn ngữ đích: **English** (mặc định cho mọi quốc gia khác), **中文 giản thể** (CN, TW, HK, MO, SG), **ภาษาไทย** (TH), **Bahasa Indonesia** (ID). Bản gốc là tiếng Việt.

## Bước 1: Nghiên cứu cách hiển thị tên nhân vật theo từng thị trường

Game chuyển thể truyện tranh *Người Trong Giang Hồ* (NTGH). Phần lớn tên là phiên âm Hán Việt của tên Hoa (Trần Hạo Nam, Hồng Hưng, Thái Tử, Đông Anh…) hoặc biệt danh thuần Việt (Đầu Bự, Tường Chảy, Quạ Đen, A Dũng…). Cần trả lời, cho **từng** thị trường:

1. Người chơi ở đó quen thấy tên nhân vật giang hồ gốc Hoa và Việt được viết thế nào? Tìm ví dụ thực tế: bản dịch phim hoặc truyện giang hồ Hồng Kông (*Young and Dangerous* / 古惑仔), game Việt phát hành ở nước đó, game mobile cùng thể loại, và cách cộng đồng fan gọi tên.
2. Với **tên Hán Việt**:
   - Tiếng Trung: có nên dùng lại chữ Hán gốc không (ví dụ Trần Hạo Nam → 陈浩南)? Kiểm tra từng tên có chữ Hán gốc rõ ràng hay không. Tên nào không chắc chắn thì ghi lại.
   - English / Indonesia: giữ tên Việt bỏ dấu, giữ nguyên dấu, hay dùng phiên âm Quảng Đông?
   - Thái: phiên âm sang chữ Thái hay giữ chữ Latin?
3. Với **biệt danh** (Đầu Bự, Tường Chảy, Quạ Đen…): dịch nghĩa (ví dụ "Big Head", 大头) hay giữ âm? Nếu dịch, làm sao để vẫn nghe như tên giang hồ?
4. Tên băng nhóm và địa danh (Hồng Hưng, Đông Anh…): dùng quy tắc như tên người hay theo cách khác?
5. Chốt **một quy tắc cho mỗi thị trường**, áp dụng thống nhất. Ghi rõ lý do, nguồn tham khảo (link), và các tên ngoại lệ.

Tham chiếu cốt truyện:
- `D:\NTGH\TomTat_CacArc_NTGH_Chap0001_2335.txt`
- `D:\NTGH\Vol05_QuaDen_TieuDienHo_Chap149_219.txt`
- Trang truyện ở `D:\NTGH\Chap-*`: xem khi cần xác định vai trò, tính cách hoặc giới tính của nhân vật.

Ghi kết quả vào `docs/Localization/NameConventions.md`. Mỗi thị trường một mục (quy tắc, lý do, nguồn), cuối file là bảng toàn bộ tên với 5 cột ngôn ngữ.

## Bước 2: Dịch các bảng

File nguồn ở `docs/Localization/Content/`, mỗi bảng một file. Claude xuất các file này bằng **NTGH > Localization > Content > Export Source CSVs**.

| File | Nội dung |
|---|---|
| `Names.csv` | Tên nhân vật và người nói. Một dòng cho mỗi tên, dùng chung cho thẻ, thoại và phụ đề. Dịch **trước tiên**, theo quy tắc ở bước 1 |
| `Characters.csv` | Mô tả, danh hiệu, phe phái, tiểu sử, kỹ năng của thẻ |
| `Story.csv` | Câu thoại cốt truyện (không kèm tên người nói) |
| `VideoSubs.csv` | Phụ đề video cutscene |
| `Items.csv` | Tên màn, vũ khí, trang phục, đồ trong nhà, booster |
| `Common.csv` | Mẫu câu thẻ có tham số `{0}`, `{1}` |

Các cột: `id, context, status, vietnamese, english, chinese, thai, indonesian`.
- **Không sửa** các cột `id`, `context`, `vietnamese`. Không thêm hoặc xóa dòng. Không đổi tên file và không đổi hàng tiêu đề.
- Điền 4 cột ngôn ngữ cho **mọi** dòng. Ưu tiên dòng có `status` là `NEW` hoặc `STALE` (câu tiếng Việt đã đổi, phải dịch lại). Dòng đã có bản dịch thì chỉ sửa nếu sai hoặc chưa theo quy tắc tên.
- Cột `context` cho biết câu nằm ở màn nào, ai nói, lúc nào. Đọc các dòng liền nhau trong `Story.csv` như một đoạn hội thoại để giữ mạch.

Quy tắc dịch:
- Tên riêng trong câu (thoại, mô tả, phụ đề) phải **khớp từng chữ** với `Names.csv`.
- Giữ nguyên `{0}`, `{1:0.#}`, `{0:N0}`, thẻ rich text (`<color=…>`, `<b>`) và chuỗi `\n` (hai ký tự, nghĩa là xuống dòng).
- Giọng văn là thoại giang hồ đường phố: ngắn, gắt, xưng hô thân mật hoặc thách thức (mày/tao). Không dùng giọng lịch sự trang trọng. Tiếng Thái không dùng ครับ/ค่ะ cho dân giang hồ. Có thể chửi nhẹ nhưng không thô tục quá mức (game phân loại 12+).
- Độ dài: tên thẻ và tên vật phẩm không quá khoảng 1,3 lần bản tiếng Việt (nằm trên nhãn hẹp). Câu thoại có thể dài hơn nhưng nên dưới 1,5 lần.
- Thuật ngữ chỉ số phải khớp với UI hiện có trong `Assets/Resources/MasterData/LocalizedData.json`: Công = ATK, Máu = HP, Thủ = DEF. Nếu file chưa có các từ này, chọn một bộ thuật ngữ và ghi vào NameConventions.md.
- `???` giữ nguyên.

## Bước 3: Kiểm tra video cutscene

Mở từng video trong `Assets/Project/Videos/Cutscenes/`, cùng `Assets/Project/Scenes/Main/Teddy_Boy_Bgr2_PageTurn.mp4` và `Assets/Project/Scenes/StoryVideo/NTGH_Full_Intro_Clean_Lite.mp4`. Với mỗi video, ghi lại:
- Có chữ in sẵn trong hình không? Nếu có, chữ gì và ở giây nào.
- Có lồng tiếng hoặc lời nói không? Nếu có, nói ngôn ngữ gì.
- Đề xuất: giữ nguyên video, thêm phụ đề, hay phải render bản riêng cho từng ngôn ngữ.

Ghi vào `docs/Localization/VideoAudit.md`.

## Bước 4: Cập nhật Google Sheet

Sheet: [NTGH - Localization Content](https://docs.google.com/spreadsheets/d/1DwDp3O5OdjrP2Vyrs9_a5xQaWfc8PfmVYQci_hNFsVs/edit) (id `1DwDp3O5OdjrP2Vyrs9_a5xQaWfc8PfmVYQci_hNFsVs`). Không ghi vào Sheet `NTGH - Arc Đầu Bự` (dữ liệu màn chơi). Mỗi file CSV ứng với một tab cùng tên (`Names`, `Characters`, `Story`, `VideoSubs`, `Items`, `Common`), giữ nguyên hàng tiêu đề và thứ tự cột. Tab nào chưa có thì tạo mới. Ghi đè nội dung tab bằng CSV đã dịch.

Nếu không ghi được vào Sheet, vẫn hoàn tất các file CSV và báo lại lý do.

## Đầu ra
- `docs/Localization/NameConventions.md`
- `docs/Localization/Content/*.csv` (đã điền bản dịch, UTF-8)
- `docs/Localization/VideoAudit.md`
- Các tab trong Google Sheet

## Báo lại
- Quy tắc tên đã chốt cho từng thị trường, và các tên chưa chắc chắn.
- Số dòng đã dịch trong mỗi file, và các dòng còn để trống kèm lý do.
- Kết quả kiểm tra video.
- Không commit.
