/// <summary>
/// UI text built in code (titles, buttons, toasts, hints), with its Vietnamese source. Exported to the <c>UI</c>
/// content table (NTGH &gt; Localization &gt; Content &gt; Export Source CSVs) and translated there; keep the
/// <c>{n}</c> placeholders and rich-text tags. Words shared with the Settings popup use <see cref="LocalizedKey"/>.
/// Read the text when you show it (<c>Get()</c> / <c>Format()</c>), never cache it, so a language change applies.
/// </summary>
public static class UITexts
{
    static ContentText T(string key, string source) => new ContentText("UI_" + key, source);

    // Shared
    public static readonly ContentText StageNumber = T("STAGE_NUMBER", "MÀN {0}");
    public static readonly ContentText StageNumberWithName = T("STAGE_NUMBER_WITH_NAME", "MÀN {0} · {1}");
    public static readonly ContentText StageTitle = T("STAGE_TITLE", "MÀN {0}\n{1}");
    public static readonly ContentText Weapon = T("WEAPON", "VŨ KHÍ");
    public static readonly ContentText Outfit = T("OUTFIT", "TRANG PHỤC");
    public static readonly ContentText House = T("HOUSE", "NHÀ CỬA");
    public static readonly ContentText Continue = T("CONTINUE", "TIẾP TỤC");
    public static readonly ContentText Cancel = T("CANCEL", "HỦY");
    public static readonly ContentText Close = T("CLOSE", "ĐÓNG");
    public static readonly ContentText Notice = T("NOTICE", "THÔNG BÁO");
    public static readonly ContentText Select = T("SELECT", "CHỌN");
    public static readonly ContentText InUse = T("IN_USE", "ĐANG DÙNG");
    public static readonly ContentText SelectItem = T("SELECT_ITEM", "CHỌN VẬT PHẨM");
    public static readonly ContentText HeartsFull = T("HEARTS_FULL", "ĐẦY");
    public static readonly ContentText NewBadge = T("NEW_BADGE", "MỚI");
    public static readonly ContentText Locked = T("LOCKED", "KHÓA");
    public static readonly ContentText UnlockLevelShort = T("UNLOCK_LEVEL_SHORT", "Màn {0}");
    public static readonly ContentText AdProgress = T("AD_PROGRESS", "Đã xem quảng cáo ({0}/{1})");
    public static readonly ContentText NotEnoughGoldToUnlock = T("NOT_ENOUGH_GOLD_UNLOCK", "Không đủ tiền để mở khóa!");
    public static readonly ContentText AdNotReady = T("AD_NOT_READY", "Quảng cáo chưa sẵn sàng, thử lại sau!");
    public static readonly ContentText DefaultHeroName = T("DEFAULT_HERO_NAME", "Đầu Bự");

    // Home: feature unlock tutorials
    public static readonly ContentText TutorialFreeBattle = T("TUTORIAL_FREE_BATTLE", "Đã mở khóa Đấu tự do!\nChạm <color=#FFD147>TỰ DO</color> để tự chọn đấu thủ và thẻ cho cả hai bên.");
    public static readonly ContentText TutorialHouse = T("TUTORIAL_HOUSE", "Đã mở khóa Nhà cửa!\nChạm <color=#FFD147>NHÀ CỬA</color> để dùng vàng sửa sang căn nhà.");
    public static readonly ContentText TutorialOutfit = T("TUTORIAL_OUTFIT", "Đã mở khóa Trang phục!\nChạm <color=#FFD147>TRANG PHỤC</color> để thay đồ và đổi diện mạo nhân vật ở màn Home.");
    public static readonly ContentText TutorialWeapon = T("TUTORIAL_WEAPON", "Đã mở khóa Vũ khí!\nChạm <color=#FFD147>VŨ KHÍ</color> để trang bị vũ khí mạnh hơn.");
    public static readonly ContentText TutorialSquad = T("TUTORIAL_SQUAD", "Bạn vừa có đồng đội mới!\nChạm <color=#FFD147>ĐỘI HÌNH</color> để xếp đội trước khi vào trận.");
    public static readonly ContentText HouseNextLevelSoon = T("HOUSE_NEXT_LEVEL_SOON", "Cấp nâng cấp tiếp theo sẽ sớm ra mắt!");

