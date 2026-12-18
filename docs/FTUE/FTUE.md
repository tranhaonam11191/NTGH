# FTUE (trải nghiệm người chơi mới)

Tài liệu này mô tả luồng FTUE hiện tại của NTGH: game mở dần tính năng nào sau màn nào, tutorial nào chạy ở đâu, cờ nào được lưu và code nằm ở file nào. Khi đổi luồng FTUE, cập nhật file này cùng lúc với code.

## Tổng quan theo màn

| Mốc | Người chơi thấy gì | Về Home? |
|---|---|---|
| Mở game lần đầu | Video intro, thoại mở đầu Màn 1 trên nền `StoryIntro`, rồi vào thẳng trận Màn 1 (bỏ qua Home). | Không |
| Màn 1 (trận FTUE) | Không có nút Settings, thua không có nút về Home, không tốn tim, không đồng đội. | Không, Next sang thẳng Màn 2 |
| Màn 2 | Trận thường. Nếu thua và về Home: Home **ẩn** NHÀ CỬA, TRANG PHỤC, VŨ KHÍ, ĐỘI HÌNH. | |
| Thắng Màn 2 | Mở **Đội hình**. Ép về Home: tặng thẻ Hàn Hàn, tutorial ĐỘI HÌNH. | Có |
| Thắng Màn 3 | Mở **Nhà cửa**. Ép về Home: hiện nút NHÀ CỬA, tutorial NHÀ CỬA. (Trần Hạo Nam đến từ thoại Victory của Màn 3.) | Có |
| Vào trận Màn 4 | Lần đầu gặp thẻ hỗ trợ của địch (Tiếu Diện Hổ): đầu trận hiện hiệu ứng mở thẻ mới và người chơi nhận thẻ. Mỗi thẻ trong `LevelData.enemyTeammates` mà người chơi chưa có đều làm vậy, ở mọi màn (trừ Đấu tự do). Thẻ `Enemy` chỉ vào bộ sưu tập, không vào đội hình. | |
| Thắng Màn 4 | Mở **Trang phục**. Ép về Home: hiện nút TRANG PHỤC, tutorial TRANG PHỤC. Quảng cáo xen kẽ bắt đầu từ trận thắng này. | Có |
| Thắng Màn 5 | Mở **Vũ khí** và **mua thẻ đồng đội** (chỉ thẻ nguồn `Shop`, mở bằng vàng hoặc quảng cáo; thẻ `Story` không bán). Ép về Home: hiện nút VŨ KHÍ, tutorial VŨ KHÍ. Mở mua thẻ không có tutorial. Xong tutorial VŨ KHÍ thì mở **Đấu tự do**: hiện nút TỰ DO, tutorial TỰ DO. | Có |
| Từ Màn 6 | Không còn FTUE. Next sang thẳng màn kế. | Không |

"Thắng Màn N" nghĩa là bấm Next trên popup thắng. Nếu màn kế có story video chưa xem, video phát trước rồi mới vào Home.

## Chi tiết từng bước

### 1. Vào game lần đầu: thẳng vào Màn 1
`Intro` → `Main` (`MainController` phát video intro) → `SOManager.LoadHome()`. Hàm này lần lượt:
1. phát story video của màn hiện tại nếu chưa xem;
2. nếu chưa qua Màn 1 (`!HasCompletedLevel1()`) thì gọi `EnterLevel1FTUE()`: bỏ qua Home, phát thoại Start của Màn 1 trên nền scene `StoryIntro` (dùng chung `PlayCurrentLevel()`), hết thoại mới tải scene trận. Nếu thoại đã xem thì vào trận luôn;
3. ngược lại mới tải scene Home.

Vì vậy trước khi thắng Màn 1, người chơi không bao giờ thấy Home.

### 2. Trận Màn 1
`GameController.m_IsFtueBattle` được chốt lúc `Setup` (thắng Màn 1 sẽ bật cờ ngay giữa trận, nên không đọc lại sau đó):
- Ẩn nút Settings và chặn `OnClickSettings`.
- Popup thua chỉ có Chơi lại (`allowHome: false`).
- Màn 1 không tốn tim (`SOManager.IsHeartFreeLevel(1)`).
- Đồng đội lấy từ `fixedPlayerTeammates` của LevelData (Màn 1–2 để trống), vì Đội hình chưa mở.

