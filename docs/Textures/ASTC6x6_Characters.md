# Nén texture nhân vật: ASTC 6x6

Ngày: 2026-12-03. Phạm vi: toàn bộ 14 ảnh trong `Assets/Project/Textures/Characters/`.

## Setting

| Platform | Override | Format | Max size | Quality |
|---|---|---|---|---|
| Android | Có | ASTC 6x6 | 2048 | Normal (50) |
| iOS | Có | ASTC 6x6 | 2048 | Normal (50) |

Trước đây Android/iOS để mặc định:
- Ảnh có cạnh chia hết cho 4 (768×1024, 324×432) bị nén **ETC2 RGBA8** (8 bpp).
- Ảnh có cạnh lẻ (1254×1254, 358×480) **không nén được bằng ETC2** nên Unity để **RGBA32** (32 bpp): 6 MB mỗi ảnh T-Pose.

ASTC không cần kích thước bội số của 4 nên mọi ảnh đều nén được.

## Bộ nhớ (Android, không mipmap)

| Ảnh | Kích thước | Trước | ASTC 6x6 |
|---|---|---|---|
| `*_TPose` (5 ảnh) | 1254×1254 | 6142 KB (RGBA32) | 682 KB |
| DieuDuong, QuaDen, ThaiTu, TranHaoNam | 768×1024 | 768 KB (ETC2) | 342 KB |
| KimMaoHo, LanhDienHo, LapHoa | 358×480 | 671 KB (RGBA32) | 75 KB |
| a_dung / dau_bu `_l01_giao_bao` | 324×432 | 136 KB (ETC2) | 60 KB |

Tổng dữ liệu texture: khoảng 35.2 MB xuống còn khoảng 5.0 MB.

## Chất lượng (PSNR so với PNG gốc, càng cao càng giống)

| Ảnh | ETC2 | ASTC 4x4 | **ASTC 6x6** | ASTC 8x8 |
|---|---|---|---|---|
| AKien_TPose | – | 48.6 | **41.3** | 36.9 |
| CaMap_TPose | – | 49.4 | **42.0** | 37.8 |
| CuongLongVang_TPose | – | 50.1 | **42.1** | 37.3 |
| CuuCa_TPose | – | 49.6 | **42.8** | 38.8 |
| HoaLieu_TPose | – | 52.9 | **46.1** | 41.8 |
| DieuDuong | 36.4 | 46.8 | **39.1** | 34.7 |
| QuaDen | 37.0 | 47.3 | **40.1** | 35.9 |
| ThaiTu | 35.4 | 46.3 | **38.5** | 33.9 |
| TranHaoNam | 36.6 | 46.2 | **39.2** | 35.1 |
| KimMaoHo | – | 41.3 | **34.1** | 30.3 |
| LanhDienHo | – | 42.0 | **34.4** | 30.3 |
| LapHoa | – | 44.2 | **35.8** | 31.4 |
| a_dung_l01_giao_bao | 32.4 | 41.7 | **34.1** | 30.0 |
| dau_bu_l01_giao_bao | 34.3 | 45.2 | **36.8** | 32.5 |

Ở những ảnh trước đây dùng ETC2, ASTC 6x6 **đẹp hơn ETC2 khoảng 2–3 dB mà dung lượng chỉ bằng chưa tới một nửa**.
Các ảnh nhỏ 358×480 và 324×432 có PSNR thấp nhất: khi phóng to 3 lần sẽ thấy hơi răng cưa ở viền tóc. Nếu thấy lỗi trên máy thật, chuyển riêng các ảnh này sang ASTC 4x4.

## Ảnh so sánh

`astc6x6-compare/*.png`: bên trái là ảnh toàn thân (khung đỏ là vùng crop), bên phải là các crop phóng to 3 lần (nearest) của PNG gốc, ETC2 (nếu có), ASTC 4x4, 6x6 và 8x8, ghép trên nền xám.

Cách tạo: nén lại PNG gốc bằng `EditorUtility.CompressTexture` (quality Normal), giải nén qua `Graphics.Blit` rồi đọc ngược pixel về; PSNR tính trên RGB sau khi ghép alpha lên nền xám.