    // Campaign end / replay (SOManager)
    public static readonly ContentText ComingSoonTitle = T("COMING_SOON_TITLE", "Sắp ra mắt");
    public static readonly ContentText ComingSoonMessage = T("COMING_SOON_MESSAGE", "Bạn đã hoàn thành toàn bộ cốt truyện hiện có!\nChương mới đang được phát triển, hãy đón chờ bản cập nhật tiếp theo.\n\nBạn có muốn chơi lại từ đầu? Tiến độ hiện tại được giữ lại, khi có chương mới bạn có thể quay về chơi tiếp.");
    public static readonly ContentText ReplayFromStart = T("REPLAY_FROM_START", "Chơi lại");
    public static readonly ContentText GoHome = T("GO_HOME", "Về nhà");
    public static readonly ContentText NewStoryTitle = T("NEW_STORY_TITLE", "Cốt truyện mới");
    public static readonly ContentText NewStoryMessage = T("NEW_STORY_MESSAGE", "Đã có chương mới! Bạn có muốn tiếp tục cốt truyện từ lần chơi trước (Màn {0})?\n\n<color=#FF5A5A>Lưu ý: toàn bộ dữ liệu của lần chơi lại (tiến độ, vàng, vật phẩm, đồng đội... nhận được từ khi chơi lại) sẽ bị mất và không thể khôi phục.</color>");
    public static readonly ContentText ContinueStory = T("CONTINUE_STORY", "Chơi tiếp");
    public static readonly ContentText Later = T("LATER", "Để sau");

    // Battle
    public static readonly ContentText BoosterPickTarget = T("BOOSTER_PICK_TARGET", "Chọn mục tiêu trên bàn cờ");
    public static readonly ContentText BoosterUnlockAtStage = T("BOOSTER_UNLOCK_AT_STAGE", "Mở khóa ở Màn {0}!");
    public static readonly ContentText BoosterWaitForBoard = T("BOOSTER_WAIT_FOR_BOARD", "Đợi các ô rơi xong nhé!");
    public static readonly ContentText BattleSupportAlly = T("BATTLE_SUPPORT_ALLY", "HỖ TRỢ PHE TA");
    public static readonly ContentText BattleSupportEnemy = T("BATTLE_SUPPORT_ENEMY", "HỖ TRỢ ĐỊCH");
    public static readonly ContentText FreeBattleTitle = T("FREE_BATTLE_TITLE", "ĐẤU TỰ DO");
    public static readonly ContentText Rematch = T("REMATCH", "ĐẤU LẠI");
    public static readonly ContentText ChangeSquad = T("CHANGE_SQUAD", "ĐỔI ĐỘI HÌNH");
    public static readonly ContentText BackHome = T("BACK_HOME", "VỀ HOME");
    public static readonly ContentText Victory = T("VICTORY", "CHIẾN THẮNG");
    public static readonly ContentText Defeat = T("DEFEAT", "THẤT BẠI");
    public static readonly ContentText OutOfHealth = T("OUT_OF_HEALTH", "Bạn đã hết máu!");
    public static readonly ContentText GoldLost = T("GOLD_LOST", "-{0:N0} Tiền");
    public static readonly ContentText Warning = T("WARNING", "CẢNH BÁO");
    public static readonly ContentText LoseGoldWarning = T("LOSE_GOLD_WARNING", "Thua trận sẽ bị mất <color=#FF5C77>{0:N0}</color> tiền!");
    public static readonly ContentText LoseGoldWarningNoAmount = T("LOSE_GOLD_WARNING_NO_AMOUNT", "Thua trận sẽ bị mất tiền!");
    public static readonly ContentText ReviveHint = T("REVIVE_HINT", "Hồi phục máu để tiếp tục chiến đấu ngay.");
    public static readonly ContentText YouWin = T("YOU_WIN", "BẠN THẮNG");
    public static readonly ContentText YouLose = T("YOU_LOSE", "BẠN THUA");

