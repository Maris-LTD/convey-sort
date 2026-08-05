// ⚠️ PHẢI để ở GLOBAL NAMESPACE trong assembly `ColorAMBPuzzle.Constant`:
// Amobear.Core.dll có typeref cứng tới global `BoosterType` / `LevelDifficult` của assembly này
// (vd Amobear.Core.MaxAdsManager.OnUseBoosterHandle). Bọc namespace => DLL "broken assembly".
//
// Để 2 enum global này KHÔNG đè BallSort.Gameplay.BoosterType của game, assembly
// ColorAMBPuzzle.Constant được đặt `autoReferenced: false` => Assembly-CSharp (code game +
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
