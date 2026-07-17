using System;
using MNV;
using Sirenix.OdinInspector;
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

        [SerializeField, ValueDropdown(nameof(GetImageNames))]
        private string imageIndex;

        [NonSerialized] private Sprite _sprite;

        public Sprite Sprite
        {
            get
            {
                if (_sprite == null)
                    _sprite = Resources.Load<Sprite>("UI/Journey/ChapterImage/" + imageIndex);
                return _sprite;
            }
        }
        
#if UNITY_EDITOR
        private static ValueDropdownList<string> GetImageNames()
        {
            var result = new ValueDropdownList<string>();

            var guids = UnityEditor.AssetDatabase.FindAssets(
                "t:Sprite",
                new[] { "Assets/Resources/UI/Journey/ChapterImage" }
            );

            foreach (var guid in guids)
            {
                var path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);

                var sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path);

                if (sprite == null)
                    continue;

                string fileName = System.IO.Path.GetFileNameWithoutExtension(path);

                result.Add(fileName, fileName);
            }

            return result;
        }
#endif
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