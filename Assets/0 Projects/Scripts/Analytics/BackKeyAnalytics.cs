using UnityEngine;
using VCGames.LiveOps.Analytics.Game;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace BallSort.Analytics
{
    /// <summary>
    /// Log <c>ui_click</c> với <c>element_id = btn_back</c> cho phím back CỨNG của Android (cả hai
    /// backend input đều map nó về Escape). Game không có nút back nào trên UI — mọi nút đóng popup
    /// đã đi bằng btn_close ở PopupBase — nên đây là chỗ dùng đúng nghĩa duy nhất của hằng btn_back.
    ///
    /// THUẦN LOG: không tự đóng popup, không quit, không đổi điều hướng. Hành vi back của game vẫn
    /// y như trước, chỉ thêm số liệu "người chơi bấm back bao nhiêu lần, ở màn nào".
    /// </summary>
    public class BackKeyAnalytics : MonoBehaviour
    {
        private void Update()
        {
            if (WantsBack())
                GameScreenAnalytics.Click(ElementId.BtnBack);
        }

        // Project đang để Active Input Handling = Input System (New), nên UnityEngine.Input sẽ ném
        // InvalidOperationException. Đọc qua Input System package, giữ nhánh legacy để phòng đổi
        // setting (cùng cách FpsDisplay.WantsToggle làm).
        private static bool WantsBack()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.Escape);
#else
            return false;
#endif
        }
    }
}
