// ⚠️ PHẢI để ở GLOBAL NAMESPACE trong assembly `Amobear.Core.Constant`:
// Amobear.Core.dll có typeref cứng tới các enum global của assembly này
// (BoosterType, LevelDifficult, FailReason, AdsPos, InterAdsID, RewardAdsID, IAPShowType,
// TriggerType). Bọc namespace => DLL "broken assembly".
//
// Để các enum global này KHÔNG đè BallSort.Gameplay.BoosterType của game, assembly
// Amobear.Core.Constant được đặt `autoReferenced: false` => Assembly-CSharp (code game +
// LiveOps) không thấy chúng; chỉ Amobear.Core.dll và asmdef Amobear.Game reference tới.
public enum LevelDifficult
{
    Normal,
    Hard,
    SuperHard
}

// Thứ tự BOOSTER_1..BOOSTER_4 = thứ tự UNLOCK (dùng cho bc_/but_/bu_ khi tracking).
public enum BoosterType
{
    NONE = -1,
    BOOSTER_1 = 0,
    BOOSTER_2 = 1,
    BOOSTER_3 = 2,
    BOOSTER_4 = 3,
    REVIVAL = 4,
    LIVES = 5,
    REVIVAL_KEY = 6,
}

public enum FailReason
{
    Replay,
    BackToHome,
    Normal,
    ResetProcess
}

public enum IAPShowType
{
    shop,
    pack
}

public enum TriggerType
{
    popup,
    click
}

public enum InterAdsID
{
    lose,
    next_level,
    try_again = 2,
    resume_level = 3,
    quit_level = 4,
    reward_fallback = 5,
}

public enum RewardAdsID
{
    buy_booster,
    free_coin,
    more_life,
    revival,
    video_bar,
    x2_win_level,
}

public enum AdsPos
{
    home = 0,
    in_game = 1,
    shop = 2,
}
