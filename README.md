# NTGH

Game Unity match-3 RPG: cốt truyện theo arc, mỗi màn là một trận đấu match-3.

## Backlog

Theo dõi tính năng đã làm, cần test và còn tồn đọng tại **[NTGH Backlog](https://claude.ai/artifact/6Gho5acuvy33aBZroRNQpW)** (Claude Sheets, cần được share để xem).

- Sheet **Backlog**: mỗi dòng là một tính năng, gồm phiên bản, trạng thái (Backlog, Đang làm, Đang chờ, Cần test, Đã xong), mảng, commit, ngày và ghi chú/cách test.
- Sheet **Phiên bản**: mỗi dòng là một phiên bản (`bundleVersion` trong Player Settings), kèm version code, ngày phát hành và số mục còn lại.

Cập nhật backlog sau mỗi task: thêm hoặc sửa dòng của tính năng, ghi commit và đổi trạng thái. Khi tăng `bundleVersion`, thêm một dòng ở sheet Phiên bản. Mục chưa gán phiên bản ghi là `Chưa xếp`.

## Bắt đầu

- Unity **6000.6.1f1** (khớp `ProjectSettings/ProjectVersion.txt`).
- Chạy thử: mở `Assets/Project/Scenes/Intro.unity` rồi bấm Play.
- Build qua **File > Build Profiles**.

Kiến trúc, lệnh test và quy ước code: xem [CLAUDE.md](CLAUDE.md) và [AGENTS.md](AGENTS.md).
