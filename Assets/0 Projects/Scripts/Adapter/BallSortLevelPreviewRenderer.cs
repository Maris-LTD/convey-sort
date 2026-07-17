using System;
using System.Collections;
using BallSort.GameData;
using BallSort.GameFlow;
using BallSort.Global;
using UnityEngine;
using VCGames.LiveOps;

namespace BallSort.Adapter
{
    /// <summary>
    /// Renderer cho Editor preview-capture (VCGames → LiveOps → Levels Sync → "Chụp preview còn thiếu").
    /// Đi đúng đường test level của MapTool: TestSession.Prepare + GotoInGame → GameplayBoostrap
    /// dựng board từ LevelData pending (tracking/UseLife tự skip), rồi chụp board camera → JPG dọc 9:16.
    ///
    /// ĐẶT RENDERER Ở LOADING SCENE, KHÔNG PHẢI PLAY: Play.unity không đứng một mình được — core service
    /// (IEventBus, IRequestBus, IGameUserData…) do Loading scene boot rồi register vào Electron.Eject
    /// (service-locator toàn cục). Vào PlayMode thẳng từ Play → mọi [Inject] null → StartLevel NPE.
    /// Nên Preview Scene Path = Loading.unity; renderer DontDestroyOnLoad để sống khi Loading tự
    /// LoadScene("Play"), rồi ĐỢI PlaySceneController xuất hiện mới lái level.
    ///
    /// URP: không gọi Camera.Render() thủ công — set targetTexture rồi chờ pipeline render frame kế.
    /// Chỉ Editor tool gọi — không gì trong player build đụng tới.
    /// </summary>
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

        // Renderer đặt ở Loading scene; phải sống qua Loading→Play để runner (tìm lúc EnteredPlayMode)
        // thấy được nó, rồi chụp trên Play scene load sau.
        private void Awake() => DontDestroyOnLoad(gameObject);

        public IEnumerator Capture(string contentJson, Action<byte[]> onDone)
        {
            byte[] result = null;
            // Bọc cả thân để log stack trace ĐẦY ĐỦ — runner chỉ in e.Message ("Object reference not set…"),
            // vô dụng để định vị. Có gì ném ở đây thì Console chỉ đúng dòng game bị null.
            IEnumerator body = CaptureBody(contentJson, bytes => result = bytes);
            while (true)
            {
                try
                {
                    if (!body.MoveNext()) break;
                }
                catch (Exception e)
                {
                    Debug.LogError($"[Preview] renderer lỗi: {e}"); // {e} = message + stack trace
                    onDone(null);
                    yield break;
                }
                yield return body.Current;
            }
            onDone(result);
        }

        private IEnumerator CaptureBody(string contentJson, Action<byte[]> onDone)
        {
            LevelData data = TryParse(contentJson);
            if (data == null)
            {
                onDone(null); // content không đọc được → bỏ qua level này, run vẫn đi tiếp
                yield break;
            }

            // Loading scene đang async-load sang Play ở level đầu tiên: đợi PlaySceneController xuất hiện.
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

            // 2 frame để chắc chắn URP đã render camera vào RT (GameView tạm đen là bình thường)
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

        private LevelData TryParse(string contentJson)
        {
            try
            {
                return (LevelData)_adapter.Deserialize(contentJson);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Preview] Level content lỗi, bỏ qua: {e.Message}");
                return null;
            }
        }

        /// <summary>Đọc RT → JPG. Chỉ bắt thứ camera thấy — HUD/watermark trên Canvas overlay không lọt vào ảnh.</summary>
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
