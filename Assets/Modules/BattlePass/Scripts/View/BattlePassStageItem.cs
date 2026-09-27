using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.BattlePass
{
    public class BattlePassStageItem : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI stageText;
        [SerializeField] private Image progressImage;
        [SerializeField] private GameObject progressBackground;
        [SerializeField] private GameObject currentMarker;
        [SerializeField] private BattlePassTrackView freeTrack;
        [SerializeField] private BattlePassTrackView premiumTrack;

        public int Stage { get; private set; }

        public void Bind(BattlePassService service, int stage, Action<int, BattlePassTrack> onClaim)
        {
            Stage = stage;
            if (stageText != null)
                stageText.text = (stage + 1).ToString();

            freeTrack.Bind(service.GetRewards(stage, BattlePassTrack.Free), () => onClaim(stage, BattlePassTrack.Free));
            premiumTrack.Bind(service.GetRewards(stage, BattlePassTrack.Premium),
                () => onClaim(stage, BattlePassTrack.Premium));
        }

        public void Refresh(BattlePassService service, BattlePassSnapshot snapshot)
        {
            freeTrack.SetState(service.GetStageState(Stage, BattlePassTrack.Free));
            premiumTrack.SetState(service.GetStageState(Stage, BattlePassTrack.Premium));

            bool isLast = Stage >= snapshot.StageCount - 1;
            if (progressBackground != null)
                progressBackground.SetActive(!isLast);
            if (progressImage != null)
                progressImage.fillAmount = isLast ? 0f : FillFor(snapshot);
            if (currentMarker != null)
                currentMarker.SetActive(Stage == snapshot.CurrentStage && !snapshot.IsCompleted);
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
