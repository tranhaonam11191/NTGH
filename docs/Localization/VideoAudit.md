# Kiểm toán Video Cutscene & Intro cho Localization (VideoAudit)

Đã kiểm tra trực tiếp từng khung hình và âm thanh của **11/11 video** theo yêu cầu (9 file trong `Assets/Project/Videos/Cutscenes/`, 1 file màn hình chính `Teddy_Boy_Bgr2_PageTurn.mp4`, và 1 file intro `NTGH_Full_Intro_Clean_Lite.mp4`).

---

## Bảng tổng hợp

| # | Video | Thời lượng | Chữ in sẵn trong hình | Lồng tiếng / Âm thanh | Đề xuất xử lý |
|---|---|---:|---|---|---|
| 1 | `Assets/Project/Videos/Cutscenes/Cutscene_Lv2_Surround.mp4` | ~5s | Không (chỉ có biển hiệu neon chữ Hoa mờ làm nền đường phố Hồng Kông) | Không có âm thanh / không lồng tiếng | **Giữ nguyên video** (dùng chung mọi ngôn ngữ) |
| 2 | `Assets/Project/Videos/Cutscenes/Cutscene_Lv3_MeetTHN.mp4` | ~5s | Không (chỉ có biển hiệu neon mờ làm nền hẻm mưa Hồng Kông) | Không có âm thanh / không lồng tiếng | **Giữ nguyên video** (dùng chung mọi ngôn ngữ) |
| 3 | `Assets/Project/Videos/Cutscenes/Cutscene_Lv6_HacHoGym.mp4` | ~6s | Không | Không có âm thanh / không lồng tiếng | **Giữ nguyên video** (dùng chung mọi ngôn ngữ) |
| 4 | `Assets/Project/Videos/Cutscenes/Cutscene_Lv7_DongAnhMeeting.mp4` | ~5s | Không | Không có âm thanh / không lồng tiếng | **Giữ nguyên video** (dùng chung mọi ngôn ngữ) |
| 5 | `Assets/Project/Videos/Cutscenes/Cutscene_Lv11_KhungLongNight.mp4` | ~5s | Không (chỉ có biển hiệu neon mờ làm nền hẻm mưa Hồng Kông) | Không có âm thanh / không lồng tiếng | **Giữ nguyên video** (dùng chung mọi ngôn ngữ) |
| 6 | `Assets/Project/Videos/Cutscenes/Cutscene_Lv13_HongHungCounter.mp4` | ~5s | Không (chỉ có biển hiệu neon mờ làm nền hẻm Hồng Kông) | Không có âm thanh / không lồng tiếng | **Giữ nguyên video** (dùng chung mọi ngôn ngữ) |
| 7 | `Assets/Project/Videos/Cutscenes/Cutscene_Lv15_ArenaIntro.mp4` | ~6s | Không | Không có âm thanh / không lồng tiếng | **Giữ nguyên video** (dùng chung mọi ngôn ngữ) |
| 8 | `Assets/Project/Videos/Cutscenes/Cutscene_Lv15_HouseFire.mp4` | ~5s | Không (chỉ có biển hiệu neon mờ làm nền phía sau ngọn lửa) | Không có âm thanh / không lồng tiếng | **Giữ nguyên video** (dùng chung mọi ngôn ngữ) |
| 9 | `Assets/Project/Videos/Cutscenes/Cutscene_Lv15_Ending.mp4` | ~6s | Không (chỉ có biển hiệu neon mờ làm nền hẻm mưa Hồng Kông) | Không có âm thanh / không lồng tiếng | **Giữ nguyên video** (dùng chung mọi ngôn ngữ) |
| 10 | `Assets/Project/Scenes/Main/Teddy_Boy_Bgr2_PageTurn.mp4` | ~4.5s | **Có**: chữ trắng lớn **`TEDDY BOY`** in sẵn ở **00:01.8 – 00:03.5**; nền phía sau có chữ thư pháp Hán **`義`** (Nghĩa) và dấu triện (00:01.8 – 00:04.5); khung chuyển trang truyện mờ ở 00:00 – 00:01.8 | Chỉ có SFX (tiếng lật trang giấy 00:00–00:01.5, tiếng trầm 00:02–00:03), **không lồng tiếng** | **Tùy chiến lược thương hiệu**: giữ nguyên nếu dùng thương hiệu quốc tế *Teddy Boy* chung; hoặc render bản clean không chữ `TEDDY BOY` + phủ `LocalizedImage` (tối ưu dung lượng hơn render 5 file MP4 riêng) |
| 11 | `Assets/Project/Scenes/StoryVideo/NTGH_Full_Intro_Clean_Lite.mp4` | ~47s | Không (chỉ có biển neon nhỏ mờ ở nền hẻm tối 00:20–00:25; không có chữ phụ đề in sẵn) | Chỉ có SFX/môi trường (tiếng phòng giam, chuông chuyển cảnh, mưa, còi xe, tiếng mở cửa sắt nhà tù, tiếng bước chân), **không lồng tiếng** | **Giữ nguyên video + dùng phụ đề động** từ `VideoSubs.csv` (9/9 cue đã dịch đủ 4 ngôn ngữ) |

