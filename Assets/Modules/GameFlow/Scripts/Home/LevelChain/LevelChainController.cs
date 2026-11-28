using System.Collections.Generic;
using DG.Tweening;
using Electron.Eject;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public class LevelChainController : MonoBehaviour
    {
        [SerializeField] private int previousLevel;
        [SerializeField] private int nextLevel;
        [SerializeField] private RectTransform chainRect;
        [SerializeField] private RectTransform progressRect;
        [SerializeField] private LevelNode levelNodePrefab;
        [SerializeField] private RectTransform playButtonRect;
        [SerializeField] private LevelChainScroller scroller;

        [Header("AnimationConfig")] [SerializeField]
        private float spacing;

        [SerializeField] private float chainScaleDuration;
        [SerializeField] private float nodeDropDuration;
        [SerializeField] private float nodeDropDelay;
        [SerializeField] private AnimationCurve chainScaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        [SerializeField] private AnimationCurve nodeDropCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        [Inject] private readonly IGameUserData _gameUserData;

        public float ProgressHeight => _progressHeight;

        private readonly List<LevelNode> _levelNodes = new();
        private readonly Queue<LevelNode> _dequeueLevelNodes = new();
        
        private int _prevIndexInstance;
        private float _totalHeight;
        private float _progressHeight;
        private Sequence _showSeq;

        private void OnDisable()
        {
            _showSeq?.Kill();
        }

        public void Show(float delay)
        {
            Clear();
            SetUp(delay);
        }

        private void SetUp(float delay)
        {
            int levelIndex = _gameUserData.Level;
            int prevLevelIndex = Mathf.Max(1, levelIndex - previousLevel);
            _prevIndexInstance = levelIndex - prevLevelIndex;
            int nextLevelIndex = levelIndex + nextLevel;
            for (int i = prevLevelIndex; i < nextLevelIndex; i++)
            {
                var levelNode = _dequeueLevelNodes.Count == 0
                    ? Instantiate(levelNodePrefab, chainRect)
                    : _dequeueLevelNodes.Dequeue();
                levelNode.gameObject.SetActive(false);
                _levelNodes.Add(levelNode);
                levelNode.Setup(i, levelIndex);
            }

            Reposition();
            StartAnimation(delay);
        }

        private void Clear()
        {
            foreach (var node in _levelNodes)
            {
                node.Clear();
                node.gameObject.SetActive(false);
                _dequeueLevelNodes.Enqueue(node);
            }

            _levelNodes.Clear();
        }

        private void Reposition()
        {
            if (_levelNodes.Count == 0) return;
            _totalHeight = spacing * (_levelNodes.Count + 1);
            _progressHeight = (_prevIndexInstance + 1) * spacing;
            chainRect.sizeDelta = new Vector2(chainRect.sizeDelta.x, 0);
            if (progressRect != null)
            {
                progressRect.SetAsFirstSibling();
                progressRect.sizeDelta = new Vector2(progressRect.sizeDelta.x, 0);
            }
            var offset = spacing * _prevIndexInstance - 150;
            chainRect.anchoredPosition = new Vector2(0, -offset);
            for (int i = 0; i < _levelNodes.Count; i++)
            {
                var node = _levelNodes[i];
                node.Rect.anchoredPosition = new Vector2(0, (i + 1) * spacing);
            }

            if (scroller != null)
            {
                scroller.SetHome(chainRect.anchoredPosition.y);
            }
        }

        private void StartAnimation(float delay)
        {
            if (_levelNodes is not {Count: > 0}) return;

            _showSeq?.Kill();
            _showSeq = DOTween.Sequence();
            _showSeq.Insert(delay,
                chainRect.DOSizeDelta(new Vector2(chainRect.sizeDelta.x, _totalHeight), chainScaleDuration)
                    .SetEase(chainScaleCurve));

            if (progressRect != null)
            {
                _showSeq.Insert(delay,
                    progressRect.DOSizeDelta(new Vector2(progressRect.sizeDelta.x, _progressHeight), chainScaleDuration)
                        .SetEase(chainScaleCurve));
            }

            float dropStart = delay + 0.7f;
            for (int i = 0; i < _levelNodes.Count; i++)
            {
                var node = _levelNodes[i];
                node.gameObject.SetActive(true);
                var currentPos = node.Rect.anchoredPosition;
                node.Rect.anchoredPosition = new Vector2(currentPos.x, currentPos.y + 1500);
                _showSeq.Insert(dropStart + nodeDropDelay * i,
                    node.Rect.DOAnchorPos(currentPos, nodeDropDuration).SetEase(nodeDropCurve));
            }
        }
    }
}