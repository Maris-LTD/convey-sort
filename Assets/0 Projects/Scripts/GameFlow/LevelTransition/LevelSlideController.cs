using System;
using BallSort.GameData;
using BallSort.Gameplay.GameCamera;
using DG.Tweening;
using UnityEngine;

namespace BallSort.GameFlow.LevelTransition
{
    public class LevelSlideController : MonoBehaviour
    {
        [SerializeField] private CameraController cameraController;
        [SerializeField] private LevelVisualBuilder visualBuilder;
        [SerializeField] private float duration = 0.5f;
        [SerializeField] private Ease ease = Ease.InOutCubic;
        [SerializeField, Min(1f)] private float separation = 1.05f;

        private bool _isPlaying;
        public bool IsPlaying => _isPlaying;

        // Slides the current level out to the left while a visual of the next level slides in from the right,
        // tweening the camera position + ortho size to the next level's framing. onArrived fires at the end of
        // the slide: the caller builds the real next level (at origin) there, then the visual is torn down in
        // the same frame so the visual -> real swap is seamless.
        public void Play(int nextLevelIndex, Action onArrived)
        {
            if (_isPlaying) return;

            var cam = cameraController != null ? cameraController.GameplayCam : null;
            var nextData = LevelLoader.Load(nextLevelIndex);

            if (cam == null || visualBuilder == null || nextData == null)
            {
                onArrived?.Invoke();
                return;
            }

            _isPlaying = true;

            Vector3 startPos = cam.transform.position;
            float startSize = cam.orthographicSize;

            cameraController.ComputeFraming(new Vector2(nextData.width, nextData.height), out var endPos, out var endSize);

            float worldWidth = 2f * Mathf.Max(startSize, endSize) * cam.aspect;
            Vector3 offset = cam.transform.right * (worldWidth * separation);
            offset.z = 0f;

            var handle = visualBuilder.Build(nextData, offset);
            Vector3 camTarget = endPos + offset;

            // TODO(camdebug): log tạm để chẩn đoán lệch camera — xoá sau khi xong
            Debug.Log($"[CamDebug] Slide.Play f={Time.frameCount} next={nextLevelIndex} from={startPos} to={camTarget} endSize={endSize:F2}");

            var seq = DOTween.Sequence();
            seq.Join(cam.transform.DOMove(camTarget, duration).SetEase(ease));
            seq.Join(DOTween.To(() => cam.orthographicSize, x => cam.orthographicSize = x, endSize, duration)
                .SetEase(ease));
            seq.OnComplete(() =>
            {
                Debug.Log($"[CamDebug] Slide.Arrived f={Time.frameCount} camPos={cam.transform.position} ortho={cam.orthographicSize:F2}");
                onArrived?.Invoke();
                handle?.Clear();
                _isPlaying = false;
            });
        }
    }
}