---

## Chi tiết từng video

### Nhóm 1: 9 video cutscene trong `Assets/Project/Videos/Cutscenes/`
Cả 9 clip đều được xuất theo đúng chuẩn Clean (720×1600, không burn phụ đề, không audio track), thoại chạy hoàn toàn trên UI `StoryController` đọc từ `Story.csv`:
1. **`Cutscene_Lv2_Surround.mp4`** (00:00–00:04): Cảnh vây đánh trong hẻm đêm Hồng Kông (nhân vật chính diện áo sơ mi hoa đối diện hai bóng nhân vật tiền cảnh). Biển hiệu neon chữ Hoa mờ phía sau chỉ là bối cảnh trang trí. Không chữ UI, không tiếng nói → **Giữ nguyên**.
2. **`Cutscene_Lv3_MeetTHN.mp4`** (00:00–00:04): Đầu Bự đứng dưới đèn đường mưa đêm, bóng Trần Hạo Nam bước ra từ phía sau. Biển hiệu neon mờ hậu cảnh. Không chữ UI, không tiếng nói → **Giữ nguyên**.
3. **`Cutscene_Lv6_HacHoGym.mp4`** (00:00–00:05): Tiếu Diện Hổ và Quạ Đen đứng dưới đèn treo trong quyền quán tối, các bóng đen tiền cảnh. Không chữ, không tiếng nói → **Giữ nguyên**.
4. **`Cutscene_Lv7_DongAnhMeeting.mp4`** (00:00–00:04): Bóng đen Lạc Đà dưới ánh đèn đỏ giữa Tiếu Diện Hổ và Quạ Đen. Không chữ, không tiếng nói → **Giữ nguyên**.
5. **`Cutscene_Lv11_KhungLongNight.mp4`** (00:00–00:04): Khủng Long mặc áo sơ mi vàng trong hẻm mưa đêm, bóng sát thủ phía sau. Biển neon mờ hậu cảnh. Không chữ UI, không tiếng nói → **Giữ nguyên**.
6. **`Cutscene_Lv13_HongHungCounter.mp4`** (00:00–00:04): Thái Tử (áo khoác tím) đứng giữa, Trần Hạo Nam và đồng đội xuất hiện hai bên, bóng đen phía sau. Biển neon mờ hậu cảnh. Không chữ UI, không tiếng nói → **Giữ nguyên**.
7. **`Cutscene_Lv15_ArenaIntro.mp4`** (00:00–00:05): Đầu Bự và A Dũng giơ găng đấm bốc trên võ đài, nhân vật áo vest (Nghiêm Phong / Quạ Đen) lướt qua tiền cảnh (00:03–00:04), fade đen cuối (00:05). Không chữ, không tiếng nói → **Giữ nguyên**.
8. **`Cutscene_Lv15_HouseFire.mp4`** (00:00–00:04): Biển lửa bùng cháy dữ dội che nửa dưới màn hình trước dãy nhà phố Hồng Kông. Biển neon mờ phía sau. Không chữ UI, không tiếng nói → **Giữ nguyên**.
9. **`Cutscene_Lv15_Ending.mp4`** (00:00–00:05): Quạ Đen bỏ đi để lại A Dũng gục đầu trong mưa (00:00–00:02), chuyển cảnh sang Đầu Bự và Trần Hạo Nam đứng giữa màn mưa (00:03–00:05). Biển neon mờ hậu cảnh. Không chữ UI, không tiếng nói → **Giữ nguyên**.

