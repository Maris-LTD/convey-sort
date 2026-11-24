using System.Reflection;
using UnityEditor;
using UnityEngine;
using UObject = UnityEngine.Object;

namespace Electron.Eject.Editor
{
    // Edit-time validator: trigger qua menu GameObject/Eject GameObject Validator (Ctrl+Shift+E)
    // hoặc right-click trong Hierarchy.
    //
    // Flow:
    //   1. Register all IEjectable của mọi EjectScope active trong scene
    //   2. Reflection invoke OnEjectValidate() (instance, không tham số) trên mọi active MonoBehaviour
    //   3. Unregister toàn bộ
    //
    // Component muốn tự validate chỉ cần khai báo method (public hoặc private):
    //     private void OnEjectValidate() { /* check refs, services, ... */ }
    //
    // Validator này KHÔNG chạy trong Play mode để tránh đụng state runtime.
    public static class GameObjectValidator
    {
        // %=Ctrl/Cmd, #=Shift, &=Alt
        private const string MENU_PATH = "GameObject/Eject GameObject Validator %#e";
        private const string VALIDATE_METHOD = "OnEjectValidate";
        private const BindingFlags METHOD_FLAGS = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        // Guard chống Unity gọi method nhiều lần khi user multi-select GameObject trong Hierarchy
        // (context menu của Hierarchy invoke 1 lần per selected GO).
        private static double _lastInvokeTime;

        [MenuItem(MENU_PATH, false, 49)]
        private static void Validate(MenuCommand _)
        {
            const double dedupeWindow = 0.1;
            if (EditorApplication.timeSinceStartup - _lastInvokeTime < dedupeWindow) return;
            _lastInvokeTime = EditorApplication.timeSinceStartup;

            var scopes = UObject.FindObjectsByType<EjectScope>(FindObjectsInactive.Include, FindObjectsSortMode.None);

            // Bước 1: Register
            foreach (var scope in scopes)
                InvokeLifecycle(scope, register: true);

            // Bước 2: reflection invoke OnEjectValidate() trên active components
            var ok = 0;
            var failed = 0;
            var components = UObject.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (var mb in components)
            {
                if (mb == null || !mb.isActiveAndEnabled) continue;
                var method = mb.GetType().GetMethod(VALIDATE_METHOD, METHOD_FLAGS, null, System.Type.EmptyTypes, null);
                if (method == null) continue;
                try
                {
                    method.Invoke(mb, null);
                    ok++;
                }
                catch (System.Exception e)
                {
                    var inner = e.InnerException?.Message ?? e.Message;
                    Debug.LogError($"[GameObjectValidator] {mb.GetType().Name} on '{mb.name}': {inner}", mb);
                    failed++;
                }
            }

            // Bước 3: Unregister (luôn chạy, kể cả khi có exception bên trong validate)
            foreach (var scope in scopes)
                InvokeLifecycle(scope, register: false);

            if (failed == 0)
                Debug.Log($"[GameObjectValidator] OK — {ok} component(s) validated.");
            else
                Debug.LogWarning($"[GameObjectValidator] Done — {ok} OK, {failed} failed.");
        }

        // Disable menu khi đang Play mode → user không bấm nhầm được
        [MenuItem(MENU_PATH, true)]
        private static bool ValidateGuard() => !Application.isPlaying;

        private static void InvokeLifecycle(EjectScope scope, bool register)
        {
            if (scope == null) return;
            var ejects = scope.GetComponents<IEjectable>();
            foreach (var target in ejects)
            {
                if (target == null) continue;
                try
                {
                    if (register) target.Register(scope);
                    else target.Unregister(scope);
                }
                catch (System.Exception e)
                {
                    var phase = register ? "Register" : "Unregister";
                    Debug.LogError($"[GameObjectValidator] {phase} fail on {target.GetType().Name}: {e.Message}",
                        target as UObject);
                }
            }
        }
    }
}
