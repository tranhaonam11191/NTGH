# Giảm dung lượng texture bản 1.7.0

Ngày: 2026-12-25. AAB 1.7.0 trước khi tối ưu: 164 MB (1.6.1: 134 MB).

## Đã làm

- 174 ảnh được đặt override Android = ASTC 6x6, quality 50, giữ nguyên max size đang dùng: Fighters, StageBackgrounds, HomeHouse, LevelTextures, SpecialMove, `Scenes/Sprites`, `Bgr2`, Classic_RPG_GUI, FPS Pack, FX Quest, Real_Fire, Hit & Slashes, ModernGunEffects.
- `Assets/ParticleProFX/Resources` đổi thành `Assets/ParticleProFX/Content`. Unity đóng gói mọi thứ trong `Resources`, nên 24 texture không dùng vẫn vào build. Game chỉ dùng `electricring_sheet` và `lightningSheet` (qua material).

## Kết quả

Tổng dữ liệu texture (tính theo định dạng sau import, chưa nén vào AAB): 246,6 MB xuống 97,2 MB. Kích thước AAB mới: chưa build lại.

## Quy tắc cho ảnh mới

- Ảnh mới cần override Android ASTC 6x6. Để Automatic thì ảnh có cạnh không chia hết cho 4 sẽ không được nén (RGB24/RGBA32).
- Không đặt asset của gói bên thứ ba trong thư mục `Resources` nếu game không gọi `Resources.Load` tới nó.