    // Story
    public static readonly ContentText TapToSkip = T("TAP_TO_SKIP", "Chạm để bỏ qua ›");

    // Booster intro / buy booster
    public static readonly ContentText Claim = T("CLAIM", "NHẬN");
    public static readonly ContentText BoostersUnlockedCount = T("BOOSTERS_UNLOCKED_COUNT", "MỞ KHÓA {0} BOOSTER MỚI!");
    public static readonly ContentText BoosterUnlocked = T("BOOSTER_UNLOCKED", "MỞ KHÓA BOOSTER MỚI!");
    public static readonly ContentText BoosterFreeUses = T("BOOSTER_FREE_USES", "{0}\n<color=#29EBE0>Tặng +{1} lượt dùng miễn phí!</color>");
    public static readonly ContentText BoostersUnlockedAll = T("BOOSTERS_UNLOCKED_ALL", "Tất cả booster mới sẽ được mở khóa ngay vào thanh chiến đấu!");
    public static readonly ContentText BuyBoosterTitle = T("BUY_BOOSTER_TITLE", "MUA BOOSTER");
    public static readonly ContentText OwnedCount = T("OWNED_COUNT", "Đang có: <color=#29EBE0>{0}</color>");

    // Hearts
    public static readonly ContentText OutOfHeartsTitle = T("OUT_OF_HEARTS_TITLE", "HẾT TIM");
    public static readonly ContentText BuyHeartsTitle = T("BUY_HEARTS_TITLE", "MUA TIM");
    public static readonly ContentText HeartsFullCount = T("HEARTS_FULL_COUNT", "Tim đã đầy ({0}/{0})");
    public static readonly ContentText NextHeartIn = T("NEXT_HEART_IN", "Hồi +1 tim sau: <color=#29EBE0>{0}</color>");
    public static readonly ContentText OutOfHeartsMessage = T("OUT_OF_HEARTS_MESSAGE", "Bạn đã hết tim để vào trận!\nMua <color=#FFD15C>FULL {0} TIM</color> bằng tiền hoặc xem QC nhận <color=#29EBE0>+1 tim</color>.");
    public static readonly ContentText BuyHeartsMessage = T("BUY_HEARTS_MESSAGE", "Mua <color=#FFD15C>FULL {0} TIM</color> bằng tiền hoặc xem QC nhận <color=#29EBE0>+1 tim</color>.");
    public static readonly ContentText HeartsFullMessage = T("HEARTS_FULL_MESSAGE", "Tim của bạn đã đầy. Sẵn sàng chiến đấu!");
    public static readonly ContentText HeartsFullToast = T("HEARTS_FULL_TOAST", "Tim đã đầy!");
    public static readonly ContentText PlusOneHeart = T("PLUS_ONE_HEART", "+1 Tim");
    public static readonly ContentText HeartsRefilled = T("HEARTS_REFILLED", "Đã hồi đầy {0} tim!");

    // Gold
    public static readonly ContentText FreeGoldTitle = T("FREE_GOLD_TITLE", "NHẬN TIỀN MIỄN PHÍ");
    public static readonly ContentText FreeGoldMessage = T("FREE_GOLD_MESSAGE", "Xem quảng cáo để nhận ngay\n<color=#FFD15C>+{0:N0}</color> tiền miễn phí!");
    public static readonly ContentText GoldReceived = T("GOLD_RECEIVED", "+{0:N0} tiền!");