Thắng thì `AdvanceAfterWin` ghi `ftue_level1_completed = true`, `level = 1`.

### 3. Nút Home bị ẩn theo mốc
`HomeController.Start` gọi `RefreshTeammateFeatureVisibility()` và `RefreshHomeFeatureVisibility()`:

| Nút (GameObject) | Hiện khi | Gate |
|---|---|---|
| ĐỘI HÌNH (`BtnTeammates`) | thắng Màn 2 | `TeammateFeatureGate.SquadUnlockAfterLevelNumber = 2` |
| NHÀ CỬA (`BtnHouse`) | thắng Màn 3 | `HomeFeatureGate.HouseUnlockAfterLevelNumber = 3` |
| TRANG PHỤC (`BtnOutfit`) | thắng Màn 4 | `HomeFeatureGate.OutfitUnlockAfterLevelNumber = 4` |
| VŨ KHÍ (`BtnWeapon`) | thắng Màn 5 | `HomeFeatureGate.WeaponUnlockAfterLevelNumber = 5` |
| NHÂN VẬT (`BtnCharacter`, tạo lúc chạy) | thắng Màn 2 (cùng ĐỘI HÌNH) hoặc đã mở TRANG PHỤC | `HomeCharacterMode.IsUnlocked`. Nút nâng cấp trang phục bên trong chỉ hiện khi đã mở TRANG PHỤC. Không có tutorial riêng. |

Nút được tìm theo tên nếu trường tương ứng trên `HomeController` (`m_teammateButton`, `m_houseButton`, `m_outfitButton`, `m_weaponButton`) để trống. Các hàm `OnClickHouse/Outfit/Weapon/Teammates` cũng tự chặn khi tính năng chưa mở.

Nút CỐT TRUYỆN (`BtnPlay`, trường `m_playButton`; trước đây là CHƠI) luôn nằm **giữa đáy màn hình** (`anchoredPosition.x = 0`), dù NHÀ CỬA đã mở hay chưa. NHÀ CỬA là nút icon vuông ở góc dưới bên trái, không đẩy CỐT TRUYỆN lệch tâm.

NHÂN VẬT (`BtnCharacter`) là nút icon vuông ở góc dưới bên **phải**, đối xứng NHÀ CỬA, icon là avatar của nhân vật đang đứng ở Home. `HomeCharacterMode` nhân bản nó từ `BtnHouse` lúc chạy (cùng nút Back, nút CHỌN NHÂN VẬT nhân bản từ `BtnPlay`, mũi tên nâng cấp nhân bản từ `BtnUpgradeDoor`). Bấm vào thì giống house mode: toàn bộ HUD trượt ra ngoài, chỉ còn nhân vật, mũi tên **TRANG PHỤC** cạnh nhân vật (mở popup trang phục của nhân vật đó, `HomeController.OnClickOutfit`) và nút **CHỌN NHÂN VẬT** ở giữa đáy (popup các thẻ đã mở khóa có ảnh toàn thân, chọn thì `HomeHero.SetCard`). House mode cũng trượt NHÂN VẬT, nhóm nút phải, TỰ DO và dải tên màn ra ngoài (`HomeHouseUpgradeMode.AddExtraHud`).

Nút TỰ DO (`BtnFreePlay`, trường `m_freePlayButton`) nằm ngay dưới CỐT TRUYỆN và chỉ hiện khi `FreeBattleGate.IsUnlocked`: đã mở VŨ KHÍ, không còn bước Đội hình hay Home nào dang dở. Khi TỰ DO còn ẩn, CỐT TRUYỆN và dải tên màn (`StageRibbon`) hạ xuống `FreePlayRowDrop` (110) để lấp chỗ trống. Xem `HomeController.RefreshPlayButtonLayout` và `RefreshFreePlayVisibility`.

