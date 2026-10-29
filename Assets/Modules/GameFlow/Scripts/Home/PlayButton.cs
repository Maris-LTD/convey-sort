using System;
using System.Collections;
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    [Serializable]
    public class PlayButtonGroup
    {
        public LevelDifficulty levelType;
        public GameObject group;
    }

    public sealed class PlayButton : MonoBehaviour
    {
        private static readonly int _setUp = Animator.StringToHash("SetUp");
        [SerializeField] private Button[] playButton;
        [SerializeField] private List<PlayButtonGroup> playButtonGroups;
        [SerializeField] private List<TMP_Text> levelTexts;
        [SerializeField] private Animator animator;

        public event Action OnButtonClick;

        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly ILevelSession _levelSession;

        private int _lastLevelIndex;
        // Port đã đăng ký LevelsChanged — giữ để gỡ đúng nó ở OnDisable, kể cả khi lúc đó container đã gỡ service.
        private ILevelSession _listening;

        private void Awake()
        {
            foreach (Button button in playButton)
                button.onClick?.AddListener(PlayButtonClick);
            SetUpLevel(_gameUserData.Level - 1);
        }

        // Nút chỉ XEM TRƯỚC level sắp chơi (PeekDifficulty), mà nội dung đó đổi được cả lúc Home ẩn (bản level mới, nội
        // dung chọn riêng cho người chơi sau một lượt thua) lẫn lúc Home đang hiện: vẽ lại mỗi lần hiện, và theo
        // LevelsChanged trong lúc hiện. Nội dung chưa sẵn sàng (Home hiện trước khi SDK Init xong) thì chờ tới lúc sẵn
        // sàng rồi vẽ lại một lần — LevelsChanged không bắn cho lần kích hoạt nằm trong Init.
        private void OnEnable()
        {
            _listening = _levelSession;
            if (_listening != null)
            {
                _listening.LevelsChanged += RefreshDifficulty;
                if (!_listening.LevelsReady)
                    StartCoroutine(RefreshWhenLevelsReady(_listening));
            }
            RefreshDifficulty();
        }

        private void OnDisable()
        {
            if (_listening != null)
                _listening.LevelsChanged -= RefreshDifficulty;
            _listening = null;
        }

        // Không trần thời gian: coroutine chết theo OnDisable, hiện lại thì OnEnable tự kiểm lại.
        private IEnumerator RefreshWhenLevelsReady(ILevelSession session)
        {
            while (!session.LevelsReady)
                yield return null;
            RefreshDifficulty();
        }

        private void OnDestroy()
        {
            foreach (Button button in playButton)
                button.onClick?.RemoveListener(PlayButtonClick);
        }

        private void PlayButtonClick()
        {
            GameFlowAnalytics.Click(GameFlowAnalytics.BtnPlay);
            OnButtonClick?.Invoke();
        }

        public bool StartSetUpAnimation()
        {
            int currentLevelIndex = _gameUserData.Level;
            if (_lastLevelIndex == currentLevelIndex)
            {
                return false;
            }

            if (_lastLevelIndex == 0)
            {
                SetUpLevel(_gameUserData.Level - 1);
            }
            animator.SetTrigger(_setUp);
            return true;
        }

        public void SetUp()
        {
            SetUpLevel(_gameUserData.Level);
        }

        public void SetUpLevel(int levelIndex)
        {
            _lastLevelIndex = levelIndex;
            ApplyDifficulty();

            levelTexts.ForEach(x => x.text = "Level " + levelIndex);
        }

        // Chỉ nhóm nút theo độ khó của số đang hiện — không đụng text, animator hay _lastLevelIndex, nên vẽ lại lúc nào
        // cũng được, kể cả giữa animation level trước → level hiện tại.
        private void ApplyDifficulty()
        {
            var levelType = GetLevelType(_lastLevelIndex);

            foreach (var playButtonGroup in playButtonGroups)
            {
                playButtonGroup.group.SetActive(playButtonGroup.levelType == levelType);
            }
        }

        // Vẽ lại từ đường của người khác (LevelsChanged bắn trong vòng thông báo của game): ném ra ở đây là cắt mọi
        // handler xếp sau. Nút vẽ sai còn hơn.
        private void RefreshDifficulty()
        {
            try
            {
                ApplyDifficulty();
            }
            catch (Exception e)
            {
                Debug.LogException(e, this);
            }
        }

        public void SetInteract(bool interact)
        {
            foreach (Button button in playButton)
                button.interactable = interact;
        }

        // Xem trước, KHÔNG GetDifficulty: Home đứng ngoài màn chơi — xem ILevelSession.PeekDifficulty.
        private LevelDifficulty GetLevelType(int levelIndex)
        {
            return _levelSession?.PeekDifficulty(levelIndex) ?? LevelDifficulty.Normal;
        }
    }
}
