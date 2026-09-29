using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.BattlePass
{
    public class BattlePassStageItem : MonoBehaviour
    {
        [SerializeField] private GameObject lockedNumber;
        [SerializeField] private TextMeshProUGUI stageText;
        [SerializeField] private GameObject openNumber;
        [SerializeField] private TextMeshProUGUI openStageText;
        [SerializeField] private Image progressImage;
        [SerializeField] private GameObject progressBackground;
        [SerializeField] private GameObject currentMarker;
        [SerializeField] private BattlePassTrackView freeTrack;
        [SerializeField] private BattlePassTrackView premiumTrack;

        public int Stage { get; private set; }

        public void Bind(BattlePassService service, int stage, Action<int, BattlePassTrack> onClaim)
        {
            Stage = stage;
            string label = (stage + 1).ToString();
            if (stageText != null)
                stageText.text = label;
            if (openStageText != null)
                openStageText.text = label;

            freeTrack.Bind(service.GetRewards(stage, BattlePassTrack.Free), () => onClaim(stage, BattlePassTrack.Free));
            premiumTrack.Bind(service.GetRewards(stage, BattlePassTrack.Premium),
                () => onClaim(stage, BattlePassTrack.Premium));
        }

        public void Refresh(BattlePassService service, BattlePassSnapshot snapshot)
        {
            freeTrack.SetState(service.GetStageState(Stage, BattlePassTrack.Free));
            premiumTrack.SetState(service.GetStageState(Stage, BattlePassTrack.Premium));

            bool reached = Stage <= snapshot.CurrentStage || snapshot.IsCompleted;
            if (lockedNumber != null)
                lockedNumber.SetActive(!reached);
            if (openNumber != null)
                openNumber.SetActive(reached);

            if (progressBackground != null)
                progressBackground.SetActive(true);
            if (progressImage != null)
                progressImage.fillAmount = FillFor(snapshot);
            if (currentMarker != null)
                currentMarker.SetActive(Stage == Mathf.Min(snapshot.CurrentStage, snapshot.StageCount - 1));
        }

        private float FillFor(BattlePassSnapshot snapshot)
        {
            if (Stage + 1 < snapshot.CurrentStage)
                return 1f;

            if (Stage + 1 > snapshot.CurrentStage || snapshot.KeysNeeded <= 0)
                return snapshot.IsCompleted ? 1f : 0f;

            return Mathf.Clamp01((float)snapshot.KeysInStage / snapshot.KeysNeeded);
        }
    }
}