    // Card detail / collection
    public static readonly ContentText CardDetailTitle = T("CARD_DETAIL_TITLE", "CHI TIẾT ĐỒNG ĐỘI");
    public static readonly ContentText CardStatusDeployed = T("CARD_STATUS_DEPLOYED", "ĐANG XUẤT TRẬN");
    public static readonly ContentText CardStatusEnemy = T("CARD_STATUS_ENEMY", "THẺ ĐỊCH");
    public static readonly ContentText CardStatusOwned = T("CARD_STATUS_OWNED", "ĐÃ SỞ HỮU");
    public static readonly ContentText CardStatusLocked = T("CARD_STATUS_LOCKED", "CHƯA MỞ KHÓA");
    public static readonly ContentText CardStatusStory = T("CARD_STATUS_STORY", "CỐT TRUYỆN");
    public static readonly ContentText HomeHeroHeader = T("HOME_HERO_HEADER", "NHÂN VẬT Ở HOME");
    public static readonly ContentText HomeHeroNotOwned = T("HOME_HERO_NOT_OWNED", "CHƯA SỞ HỮU");
    public static readonly ContentText HomeHeroOnHome = T("HOME_HERO_ON_HOME", "ĐÃ ĐẶT RA HOME");
    public static readonly ContentText HomeHeroPlace = T("HOME_HERO_PLACE", "ĐẶT RA HOME");
    public static readonly ContentText HomeHeroOwnHint = T("HOME_HERO_OWN_HINT", "Sở hữu thẻ này để đưa nhân vật ra đứng ở màn hình chính.");
    public static readonly ContentText HomeHeroNewHint = T("HOME_HERO_NEW_HINT", "MỚI! Bấm ĐẶT RA HOME để nhân vật này đứng ở màn hình chính, rồi mua trang phục ở nút TRANG PHỤC.");
    public static readonly ContentText HomeHeroOnHomeHint = T("HOME_HERO_ON_HOME_HINT", "Nhân vật đang đứng ở Home. Đổi trang phục ở nút TRANG PHỤC trên Home.");
    public static readonly ContentText HomeHeroPlaceHint = T("HOME_HERO_PLACE_HINT", "Bấm ĐẶT RA HOME để nhân vật này đứng ở màn hình chính.");
    public static readonly ContentText CollectionTitle = T("COLLECTION_TITLE", "BỘ SƯU TẬP");

    // Teammate cards
    public static readonly ContentText CardEmpty = T("CARD_EMPTY", "TRỐNG");
    public static readonly ContentText CardAdd = T("CARD_ADD", "THÊM THẺ");
    public static readonly ContentText CardSlot = T("CARD_SLOT", "Ô {0}");
    public static readonly ContentText CardBadgeAttack = T("CARD_BADGE_ATTACK", "CÔNG");
    public static readonly ContentText CardBadgeHeal = T("CARD_BADGE_HEAL", "HỒI");
    public static readonly ContentText CardBadgeDefense = T("CARD_BADGE_DEFENSE", "THỦ");

    // Card reward
    public static readonly ContentText RewardTapToFlip = T("REWARD_TAP_TO_FLIP", "CHẠM ĐỂ LẬT");
    public static readonly ContentText RewardTapToContinue = T("REWARD_TAP_TO_CONTINUE", "Chạm để tiếp tục");
    public static readonly ContentText RewardOpenAll = T("REWARD_OPEN_ALL", "MỞ HẾT");
    public static readonly ContentText RewardEnemyCardTitle = T("REWARD_ENEMY_CARD_TITLE", "THẺ ĐỊCH MỚI!");
    public static readonly ContentText RewardOneCardTitle = T("REWARD_ONE_CARD_TITLE", "CHIÊU MỘ ĐỒNG ĐỘI MỚI!");
    public static readonly ContentText RewardCardsTitle = T("REWARD_CARDS_TITLE", "ĐỒNG ĐỘI MỚI GIA NHẬP!");
    public static readonly ContentText RewardEnemyCardSubtitle = T("REWARD_ENEMY_CARD_SUBTITLE", "Đã nhận vào bộ sưu tập • thẻ địch không đưa vào đội hình được");
    public static readonly ContentText RewardOneCardSubtitle = T("REWARD_ONE_CARD_SUBTITLE", "Đã nhận miễn phí theo cốt truyện");
    public static readonly ContentText RewardCardsSubtitle = T("REWARD_CARDS_SUBTITLE", "Đã nhận miễn phí {0} thẻ đồng đội");
    public static readonly ContentText RewardRemaining = T("REWARD_REMAINING", " • còn {0} thẻ ở lượt sau");
    public static readonly ContentText RewardOpenNext = T("REWARD_OPEN_NEXT", "MỞ TIẾP ({0})");
    public static readonly ContentText RewardGoToSquad = T("REWARD_GO_TO_SQUAD", "XẾP ĐỘI HÌNH");
    public static readonly ContentText CardTypeAttack = T("CARD_TYPE_ATTACK_LONG", "Tấn công");
    public static readonly ContentText CardTypeDefense = T("CARD_TYPE_DEFENSE_LONG", "Phòng thủ");
    public static readonly ContentText CardTypeHeal = T("CARD_TYPE_HEAL_LONG", "Hồi máu");

