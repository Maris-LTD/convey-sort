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

    public abstract class RewardJourney
    {
        public int level;
    }

    [Serializable]
    public class ChapterRewardJourney : RewardJourney
    {
        public string name;
        public int start, end;
        public Sprite image;
    }

    [Serializable]
    public class LevelRewardJourney : RewardJourney
    {
        public RewardData[] rewardData;
    }
}