### Nhóm 2: Video màn hình chính (`Main`)
10. **`Assets/Project/Scenes/Main/Teddy_Boy_Bgr2_PageTurn.mp4`** (00:00–00:04):
    - **Chữ in sẵn**:
      - **00:00 – 00:01.8**: Hiệu ứng lật trang truyện tranh mờ nhanh (motion blur mạnh, chữ trong khung truyện không đọc được).
      - **00:01.8 – 00:03.5**: Chữ trắng đậm in hoa **`TEDDY BOY`** (2 dòng: `TEDDY` / `BOY`) chiếm giữa khung hình; phía sau là đại tự thư pháp **`義`** màu đen trên nền đỏ cùng con dấu đỏ góc trên trái.
      - **00:03.5 – 00:04.5**: Chữ `TEDDY BOY` biến mất, chỉ còn nền đỏ chữ thư pháp `義` và nhân vật ngồi ghế bành.
    - **Âm thanh**: Có track SFX (tiếng lật trang giấy + tiếng trống trầm), **không có lời nói / lồng tiếng**.
    - **Đề xuất**:
      - Vì `TEDDY BOY` là tên tiếng Anh quốc tế chính thức của bộ truyện *Người Trong Giang Hồ* (`古惑仔`), với bản **English** và **Bahasa Indonesia** hoàn toàn có thể **giữ nguyên video này**.
      - Với bản **Tiếng Việt**, **中文 giản thể** (`古惑仔`) và **ภาษาไทย** (`กู๋หว่าไจ๋`): chữ thư pháp `義` mang tính biểu tượng văn hóa Hồng Kông nên giữ nguyên cho mọi ngôn ngữ; riêng dòng chữ **`TEDDY BOY`** (00:01.8–00:03.5) có 2 phương án:
        1. **Gọn nhất (Khuyến nghị)**: Nếu game giữ thương hiệu quốc tế *Teddy Boy* ở màn tiêu đề chung, **giữ nguyên 1 video** cho cả 5 ngôn ngữ.
        2. **Bản địa hóa tối đa**: Render **1 bản video clean duy nhất** (xóa lớp chữ `TEDDY BOY` ở 00:01.8–00:03.5) rồi phủ logo tiêu đề từng ngôn ngữ bằng `LocalizedImage` / TMP fade-in đúng khung giây 00:01.8–00:03.5, hoặc gán bản render riêng vào `MainController.m_localizedClips` (lưu ý sẽ tăng dung lượng build nếu nhúng 4–5 file MP4 riêng).

### Nhóm 3: Video Intro cốt truyện (`StoryVideo`)
11. **`Assets/Project/Scenes/StoryVideo/NTGH_Full_Intro_Clean_Lite.mp4`** (00:00–00:47):
    - **Chữ in sẵn**: **Không có** phụ đề hay bảng chữ in sẵn (bản Clean đã tách hoàn toàn chữ ra `NTGH_Full_Intro_Cues.json`; chỉ có một biển hiệu neon chữ Hoa mờ nhỏ ở sâu trong hẻm tối lúc 00:20–00:25).
    - **Âm thanh**: Có track âm thanh môi trường & hiệu ứng (nhạc trầm phòng giam 00:00–00:10, tiếng chuông chuyển cảnh 00:13–00:18, mưa gió đường phố 00:20–00:30, còi xe & tiếng cánh cổng sắt nhà tù mở 00:34–00:39, tiếng bước chân ra tù 00:39–00:47), **không có lồng tiếng lời thoại**.
    - **Đề xuất**: **Giữ nguyên 1 video duy nhất + hiển thị phụ đề động** qua `StoryVideoController` và bảng `VideoSubs.csv` (đã dịch đủ 9/9 cue sang 4 ngôn ngữ).