    // Squad
    public static readonly ContentText SquadLockEnemy = T("SQUAD_LOCK_ENEMY", "PHE ĐỊCH");
    public static readonly ContentText SquadLockPlayer = T("SQUAD_LOCK_PLAYER", "ĐANG CHƠI");
    public static readonly ContentText SquadLockAbsent = T("SQUAD_LOCK_ABSENT", "VẮNG MẶT");
    public static readonly ContentText SquadLockEnemyNotice = T("SQUAD_LOCK_ENEMY_NOTICE", "{0} đang ở phe địch trong màn này, không thể ra trận cùng bạn.");
    public static readonly ContentText SquadLockPlayerNotice = T("SQUAD_LOCK_PLAYER_NOTICE", "Bạn đang điều khiển {0} trong màn này, không thể mang thẻ này làm hỗ trợ.");
    public static readonly ContentText SquadLockAbsentNotice = T("SQUAD_LOCK_ABSENT_NOTICE", "{0} vắng mặt trong màn này, không thể ra trận cùng bạn.");
    public static readonly ContentText SquadNewTeammate = T("SQUAD_NEW_TEAMMATE", "Đồng đội mới đã gia nhập! Chạm XUẤT TRẬN để xếp vào đội hình.");
    public static readonly ContentText SquadStartBattle = T("SQUAD_START_BATTLE", "VÀO TRẬN");
    public static readonly ContentText SquadTitlePreBattle = T("SQUAD_TITLE_PRE_BATTLE", "SẮP XẾP ĐỘI HÌNH");
    public static readonly ContentText SquadTitle = T("SQUAD_TITLE", "ĐỘI HÌNH ĐỒNG ĐỘI");
    public static readonly ContentText SquadHeader = T("SQUAD_HEADER", "ĐỘI HÌNH XUẤT TRẬN ({0}/{1})  •  Chạm ô để tháo");
    public static readonly ContentText SquadLockedSlots = T("SQUAD_LOCKED_SLOTS", "{0} không thể ra trận ở màn này (phe địch / vắng mặt). Ô đó sẽ để trống.");
    public static readonly ContentText SquadRemove = T("SQUAD_REMOVE", "GỠ");
    public static readonly ContentText SquadDeploy = T("SQUAD_DEPLOY", "XUẤT TRẬN");
    public static readonly ContentText SquadTutorialPending = T("SQUAD_TUTORIAL_PENDING", "Chạm XUẤT TRẬN để đưa {0} vào đội hình. Đồng đội sẽ cùng bạn chiến đấu!");
    public static readonly ContentText SquadNameJoin = T("SQUAD_NAME_JOIN", " và ");
    public static readonly ContentText SquadTutorialDone = T("SQUAD_TUTORIAL_DONE", "Tuyệt vời! Đội hình đã sẵn sàng. Thẻ Tấn công tăng sát thương, thẻ Hỗ trợ giảm sát thương nhận vào. Đóng để quay lại.");
    public static readonly ContentText SquadRemovedSlot = T("SQUAD_REMOVED_SLOT", "Đã tháo đồng đội khỏi ô {0}.");
    public static readonly ContentText SquadRemovedCard = T("SQUAD_REMOVED_CARD", "Đã tháo {0} khỏi đội hình.");
    public static readonly ContentText SquadMaxAttack = T("SQUAD_MAX_ATTACK", "Tối đa {0} thẻ CÔNG trong đội hình! Tháo bớt 1 thẻ CÔNG để thay.");
    public static readonly ContentText SquadAddedWithNotice = T("SQUAD_ADDED_WITH_NOTICE", "Đã đưa {0} vào đội hình. Lưu ý: {1}");
    public static readonly ContentText SquadAdded = T("SQUAD_ADDED", "Đã đưa {0} vào đội hình!");
    public static readonly ContentText SquadFull = T("SQUAD_FULL", "Đội hình đã đủ 4/4 đồng đội! Chạm vào 1 ô phía trên để tháo bớt.");
    public static readonly ContentText ClaimFree = T("CLAIM_FREE", "NHẬN MIỄN PHÍ");
    public static readonly ContentText BuyForGold = T("BUY_FOR_GOLD", "MUA {0:N0}$");
    public static readonly ContentText Recruited = T("RECRUITED", "Đã chiêu mộ {0}!");

