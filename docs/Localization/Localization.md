# Localization (đa ngôn ngữ)

Hệ thống port từ `CoffeeMania/Assets/Thirdparties/LocalizationTools`, giữ nguyên API (`Localizes.GetString`, `LocalizedKey`, các component `Localized*`), chỉnh cho NTGH:

- Ngôn ngữ: **English** (mặc định), **Tiếng Việt**, **中文** (giản thể), **ภาษาไทย**, **Bahasa Indonesia**.
- Bảng gốc: Claude Sheet **[NTGH Localization](https://claude.ai/artifact/4AiG3aP4W9VC9RkrgWGX1K)**, sheet `Localization`. Sửa bản dịch ở Sheet rồi đồng bộ sang JSON (xem *Đồng bộ từ Sheet*).
- Bảng dữ liệu đọc dạng cột động, nên thêm ngôn ngữ không cần sửa class dữ liệu.
- Component tự refresh qua event `Localizes.OnLanguageChanged`, không cần `FindObjectsByType` như bản CoffeeMania.

## File

| File | Vai trò |
|---|---|
| `Assets/Thirdparties/LocalizationTools/Localizes.cs` | `SupportedLanguage`, `Localizes` (tra bảng, đổi ngôn ngữ, chọn ngôn ngữ theo quốc gia), enum `LocalizedKey` |
| `Assets/Thirdparties/LocalizationTools/DeviceCountry.cs` | Đọc mã quốc gia của máy (Android: SIM → mạng → locale; iOS: vùng trong Cài đặt) |
| `Assets/Plugins/iOS/NTGHDeviceCountry.mm` | Hàm native iOS trả `NSLocaleCountryCode` |
| `Assets/Thirdparties/LocalizationTools/LocalizeElements.cs` | Base component: refresh khi `OnEnable` và khi đổi ngôn ngữ |
| `LocalizedTMproText.cs` | Gắn vào TMP, nhập `Id` trong Inspector |
| `LocalizedKeyText.cs` | TMP set từ code có tham số: `SetText(LocalizedKey.LEVEL_NUMBER_FORMAT, level)` |
| `LocalizedText.cs` | Như trên cho uGUI `Text` cũ |
| `LocalizedImage.cs` | Đổi sprite theo ngôn ngữ (ảnh có chữ) |
| `LocalizedContentTMP.cs` | TMP tĩnh trên prefab hoặc scene, tra bảng `UI` của [Content.md](Content.md) theo `Key` và `Source` (tiếng Việt) |
| `Editor/LocalizationEditorTools.cs` | Menu **NTGH > Localization > …** |
| `Assets/Resources/MasterData/LocalizedData.json` | Bảng chữ |
| `Assets/Project/Scenes/Scripts/Home/UserData_Language.cs` | Lưu `User.data.user_language` |

## Dữ liệu

```json
[
  {"id":"TITLE_SETTINGS","vietnamese":"CÀI ĐẶT","english":"SETTINGS","chinese":"设置","thai":"ตั้งค่า","indonesian":"PENGATURAN"},
  {"id":"LEVEL_NUMBER_FORMAT","vietnamese":"Màn {0}","english":"Level {0}","chinese":"第{0}关","thai":"ด่าน {0}","indonesian":"Level {0}"}
]
```

- `id`: viết HOA_GẠCH_DƯỚI. Mỗi cột còn lại là một ngôn ngữ (tên cột = id ngôn ngữ viết thường).
- Thiếu bản dịch → lấy tiếng Anh → nếu vẫn thiếu thì hiện chính `id` (dễ thấy khi test).
- Xuống dòng: `\n` (chuỗi `\\n` xuất từ Sheet cũng được đổi thành xuống dòng).
- Rich text TMP (`<color=…>`) dùng bình thường.

## Dùng trong code

```csharp
titleText.text = Localizes.GetString(LocalizedKey.TITLE_SETTINGS);
levelText.text = Localizes.Format(LocalizedKey.LEVEL_NUMBER_FORMAT, level);
Localizes.SetLanguage(SupportedLanguage.english);   // lưu save + bắn OnLanguageChanged
Localizes.OnLanguageChanged += RefreshTexts;        // nhớ -= trong OnDestroy
```

Chữ tĩnh trên prefab: thêm component `LocalizedTMproText` và nhập `Id`. Nếu prefab do builder sinh ra, thêm trong builder (xem `MakeLocalizedTMP` trong `SettingsPopupBuilder`).

## Thêm key mới

1. Thêm dòng vào Sheet (đủ 5 cột ngôn ngữ), rồi đồng bộ sang `LocalizedData.json`.
2. Nếu dùng từ code: thêm giá trị vào enum `LocalizedKey`.
3. Chạy **NTGH > Localization > Validate Keys**: báo key thiếu dòng, thiếu bản dịch, và id lạ trong prefab dưới `Assets/Project`.

## Thêm ngôn ngữ

1. Thêm hằng vào `SupportedLanguage` và mảng `SupportedLanguage.All` (thứ tự nút đổi ngôn ngữ trong Settings).
2. Thêm cột ngôn ngữ vào JSON và dòng `LANGUAGE_NAME_<NGÔN NGỮ>` (tên hiển thị gốc).
3. Nếu cần tự nhận theo máy, thêm case vào `DetectSystemLanguage()`.
4. Nếu cần tự chọn theo quốc gia, thêm case vào `LanguageForCountry()`.
5. Font: `NotoSans-Bold SDF` chỉ phủ Latin + tiếng Việt. Ngôn ngữ khác chữ cần font fallback trong **TMP Settings** (xem *Font*).

## Đồng bộ từ Sheet

Sheet là bản gốc, game đọc `LocalizedData.json`. Sau khi sửa Sheet, chọn một cách:

- Nhờ Claude: "đồng bộ localization từ Sheet sang JSON" (đọc Sheet qua Claude Docs connector, ghi lại JSON).
- Tự làm: trên trang Sheet tải về dạng **CSV**, rồi trong Unity chọn **NTGH > Localization > Import CSV from Sheet...**. Lệnh ghi lại JSON và chạy Validate Keys.

Hàng đầu của Sheet là tên cột JSON (`id`, `vietnamese`, `english`, `chinese`, `thai`, `indonesian`): không đổi tên. Xuống dòng trong ô gõ `
`.

## Font

`NotoSans-Bold SDF` (font mặc định) không có chữ Trung và chữ Thái. Chạy **NTGH > Localization > Setup Font Fallbacks (Chinese, Thai)** một lần: tạo `NotoSansSC-Bold SDF` và `NotoSansThai-Bold SDF` (dynamic, từ `NotoSansSC-Bold.otf` / `NotoSansThai-Bold.ttf`, giấy phép OFL) trong `Assets/Project/Font/NotoSans/` và đưa lên đầu danh sách fallback của TMP Settings. SC đứng trước `NotoSansJP` để chữ Trung dùng nét giản thể. Chạy lại không tạo trùng. Hai font asset này phải có trong repo và trong TMP Settings; thiếu thì chữ Trung chỉ hiện các chữ trùng với font Nhật, chữ Thái mất hết.

Chữ Thái chồng dấu thanh lên nguyên âm trên (ตั้ง, เนื้อ). TMP chỉ đặt đúng vị trí khi text bật font feature `mark` và `mkmk` và font asset có bảng GPOS; thiếu thì dấu đè lên nhau, trông như mất chữ. **NTGH > Localization > Enable Thai Mark Positioning** (cũng chạy sau Setup Font Fallbacks):
- nạp bảng GPOS vào `NotoSansThai-Bold SDF`, tắt *Clear Dynamic Data On Build* để bản build giữ bảng này, và đặt *Bold Spacing* = 0 (font đã đậm sẵn; giãn đậm sẽ đẩy dấu ra, tạo khe như `เนื้ อ`);
- đặt mặc định `kern, mark, mkmk` trong TMP Settings (text mới và text tạo lúc chạy);
- thêm `mark, mkmk` cho mọi TMP text trong prefab và scene dưới `Assets/Project`. Scene đang mở có thay đổi chưa lưu thì bị bỏ qua (có cảnh báo).

Prefab hoặc scene mới thêm text bằng tay: chạy lại lệnh này.

## Chọn ngôn ngữ

- Lần đầu: theo **quốc gia** của máy, rồi lưu vào save:

  | Quốc gia | Ngôn ngữ |
  |---|---|
  | VN | Tiếng Việt |
  | CN, TW, HK, MO, SG | 中文 (giản thể) |
  | TH | ภาษาไทย |
  | ID | Bahasa Indonesia |
  | Nước khác | English |

  Android đọc quốc gia của SIM, rồi của mạng di động, rồi vùng của locale; iOS đọc vùng trong Cài đặt. Không cần quyền vị trí hay mạng. Không đọc được quốc gia → theo ngôn ngữ hệ thống (Việt/Trung/Thái/Indo), còn lại English.
- Người chơi cũ đã có `user_language` trong save giữ nguyên lựa chọn.
- Settings popup (Home và Game) có hàng **NGÔN NGỮ** với một dropdown (`DropLanguage`, `TMP_Dropdown`): nút hiện ngôn ngữ đang dùng, danh sách xổ xuống ghi tên gốc của 5 ngôn ngữ (`LANGUAGE_NAME_*`) theo thứ tự `SupportedLanguage.All`. Chọn là gọi `Localizes.SetLanguage`, lưu vào save và bắn `Localizes.OnLanguageChanged`: mọi `LocalizeElements` đang bật tự đổi chữ, các màn đặt chữ bằng code (Home ribbon, tên nhân vật và tiêu đề màn trong trận, câu thoại đang chạy, gợi ý booster, thẻ đồng đội) nghe sự kiện này và vẽ lại ngay.
- Prefab do **NTGH > UI > Build Settings Popup Prefab** tạo (`SettingsPopupBuilder.CreateLanguageRow`); đừng sửa tay prefab.
- Test nhanh trong Play Mode: **NTGH > Localization > Switch Language (Play Mode)**.
- **AllTool > ClearPlayerPrefs** xóa lựa chọn → lần chạy sau tự nhận lại theo máy.
- Giả lập quốc gia trong Editor: **NTGH > Localization > Simulate Country > …** (VN, CN, TH, ID, US, Off). Lệnh xóa ngôn ngữ đã lưu, bấm Play là chọn lại như lần cài đầu. Console in `[Localizes] Device country XX -> …`.

## Phạm vi hiện tại

- `LocalizedData.json` (`LocalizedKey`): Settings popup, nút YES/NO, Tap To Continue và các key chung.
- Chữ giao diện còn lại thuộc bảng `UI` của [Content.md](Content.md):
  - Chữ đặt bằng code: `UITexts.cs` (`Assets/Project/Scenes/Scripts/UITexts.cs`), mỗi trường là một `ContentText` key `UI_<TÊN>`, bản gốc tiếng Việt. Dùng `UITexts.X.Get()` hoặc `UITexts.X.Format(args)`; không viết chuỗi cứng mới trong code giao diện.
  - Chữ tĩnh trên prefab và scene: component `LocalizedContentTMP`, key `UI_<ASSET>_<ĐƯỜNG DẪN>`. Gắn hàng loạt bằng **NTGH > Localization > Content > Report Static Prefab Texts** (chỉ liệt kê) rồi **Localize Static Prefab Texts**. Tool bỏ qua TMP đã có `LocalizeElements`, TMP có script trỏ tới (code tự đặt chữ) và các key trong `SkipKeys` (chữ mẫu code tìm theo tên, nhãn debug, ký hiệu như VS, MP).

Dữ liệu game (hội thoại, tên và thẻ nhân vật, phụ đề và video, tên màn, vật phẩm, trang phục, booster) dùng bảng riêng: xem [Content.md](Content.md).
