using System;
using Games.Core.Economy;
using Games.Core.Ui;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace Games.Modules.Journey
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
        public abstract bool IsValid();
    }

    [Serializable]
    [MovedFrom(true, sourceNamespace: "BallSort.Journey", sourceAssembly: "Assembly-CSharp")]
    public class ChapterRewardJourney : RewardJourney
    {
        public string name;
        public int start, end;

#if UNITY_EDITOR
        [SerializeField, SpriteResourceDropdown("Packages/com.games.module.journey/Runtime/Resources/UI/Journey/ChapterImage")]
#else
        [SerializeField]
#endif
        private string imageIndex;
        
        private static readonly System.Collections.Generic.Dictionary<string, Sprite> SpriteCache = new();
        private static readonly System.Collections.Generic.Dictionary<string, Sprite> BackgroundSpriteCache = new();

        [NonSerialized] private Sprite _sprite;
        [NonSerialized] private Sprite _rewardBackgroundSprite;

        public Sprite Sprite
        {
            get
            {
                if (_sprite == null && !string.IsNullOrEmpty(imageIndex))
                {
                    if (!SpriteCache.TryGetValue(imageIndex, out _sprite) || _sprite == null)
                    {
                        _sprite = Resources.Load<Sprite>("UI/Journey/ChapterImage/" + imageIndex);
                        SpriteCache[imageIndex] = _sprite;
                    }
                }
                return _sprite;
            }
        }

        public Sprite RewardBackgroundSprite
        {
            get
            {
                if (_rewardBackgroundSprite == null && !string.IsNullOrEmpty(imageIndex))
                {
                    if (!BackgroundSpriteCache.TryGetValue(imageIndex, out _rewardBackgroundSprite) || _rewardBackgroundSprite == null)
                    {
                        _rewardBackgroundSprite = Resources.Load<Sprite>("UI/Journey/Background/" + imageIndex);
                        BackgroundSpriteCache[imageIndex] = _rewardBackgroundSprite;
                    }
                }
                return _rewardBackgroundSprite;
            }
        }

        /// <summary>
        /// Chapter DEFAULT: ảnh "0" là ảnh journey ai cũng có sẵn từ đầu, không phải thưởng mở khoá
        /// theo mốc level. Nên nó không có khoảng "Level start - end" để hiển thị.
        /// </summary>
        public bool IsDefaultChapter => imageIndex == DefaultImageIndex;

        private const string DefaultImageIndex = "0";

        public override bool IsValid()
        {
            return Sprite != null && RewardBackgroundSprite != null;
        }
    }

    [Serializable]
    [MovedFrom(true, sourceNamespace: "BallSort.Journey", sourceAssembly: "Assembly-CSharp")]
    public class LevelRewardJourney : RewardJourney
    {
        public RewardJourneyData[] rewardData;
        public override bool IsValid() => true;
    }

    [Serializable]
    public struct RewardJourneyData
    {
        public ItemType itemType;
        public int amount;

        public RewardData Reward => new RewardData(itemType, amount);
    }
}