### 4. Ép về Home sau màn mở khóa
`SOManager.ContinueAfterWin` (nút Next của popup thắng) gọi `LoadHome()` thay vì vào màn kế khi còn FTUE dang dở:
`HasPendingTeammateOnboarding() || HasPendingHomeFeatureOnboarding()`.

### 5. Chuỗi tutorial trên Home
`HomeController.RunHomeOnboarding()` chạy khi Home mở và còn bước dang dở, theo thứ tự cố định. Mỗi bước chờ màn hình nó mở (popup SS.UI hoặc house mode) đóng hẳn rồi mới sang bước sau (`WaitForHomeIdle`):

1. **Đồng đội** (sau Màn 2)
   - Popup tặng thẻ `TeammateFeatureGate.IntroCardIds` (`tm_han_han`), nút "TIẾP TỤC". Bấm xong: `teammate_intro_cards_claimed = true`, thẻ tự vào đội.
   - Overlay tối màn hình, khoét lỗ quanh ĐỘI HÌNH: *"Bạn vừa có đồng đội mới! Chạm ĐỘI HÌNH để xếp đội trước khi vào trận."* Bấm vào thì mở `TeammateSquadPopupController.OpenForTutorial` (thẻ intro được làm nổi bật, ẩn phần mua thẻ). Đóng popup thì `teammate_squad_tutorial_done = true`.
2. **Nhà cửa** (sau Màn 3): overlay quanh NHÀ CỬA: *"Đã mở khóa Nhà cửa! Chạm NHÀ CỬA để dùng vàng sửa sang căn nhà."* Bấm thì vào house mode (`HomeHouseUpgradeMode.EnterHouseMode`).
3. **Trang phục** (sau Màn 4): overlay quanh TRANG PHỤC: *"Đã mở khóa Trang phục! Chạm TRANG PHỤC để thay đồ và chọn trang phục (chỉ làm đẹp, không đổi máu)."* Bấm thì mở popup chọn trang phục.
4. **Vũ khí** (sau Màn 5): overlay quanh VŨ KHÍ: *"Đã mở khóa Vũ khí! Chạm VŨ KHÍ để trang bị vũ khí mạnh hơn."* Bấm thì mở popup chọn vũ khí.
   Từ 1.7.0, trong trận ô vũ khí (hàng "Hỗ trợ phe ta") chỉ hiện khi đã trang bị vũ khí; trước Màn 5 ô này ẩn.
5. **Đấu tự do** (sau khi xong cả 4 bước trên): nút TỰ DO hiện ra, overlay quanh nó: *"Đã mở khóa Đấu tự do! Chạm TỰ DO để tự chọn đấu thủ và thẻ cho cả hai bên."* Bấm thì ghi `free_battle_tutorial_done = true` và mở màn xếp đội hình `FreeBattleSetup` (`HomeController.RunFreePlayTutorial`).

Ở bước 2–5, cờ `home_*_tutorial_done` được ghi ngay khi người chơi bấm vào nút được khoanh. Overlay (`HomeSquadTutorialOverlay`) chặn mọi chạm ngoài lỗ khoét, nên người chơi phải bấm đúng nút. Nếu tắt game giữa chừng, lần mở Home sau chạy tiếp từ bước còn dở.

Chỉ khi không còn bước FTUE nào, Home mới hỏi "chơi tiếp cốt truyện mới" của chế độ chơi lại (`TryPromptContinueLatestStory`).

### 6. Gợi ý "Nhân vật ở Home" (màn chi tiết thẻ)
Không nằm trong chuỗi trên Home. Lần đầu người chơi mở chi tiết một thẻ **đã sở hữu, có trang phục Home và chưa đứng ở Home** (thường là Trần Hạo Nam sau Màn 3, mở từ Đội hình hoặc Bộ sưu tập), ô "NHÂN VẬT Ở HOME" ở đầu danh sách hiện chữ vàng *"MỚI! Bấm ĐẶT RA HOME…"* và nút ĐẶT RA HOME nhấp nháy. Thẻ Đầu Bự (có sẵn từ đầu) không hiện gợi ý khi Đầu Bự đang đứng ở Home. Bấm nút thì `home_hero_tutorial_done = true`. Chi tiết luồng: `docs/HomeHero/HomeHero.md`.

