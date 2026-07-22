using System;
using MNV;
using UnityEngine;

namespace BallSort.Journey
{
    [CreateAssetMenu(menuName = "VcGame/Shared/JourneyRewardData")]
    public class JourneyRewardData : ScriptableObject
    {
        [SerializeReference] public RewardJourney[] rewards;
    }

    [Serializable]
    public abstract class RewardJourney
    {
        public int level;
    }

    [Serializable]
    public class ChapterRewardJourney : RewardJourney
    {
        public string name;
        public int start, end;

#if UNITY_EDITOR
        [SerializeField, SpriteResourceDropdown("Assets/Resources/UI/Journey/ChapterImage")]
#else
        [SerializeField]
#endif
        private string imageIndex;

#if UNITY_EDITOR
        [SerializeField, SpriteResourceDropdown("Assets/Resources/UI/Journey/Background")]
#else
        [SerializeField]
#endif
        private string backgroundIndex;

        [NonSerialized] private Sprite _sprite;
        [NonSerialized] private Sprite _rewardBackgroundSprite;

        public Sprite Sprite
        {
            get
            {
                if (_sprite == null)
                    _sprite = Resources.Load<Sprite>("UI/Journey/ChapterImage/" + imageIndex);
                return _sprite;
            }
        }

        public Sprite RewardBackgroundSprite
        {
            get
            {
                if (_rewardBackgroundSprite == null)
                    _rewardBackgroundSprite = Resources.Load<Sprite>("UI/Journey/ChapterBackground/" + backgroundIndex);
                return _rewardBackgroundSprite;
            }
        }
    }

    [Serializable]
    public class LevelRewardJourney : RewardJourney
    {
        public RewardJourneyData[] rewardData;
    }

    [Serializable]
    public struct RewardJourneyData
    {
        public ItemType itemType;
        public int amount;

        public RewardData Reward => new RewardData(itemType, amount);
    }
}