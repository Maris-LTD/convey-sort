using System;
using TMPro;
using UnityEngine;

namespace Games.Modules.BattlePass
{
    public class BattlePassStageItem : MonoBehaviour
    {
        [SerializeField] private GameObject lockedNumber;
        [SerializeField] private TextMeshProUGUI stageText;
        [SerializeField] private GameObject openNumber;
        [SerializeField] private TextMeshProUGUI openStageText;
        [SerializeField] private BattlePassSlicedFill progressFill;
        [SerializeField] private GameObject progressBackground;
        [SerializeField] private GameObject currentMarker;
        [SerializeField] private BattlePassTrackView freeTrack;
        [SerializeField] private BattlePassTrackView premiumTrack;

        public int Stage { get; private set; }

        private bool _hasSpecialReward;

        public void Bind(BattlePassService service, int stage, Action<int, BattlePassTrack> onClaim)
        {
            Stage = stage;
            string label = stage.ToString();
            if (stageText != null)
                stageText.text = label;
            if (openStageText != null)
                openStageText.text = label;

            freeTrack.Bind(service.GetRewards(stage, BattlePassTrack.Free), () => onClaim(stage, BattlePassTrack.Free));
            _hasSpecialReward = service.HasSpecialReward(stage);
            if (_hasSpecialReward)
                premiumTrack.BindSpecial();
            else
                premiumTrack.Bind(service.GetRewards(stage, BattlePassTrack.Premium),
                    () => onClaim(stage, BattlePassTrack.Premium));
        }

        public void Refresh(BattlePassService service, BattlePassSnapshot snapshot)
        {
            freeTrack.SetState(service.GetStageState(Stage, BattlePassTrack.Free));
            premiumTrack.SetState(_hasSpecialReward
                ? service.SpecialRewardState
                : service.GetStageState(Stage, BattlePassTrack.Premium));

            bool reached = Stage <= snapshot.CurrentStage || snapshot.IsCompleted;
            if (lockedNumber != null)
                lockedNumber.SetActive(!reached);
            if (openNumber != null)
                openNumber.SetActive(reached);

            if (progressBackground != null)
                progressBackground.SetActive(true);
            if (progressFill != null)
                progressFill.SetFill(FillFor(snapshot));
            if (currentMarker != null)
                currentMarker.SetActive(Stage == Mathf.Min(snapshot.CurrentStage, snapshot.StageCount - 1));
        }

        private float FillFor(BattlePassSnapshot snapshot)
        {
            if (Stage < snapshot.CurrentStage)
                return 1f;

            if (Stage > snapshot.CurrentStage || snapshot.KeysNeeded <= 0)
                return snapshot.IsCompleted ? 1f : 0f;

            return Mathf.Clamp01((float)snapshot.KeysInStage / snapshot.KeysNeeded);
        }
    }
}
