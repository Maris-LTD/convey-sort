using System;
using System.Collections;
using BallSort.GameData;
using BallSort.GameFlow;
using BallSort.Global;
using UnityEngine;
using VCGames.LiveOps;
using Games.Modules.GameFlow;

namespace BallSort.Adapter
{
    // Renderer cho preview-capture của Editor tool (Studio Console → Load Levels). Đi đúng đường
    // test level của MapTool: TestSession.Prepare + GotoInGame, rồi chụp board camera → JPG 9:16.
    // SDK tự gỡ component này khỏi player build.
    //
    // Phải đặt ở Loading scene, không phải Play: core service do Loading boot rồi register vào
    // Electron.Eject, vào PlayMode thẳng từ Play thì mọi [Inject] null.
    public sealed class BallSortLevelPreviewRenderer : MonoBehaviour, ILevelPreviewRenderer
    {
        [Tooltip("Bỏ trống = tự tìm trong scene lúc chụp.")]
        [SerializeField] private PlaySceneController playSceneController;

        [Tooltip("Camera nhìn board. Bỏ trống = Camera.main.")]
        [SerializeField] private Camera boardCamera;

        [Tooltip("Chiều rộng ảnh px (ảnh dọc 9:16, cao = width*16/9).")]
        [SerializeField] private int width = 360;

        [Tooltip("Giây chờ board dựng/animation settle trước khi chụp.")]
        [SerializeField] private float settleSeconds = 1f;

        [Tooltip("Giây chờ tối đa cho Play scene load xong (Loading → Play) ở level đầu tiên.")]
        [SerializeField] private float playSceneReadyTimeout = 30f;

        private readonly BallSortLevelAdapter _adapter = new BallSortLevelAdapter();

        // Phải sống qua Loading→Play: runner tìm renderer lúc EnteredPlayMode, chụp trên scene sau.
        private void Awake() => DontDestroyOnLoad(gameObject);

        public IEnumerator Capture(string content, Action<byte[]> onDone)
        {
            byte[] result = null;
            // Bọc cả thân để log đủ stack trace — runner chỉ in e.Message, không định vị được.
            IEnumerator body = CaptureBody(content, bytes => result = bytes);
            while (true)
            {
                try
                {
                    if (!body.MoveNext()) break;
                }
                catch (Exception e)
                {
                    Debug.LogError($"[Preview] renderer lỗi: {e}");
                    onDone(null);
                    yield break;
                }
                yield return body.Current;
            }
            onDone(result);
        }

        private IEnumerator CaptureBody(string content, Action<byte[]> onDone)
        {
            LevelData data = TryParse(content);
            if (data == null)
            {
                onDone(null); // content không đọc được → bỏ qua level này, run vẫn đi tiếp
                yield break;
            }

            // Level đầu tiên: Loading còn đang async-load sang Play, đợi controller xuất hiện.
            PlaySceneController flow = playSceneController;
            float deadline = Time.realtimeSinceStartup + playSceneReadyTimeout;
            while (flow == null && Time.realtimeSinceStartup < deadline)
            {
                flow = FindFirstObjectByType<PlaySceneController>(FindObjectsInactive.Include);
                if (flow == null) yield return null;
            }

            Camera cam = boardCamera != null ? boardCamera : Camera.main;
            if (flow == null || cam == null)
            {
                Debug.LogWarning("[Preview] Chưa vào được Play scene (thiếu PlaySceneController/Camera). " +
                                 "Preview Scene Path phải là Assets/0 Projects/Scenes/Loading.unity.");
                onDone(null);
                yield break;
            }

            TestSession.Prepare(data);
            flow.GotoInGame(1); // index nào cũng được — GameplayBoostrap ưu tiên level pending

            yield return null;
            if (settleSeconds > 0f)
            {
                yield return new WaitForSeconds(settleSeconds);
            }

            int height = Mathf.RoundToInt(width * 16f / 9f);
            RenderTexture rt = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32);
            RenderTexture prevTarget = cam.targetTexture;
            cam.targetTexture = rt;

            // URP render theo pipeline, không gọi cam.Render() được. 2 frame cho chắc.
            yield return null;
            yield return null;

            byte[] jpg;
            try
            {
                jpg = ReadRenderTextureToJpeg(rt, width, height, quality: 75);
            }
            finally
            {
                cam.targetTexture = prevTarget;
                RenderTexture.ReleaseTemporary(rt);
            }

            onDone(jpg);
        }

        private LevelData TryParse(string content)
        {
            try
            {
                return (LevelData)_adapter.Deserialize(content);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Preview] Level content lỗi, bỏ qua: {e.Message}");
                return null;
            }
        }

        // Chỉ bắt thứ camera thấy — HUD trên Canvas overlay không lọt vào ảnh.
        private static byte[] ReadRenderTextureToJpeg(RenderTexture rt, int width, int height, int quality)
        {
            RenderTexture prevActive = RenderTexture.active;
            var tex = new Texture2D(width, height, TextureFormat.RGB24, false);
            try
            {
                RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                tex.Apply(false);
                return tex.EncodeToJPG(quality);
            }
            finally
            {
                RenderTexture.active = prevActive;
                Destroy(tex);
            }
        }
    }
}
