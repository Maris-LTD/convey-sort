#if UNITY_EDITOR
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using MNV;
using UnityEngine;

namespace BallSort.OutGame
{
    /// <summary>
    /// CHỈ ĐỂ TEST UI: bơm quà giả vào DailyBonusPopup, bỏ qua Service/tracking/level.
    /// Gắn vào 1 GameObject bất kỳ trong scene có PopupManager (scene Home),
    /// rồi bấm nút trên màn hình Game hoặc phím tắt.
    /// </summary>
    public class DailyBonusTester : MonoBehaviour
    {
        [SerializeField] private bool showOnStart = false;
        [SerializeField] private KeyCode hotKey = KeyCode.D;
        [SerializeField] private bool exceptionCase = false; // true = 2 quà chính (ngoại lệ)

        [Inject] private readonly IGamePopup _gamePopup;

        private void Start()
        {
            if (showOnStart)
                ShowPopup();
        }

        private void Update()
        {
            if (Input.GetKeyDown(hotKey))
                ShowPopup();
        }

        // Nút on-screen (chạy được kể cả khi dùng New Input System).
        private void OnGUI()
        {
            if (GUI.Button(new Rect(20, 20, 220, 60), "Show Daily Bonus"))
                ShowPopup();
        }

        private void ShowPopup()
        {
            if (_gamePopup == null)
            {
                Debug.LogError("[DailyBonusTester] Không có PopupManager trong scene.");
                return;
            }

            DailyBonusResult result = BuildFakeResult();

            DailyBonusPopup popup = _gamePopup.Get<DailyBonusPopup>();
            popup.Setup(result, () => Debug.Log("[DailyBonusTester] Claimed! (grant thật sẽ do Service làm)"));
            _gamePopup.Show<DailyBonusPopup>();
        }

        private DailyBonusResult BuildFakeResult()
        {
            // Quà chính (1, hoặc 2 nếu test ngoại lệ)
            var main = new List<RewardData> { RewardData.Coin(200) };
            if (exceptionCase)
                main.Add(RewardData.Live(15));

            // 8 filler (đủ cho boxCount = 9)
            var filler = new List<RewardData>
            {
                RewardData.Coin(100),
                RewardData.Coin(300),
                RewardData.Live(30),
                RewardData.Booster1(1),
                RewardData.Booster2(1),
                RewardData.Booster3(1),
                RewardData.Booster4(2),
                RewardData.Coin(500),
            };

            return new DailyBonusResult(main, filler);
        }
    }
}
#endif