    // Free battle
    public static readonly ContentText SideEnemy = T("SIDE_ENEMY", "ĐỐI THỦ");
    public static readonly ContentText SideAlly = T("SIDE_ALLY", "PHE TA");
    public static readonly ContentText PickCardsTitle = T("PICK_CARDS_TITLE", "CHỌN THẺ · {0}");
    public static readonly ContentText PickFighterTitle = T("PICK_FIGHTER_TITLE", "CHỌN ĐẤU THỦ · {0}");
    public static readonly ContentText PickCardsSubtitle = T("PICK_CARDS_SUBTITLE", "ĐÃ CHỌN: {0} / {1}   ·   Nhấn giữ thẻ để xem chi tiết");
    public static readonly ContentText EnemyUsesAnyCard = T("ENEMY_USES_ANY_CARD", "Đối thủ dùng được mọi thẻ");
    public static readonly ContentText NoCardsYet = T("NO_CARDS_YET", "Chưa có thẻ nào · Chiêu mộ ở <color=#FFD147>ĐỘI HÌNH</color> hoặc nhận qua cốt truyện");
    public static readonly ContentText CardsNotOwned = T("CARDS_NOT_OWNED", "Còn {0} thẻ chưa sở hữu · Chiêu mộ ở <color=#FFD147>ĐỘI HÌNH</color> hoặc nhận qua cốt truyện");
    public static readonly ContentText IsFighter = T("IS_FIGHTER", "ĐANG LÀ ĐẤU THỦ");
    public static readonly ContentText Selected = T("SELECTED", "ĐANG CHỌN");
    public static readonly ContentText PickEnemyFighterHint = T("PICK_ENEMY_FIGHTER_HINT", "Chọn đấu thủ đối diện · Chỉ số gốc + thẻ của đối thủ");
    public static readonly ContentText PickAllyFighterHint = T("PICK_ALLY_FIGHTER_HINT", "Chọn nhân vật cầm quân · Vũ khí đang trang bị vẫn hỗ trợ trong trận");
    public static readonly ContentText CardTagSide = T("CARD_TAG_SIDE", "THẺ · {0}");
    public static readonly ContentText FighterInBattle = T("FIGHTER_IN_BATTLE", "Nhân vật này đang là đấu thủ trong trận");
    public static readonly ContentText MoveSideTitle = T("MOVE_SIDE_TITLE", "Chuyển bên");
    public static readonly ContentText MoveSideMessage = T("MOVE_SIDE_MESSAGE", "Chuyển {0} từ {1} sang {2}?");
    public static readonly ContentText MoveSideYes = T("MOVE_SIDE_YES", "CHUYỂN SANG");
    public static readonly ContentText SwapFighterTitle = T("SWAP_FIGHTER_TITLE", "Đổi đấu thủ");
    public static readonly ContentText SwapFighterMessage = T("SWAP_FIGHTER_MESSAGE", "{0} đang là đấu thủ bên kia. Đổi chỗ hai đấu thủ?");
    public static readonly ContentText SwapFighterYes = T("SWAP_FIGHTER_YES", "ĐỔI CHỖ");
    public static readonly ContentText PickFighterDialogTitle = T("PICK_FIGHTER_DIALOG_TITLE", "Chọn đấu thủ");
    public static readonly ContentText PickFighterMessage = T("PICK_FIGHTER_MESSAGE", "Dùng {0} làm đấu thủ? Thẻ đồng đội của nhân vật này sẽ tự gỡ khỏi khay.");
    public static readonly ContentText Agree = T("AGREE", "ĐỒNG Ý");
    public static readonly ContentText FighterStats = T("FIGHTER_STATS", "<color=#FF6B78>{0} MÁU</color> · <color=#FFB347>{1} CÔNG</color>");
    public static readonly ContentText FreeBattleReadyNote = T("FREE_BATTLE_READY_NOTE", "Thưởng tiền như trận thường · Không tiến cốt truyện");
    public static readonly ContentText FreeBattleNeedEnemy = T("FREE_BATTLE_NEED_ENEMY", "Chọn đối thủ để vào trận");
    public static readonly ContentText FreeBattleSkippedCards = T("FREE_BATTLE_SKIPPED_CARDS", "Bỏ qua {0} thẻ đang được dùng ở chỗ khác");
    public static readonly ContentText NoEnemyFighter = T("NO_ENEMY_FIGHTER", "CHƯA CHỌN ĐỐI THỦ");
    public static readonly ContentText PickFighter = T("PICK_FIGHTER", "CHỌN ĐẤU THỦ");
    public static readonly ContentText FighterBaseStats = T("FIGHTER_BASE_STATS", "Gốc: {0} Máu · {1} Công");
    public static readonly ContentText TapPortraitToPick = T("TAP_PORTRAIT_TO_PICK", "Chạm ô chân dung để chọn");
    public static readonly ContentText WeaponBonus = T("WEAPON_BONUS", "+{0} CÔNG");
    public static readonly ContentText OutfitBonus = T("OUTFIT_BONUS", "+{0} MÁU");

