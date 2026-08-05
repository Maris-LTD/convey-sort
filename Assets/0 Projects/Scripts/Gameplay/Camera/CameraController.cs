using UnityEngine;

namespace BallSort.Gameplay.GameCamera
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private Camera gameplayCam;
        [SerializeField] private Camera topUiCam;
        [SerializeField] private Canvas uiCanvas;
        [SerializeField] private RectTransform topUiRect;
        [SerializeField] private RectTransform bottomUiRect;
        public GameObject focusPanel;
        
        [SerializeField] private float uiTopOffset;
        [SerializeField] private float uiBottomOffset;

        private readonly Vector3[] _corners = new Vector3[4];

        private int _defaultTopUiCullingMask;
        private int _defaultGameplayCullingMask;
        private bool _cullingMasksCached;

        public Camera GameplayCam => gameplayCam;

        private void Awake()
        {
            CacheCullingMasks();
        }

        public void AddTopUiCullingLayers(int layerMask)
        {
            if (topUiCam == null) return;

            CacheCullingMasks();
            topUiCam.cullingMask = _defaultTopUiCullingMask | layerMask;

            // Focused layers are handed over to the top UI camera; leaving them on the gameplay
            // camera would render the same objects twice.
            if (gameplayCam != null)
            {
                gameplayCam.cullingMask = _defaultGameplayCullingMask & ~layerMask;
            }
            
            focusPanel.SetActive(true);
        }

        public void ResetTopUiCullingMask()
        {
            if (topUiCam == null || !_cullingMasksCached) return;

            topUiCam.cullingMask = _defaultTopUiCullingMask;

            focusPanel.SetActive(false);

            if (gameplayCam != null)
            {
                gameplayCam.cullingMask = _defaultGameplayCullingMask;
            }
        }

        private void CacheCullingMasks()
        {
            if (_cullingMasksCached || topUiCam == null) return;

            _defaultTopUiCullingMask = topUiCam.cullingMask;
            if (gameplayCam != null)
            {
                _defaultGameplayCullingMask = gameplayCam.cullingMask;
            }

            _cullingMasksCached = true;
        }

        public void SetCameraSize(Vector2 mapSize)
        {
            ComputeFraming(mapSize, out var position, out var orthoSize);
            gameplayCam.orthographicSize = orthoSize;
            topUiCam.orthographicSize = orthoSize;
            gameplayCam.transform.position = position;
        }

        // Same math as SetCameraSize but returns the target framing instead of applying it, so a transition can
        // tween the camera toward the next level's framing without snapping.
        public void ComputeFraming(Vector2 mapSize, out Vector3 position, out float orthoSize)
        {
            RefreshUiOffsets();

            var viewport = CalculateGameplayViewPort();
            var height = mapSize.y;
            var width = mapSize.x;

            float angleX = gameplayCam.transform.localEulerAngles.x;
            if (angleX > 180f) angleX -= 360f;
            float cosTheta = Mathf.Max(0.01f, Mathf.Cos(angleX * Mathf.Deg2Rad));

            var tempSizeByH = (height * cosTheta / viewport.y) / 2;
            var tempSizeByW = (width / viewport.x) / (2 * gameplayCam.aspect);

            orthoSize = tempSizeByH > tempSizeByW ? tempSizeByH : tempSizeByW;

            float middlePositionPixels = (viewport.y / 2f) * gameplayCam.pixelHeight + uiBottomOffset;
            float t = middlePositionPixels / gameplayCam.pixelHeight;

            float targetCamYLocal = (2f * t - 1f) * orthoSize;

            float depth = -Vector3.Dot(gameplayCam.transform.position, gameplayCam.transform.forward);
            if (depth <= 0f) depth = 10f;

            position = gameplayCam.transform.rotation * new Vector3(0f, -targetCamYLocal, -depth);
        }

        private Vector2 CalculateGameplayViewPort()
        {
            float sH = gameplayCam.pixelHeight;

            var x = 0.95f;

            //TODO: Calculate with banner ads's height
            var y = (sH - uiTopOffset - uiBottomOffset) / sH;

            return new Vector2(x, y);
        }

        private void RefreshUiOffsets()
        {
            Camera uiCam = GetUiCamera();

            uiBottomOffset = GetRectEdgeScreenY(bottomUiRect, true, uiCam);
            float topUiBottomEdge = GetRectEdgeScreenY(topUiRect, false, uiCam);
            uiTopOffset = gameplayCam.pixelHeight - topUiBottomEdge;
        }

        private float GetRectEdgeScreenY(RectTransform rect, bool topEdge, Camera uiCam)
        {
            rect.GetWorldCorners(_corners);
            var corner = topEdge ? _corners[1] : _corners[0];
            return RectTransformUtility.WorldToScreenPoint(uiCam, corner).y;
        }

        private Camera GetUiCamera()
        {
            if (uiCanvas == null) return null;
            return uiCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : uiCanvas.worldCamera;
        }


        #region Testing

        [ContextMenu("Setup")]
        public void TestContext()
        {
            SetCameraSize(new Vector2(8, 12));
        }


        private void OnDrawGizmos()
        {
            if (gameplayCam == null || topUiRect == null || bottomUiRect == null) return;

            RefreshUiOffsets();

            Matrix4x4 originalMatrix = Gizmos.matrix;

            Gizmos.color = Color.red;
            DrawScreenLineY(gameplayCam.pixelHeight - uiTopOffset);

            Gizmos.color = Color.blue;
            DrawScreenLineY(uiBottomOffset);

            Gizmos.matrix = originalMatrix;
        }

        private void DrawScreenLineY(float screenY)
        {
            float depth = gameplayCam.nearClipPlane + 1.0f;

            Vector3 leftScreen = new Vector3(0, screenY, depth);
            Vector3 rightScreen = new Vector3(gameplayCam.pixelWidth, screenY, depth);

            Vector3 leftWorld = gameplayCam.ScreenToWorldPoint(leftScreen);
            Vector3 rightWorld = gameplayCam.ScreenToWorldPoint(rightScreen);

            Gizmos.DrawLine(leftWorld, rightWorld);
        }

        #endregion
    }
}