## Dữ liệu lưu (`User.data`)

| Trường | File | Ghi khi |
|---|---|---|
| `ftue_level1_completed` | `UserData_Core.cs` | Thắng Màn 1 |
| `teammate_squad_unlocked` | `Teammates/UserData_TeammateOnboarding.cs` | Thắng Màn 2 |
| `teammate_intro_cards_claimed` | như trên | Nhận thẻ Hàn Hàn |
| `teammate_squad_tutorial_done` | như trên | Đóng popup Đội hình tutorial |
| `teammate_shop_unlocked` | như trên | Thắng Màn 5 |
| `home_house_unlocked` / `home_house_tutorial_done` | `UserData_HomeFeatures.cs` | Thắng Màn 3 / bấm NHÀ CỬA trong tutorial |
| `home_outfit_unlocked` / `home_outfit_tutorial_done` | như trên | Thắng Màn 4 / bấm TRANG PHỤC trong tutorial |
| `home_weapon_unlocked` / `home_weapon_tutorial_done` | như trên | Thắng Màn 5 / bấm VŨ KHÍ trong tutorial |
| `home_feature_gate_version` | như trên | Lần chuyển đổi save đầu tiên |
| `home_hero_tutorial_done` | `Home/UserData_HomeHero.cs` | Bấm ĐẶT RA HOME trong chi tiết thẻ |
| `free_battle_tutorial_done` | `FreeBattle/UserData_FreeBattle.cs` | Bấm TỰ DO trong tutorial. Không có cờ mở khóa riêng: TỰ DO mở theo `FreeBattleGate.IsUnlocked`. |

Các cờ mở khóa được lưu riêng: `level` chỉ có thể mở thêm, không bao giờ khóa lại, nên **chơi lại từ đầu** (`level = 0`) vẫn giữ nút và không chạy lại FTUE. `ftue_level1_completed` cũng được giữ, nên chơi lại không bị ép vào Màn 1 FTUE.

### Chuyển đổi save cũ
- `EnsureCampaignDefaults`: save có `level >= 1` hoặc đã mở Đội hình được coi là đã qua Màn 1.
- `EnsureTeammateOnboardingDefaults`: mở Đội hình / mua thẻ theo `level`.
- `EnsureHomeFeatureGateDefaults` (chạy một lần, trong `User.MigrateLegacyPlayerPrefs`): mở NHÀ CỬA / TRANG PHỤC / VŨ KHÍ theo `level` (hoặc `replay_main_level` nếu đang chơi lại), **và đánh dấu luôn tutorial của các nút đó là đã xong**, vì người chơi cũ đã dùng các nút này. Save mới (`level = 0`) không mở gì. Ví dụ: save cũ đang ở Màn 3 (đã thắng 2 màn) sẽ không thấy ba nút này cho tới khi thắng Màn 3, rồi nhận tutorial NHÀ CỬA như người chơi mới.

## Bản đồ code

