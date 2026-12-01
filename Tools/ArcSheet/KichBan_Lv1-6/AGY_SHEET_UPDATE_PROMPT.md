Bạn là agent hỗ trợ dự án Unity NTGH. Dùng skill `gdrive` và `gsheets` (đã đăng nhập) để cập nhật Google Sheet theo KichBan.txt Lv1–Lv6.
KHÔNG chia sẻ công khai spreadsheet. KHÔNG đụng tới các tab/level khác ngoài những gì liệt kê dưới đây.

- Spreadsheet ID: 1pmCkKezDFQ56PJN6PwLM2lf39SJFN2K6IZ-Cd3wl0Vo
- Drive folder NTGH_Images: 1_vYd9c7z3Yqw0ZfSNIKaV_rJC7g3t4-c
- Dữ liệu nguồn (UTF-8, phân tách TAB, dòng 1 là header) trong d:/Projects_UNITY/NTGH2/ntgh/Tools/ArcSheet/KichBan_Lv1-6/:
  Levels.tsv, Characters.tsv, Dialogues.tsv

1. BACKUP: duplicate các tab `Levels`, `Characters`, `Dialogues`, `Catalog_Images` thành `<Tab>_bak_20261201` (bỏ qua nếu đã có).

2. DRIVE: upload 3 ảnh vào folder NTGH_Images (file trùng tên thì đưa file cũ vào thùng rác trước), rồi bật "anyone with link: reader" cho TỪNG FILE ẢNH:
   d:/Projects_UNITY/NTGH2/ntgh/ArtReferences/KichBan_Vol05_ArtPack/Characters/tuong_chay_l01.png
   d:/Projects_UNITY/NTGH2/ntgh/ArtReferences/KichBan_Vol05_ArtPack/Characters/qua_den_silhouette.png
   d:/Projects_UNITY/NTGH2/ntgh/ArtReferences/KichBan_Vol05_ArtPack/Characters/han_han_l03_bar.png

3. `Catalog_Images` (A imageId | B preview | C driveFileId | D characterName | E note): upsert 3 imageId trên (tên file bỏ đuôi).
   B = `=IF(C<r>="","",IMAGE("https://drive.google.com/thumbnail?id="&C<r>&"&sz=w256"))`.
   characterName: Tường Chảy / Quạ Đen (Silhouette) / Hân Hân; note: "KichBan Lv1-6".

4. `Characters`: nếu chưa có cột M header `equippedCardIds` thì thêm. Với mỗi dòng của Characters.tsv: nếu characterId đã có thì
   ghi đè các cột B,C,E..M theo TSV (giữ nguyên công thức cột D imagePreview); nếu chưa có thì thêm dòng mới và đặt cột D bằng
   công thức giống các dòng hiện có (VLOOKUP imageId -> Catalog_Images -> IMAGE).

5. `Levels`: với Level01..Level06 ghi đè toàn bộ cột A..J theo Levels.tsv. KHÔNG xoá Level07..Level09 (để nguyên).

6. `Dialogues`: nếu chưa có cột R header `videoClipName` thì thêm. Xoá các dòng hiện có có levelId thuộc Level01..Level06
   (đã backup ở bước 1), rồi chèn toàn bộ dòng của Dialogues.tsv (18 cột A..R). Cột I imagePreview đặt công thức giống các dòng cũ
   (hiển thị ảnh theo cột H). Giữ nguyên data validation/dropdown của sheet.

7. Báo cáo JSON: {"uploaded":[{"imageId","driveFileId"}],"backupTabs":[...],"charactersUpserted":N,"levelsUpdated":N,"dialogueRowsInserted":N}.

Sau đó (người dùng làm tay): mở Extensions → Apps Script, dán lại nội dung mới của Tools/ArcSheet/ArcSheetExporter.gs (đã hỗ trợ
cột `videoClipName` và `equippedCardIds`) → Save.
