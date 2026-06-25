using UnityEngine;

namespace BallSort.Gameplay.GameCamera
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private Camera gameplayCam;
        [SerializeField] private float uiTopPercent;
        [SerializeField] private float uiBottomPercent;
        
        [SerializeField] private float uiTopOffset;
        [SerializeField] private float uiBottomOffset;
        
        public void SetCameraSize(Vector2 mapSize)
        {
            uiTopOffset = uiTopPercent * gameplayCam.pixelRect.height;
            uiBottomOffset = uiBottomPercent * gameplayCam.pixelRect.height;
            
            var viewport = CalculateGameplayViewPort();
            var height = mapSize.y;
            var width = mapSize.x;

            float angleX = gameplayCam.transform.localEulerAngles.x;
            if (angleX > 180f) angleX -= 360f;
            float cosTheta = Mathf.Max(0.01f, Mathf.Cos(angleX * Mathf.Deg2Rad));

            var tempSizeByH = (height * cosTheta / viewport.y) / 2;
            var tempSizeByW = (width / viewport.x) / (2 * gameplayCam.aspect);

            gameplayCam.orthographicSize = tempSizeByH > tempSizeByW ? tempSizeByH : tempSizeByW;

            float middlePositionPixels = (viewport.y / 2f) * gameplayCam.pixelHeight + uiBottomOffset;
            float t = middlePositionPixels / gameplayCam.pixelHeight;

            float targetCamYLocal = (2f * t - 1f) * gameplayCam.orthographicSize;

            float depth = -Vector3.Dot(gameplayCam.transform.position, gameplayCam.transform.forward);
            if (depth <= 0f) depth = 10f;

            Vector3 targetPosition = gameplayCam.transform.rotation * new Vector3(0f, -targetCamYLocal, -depth);

            gameplayCam.transform.position = targetPosition;
        }

        private Vector2 CalculateGameplayViewPort()
        {
            float sH = gameplayCam.pixelHeight;

            var x = 0.95f;

            //TODO: Calculate with banner ads's height
            var y = (sH - uiTopOffset - uiBottomOffset) / sH;

            return new Vector2(x, y);
        }


        #region Testing

        [ContextMenu("Setup")]
        public void TestContext()
        {
            SetCameraSize(new Vector2(8, 12));
        }


        private void OnDrawGizmos()
        {
            if (gameplayCam == null) return;
            
            uiTopOffset = uiTopPercent * gameplayCam.pixelRect.height;
            uiBottomOffset = uiBottomPercent * gameplayCam.pixelRect.height;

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