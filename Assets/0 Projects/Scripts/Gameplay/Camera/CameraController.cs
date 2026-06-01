using UnityEngine;

namespace VcGame.Gameplay.GameCamera
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private Camera gameplayCam;
        [SerializeField] private int uiTopOffset;
        [SerializeField] private int uiBottomOffset;

        public void SetCameraSize(Vector2 mapSize)
        {
            var viewport = CalculateGameplayViewPort();
            var height = mapSize.y;
            var width = mapSize.x;

            var tempSizeByH = (height / viewport.y) / 2;
            var tempSizeByW = (width / viewport.x) / (2 * gameplayCam.aspect);

            gameplayCam.orthographicSize = tempSizeByH > tempSizeByW ? tempSizeByH : tempSizeByW;

            float middlePositionPixels = (viewport.y / 2f) * gameplayCam.pixelHeight + uiBottomOffset;
            float t = middlePositionPixels / gameplayCam.pixelHeight;

            float targetCamY = -(2f * t - 1f) * gameplayCam.orthographicSize;

            gameplayCam.transform.position = new Vector3(0f, targetCamY, gameplayCam.transform.position.z);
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