| Việc | File |
|---|---|
| Chọn Home hay Màn 1 FTUE, ép về Home sau màn mở khóa, ghi cờ khi thắng | `Assets/Project/Scenes/Scripts/SOManager.cs` (`LoadHome`, `EnterLevel1FTUE`, `ContinueAfterWin`, `AdvanceAfterWin`) |
| Hạn chế trong trận Màn 1 | `Assets/Project/Scenes/Scripts/GameController.cs` (`m_IsFtueBattle`) |
| Ẩn/hiện nút Home, chuỗi tutorial | `Assets/Project/Scenes/Home/HomeController.cs` (`RefreshHomeFeatureVisibility`, `RunHomeOnboarding`) |
| Overlay khoét lỗ quanh nút | `Assets/Project/Scenes/Home/HomeSquadTutorialOverlay.cs` |
| Mốc mở NHÀ CỬA / TRANG PHỤC / VŨ KHÍ | `Assets/Project/Scenes/Home/HomeFeatureGate.cs` |
| Nút NHÂN VẬT, chế độ nhân vật (nâng cấp trang phục, chọn nhân vật) | `Assets/Project/Scenes/Home/HomeCharacterMode.cs` |
| Mốc mở Đấu tự do | `Assets/Project/Scenes/Scripts/FreeBattle/FreeBattleGate.cs` |
| Mốc mở Đội hình, mua thẻ, thẻ intro | `Assets/Project/Scenes/Scripts/Teammates/TeammateFeatureGate.cs` |
| Popup Đội hình ở chế độ tutorial | `Assets/Project/Screens/TeammateSquadPopup/TeammateSquadPopupController.cs` (`OpenForTutorial`) |
| Cờ lưu | `UserData_Core.cs`, `UserData_Campaign.cs`, `Teammates/UserData_TeammateOnboarding.cs`, `UserData_HomeFeatures.cs` |
| Quảng cáo xen kẽ bắt đầu từ Màn 4 | `Assets/Project/Scenes/Scripts/UserData_Ads.cs` (`InterstitialFirstLevelNumber`) |

### Thêm một bước FTUE mở nút Home mới
1. Thêm giá trị vào `HomeFeatureGate.Feature`, `All` và hằng `...UnlockAfterLevelNumber`.
2. Thêm cặp cờ `home_<x>_unlocked` / `home_<x>_tutorial_done` vào `UserData_HomeFeatures.cs` và các `switch` trong file đó. Nếu save cũ cần được coi là đã học bước mới, tăng `HomeFeatureGateVersion` và viết nhánh chuyển đổi cho phiên bản mới; đừng đổi tên trường JSON cũ.
3. Trong `HomeController`, thêm trường nút, tên GameObject, thông điệp và hàm mở tính năng vào các `switch`.
4. Cập nhật bảng ở đầu tài liệu này.

## Cách kiểm tra
1. **AllTool > ClearPlayerPrefs**, rồi Play từ `Assets/Project/Scenes/Intro.unity`.
2. Sau video intro, thoại mở đầu chạy trên nền StoryIntro, rồi game vào trận Màn 1: không có nút Settings; thua chỉ có Chơi lại.
3. Thắng Màn 1, Next sang Màn 2. Thua Màn 2 rồi về Home: không có ĐỘI HÌNH, NHÀ CỬA, TRANG PHỤC, VŨ KHÍ.
4. Thắng Màn 2: về Home, nhận thẻ Hàn Hàn, tutorial ĐỘI HÌNH.
5. Thắng Màn 3: về Home, nút NHÀ CỬA hiện và được khoanh; bấm vào thì vào house mode.
6. Thắng Màn 4: tutorial TRANG PHỤC. Thắng Màn 5: tutorial VŨ KHÍ, đóng popup vũ khí thì nút TỰ DO hiện ra kèm tutorial TỰ DO; bấm vào mở màn xếp đội hình tự do. Trước đó Home chỉ có CỐT TRUYỆN, nằm thấp hơn. Thắng Màn 6: Next sang thẳng Màn 7.
7. Tắt game khi overlay đang hiện rồi mở lại: Home chạy lại đúng bước đó.

Có thể nhảy màn nhanh bằng Debug screen (`SOManager.ForceLoadLevel`): các gate cũng mở theo `level` đã lưu (chỉ mở thêm, không khóa lại), nên nhảy tới Màn 4 rồi về Home sẽ thấy NHÀ CỬA và chạy tutorial của nó.

## Điểm cần lưu ý
- Thẻ intro được tự xếp vào đội **trước** khi mở popup Đội hình tutorial, nên lời nhắc trong popup có thể hiện ngay câu "Đội hình đã sẵn sàng" và nút XUẤT TRẬN không nhấp nháy.
- Màn 1 chỉ khóa Settings và nút Home. Không có hướng dẫn thao tác match-3 riêng; nếu có thì nằm trong thoại Start của LevelData.
- Tutorial NHÀ CỬA chỉ dẫn tới house mode, chưa chỉ vào nút nâng cấp từng phần nhà.