    // Customize (outfits, house) and item select
    public static readonly ContentText Unlocked = T("UNLOCKED", "ĐÃ MỞ");
    public static readonly ContentText UnlockWithGold = T("UNLOCK_WITH_GOLD", "MỞ BẰNG TIỀN");
    public static readonly ContentText WatchAd = T("WATCH_AD", "XEM QUẢNG CÁO");
    public static readonly ContentText UpgradeHouseTitle = T("UPGRADE_HOUSE_TITLE", "NÂNG CẤP NHÀ CỬA");
    public static readonly ContentText OutfitOfHero = T("OUTFIT_OF_HERO", "TRANG PHỤC · {0}");
    public static readonly ContentText PickOutfit = T("PICK_OUTFIT", "CHỌN TRANG PHỤC");
    public static readonly ContentText Wearing = T("WEARING", "ĐANG MẶC");
    public static readonly ContentText Wear = T("WEAR", "MẶC");
    public static readonly ContentText Worn = T("WORN", "Đã mặc {0}");
    public static readonly ContentText UnlockedAndWorn = T("UNLOCKED_AND_WORN", "Đã mở khóa & mặc {0}!");
    public static readonly ContentText BoughtAndWorn = T("BOUGHT_AND_WORN", "Đã mua & mặc {0}!");
    public static readonly ContentText Picked = T("PICKED", "Đã chọn {0}");
    public static readonly ContentText UnlockedItem = T("UNLOCKED_ITEM", "Đã mở khóa {0}!");
    public static readonly ContentText Upgraded = T("UPGRADED", "Đã nâng cấp {0}!");
    public static readonly ContentText NotEnoughGoldToUpgrade = T("NOT_ENOUGH_GOLD_UPGRADE", "Không đủ tiền để nâng cấp!");
    public static readonly ContentText UnlockedAndPicked = T("UNLOCKED_AND_PICKED", "Đã mở khóa & chọn {0}!");
}
