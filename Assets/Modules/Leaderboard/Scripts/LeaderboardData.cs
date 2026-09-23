using UnityEngine;

namespace Games.Modules.Leaderboard
{
    [System.Serializable]
    public class LeaderboardData
    {
        public int Rank;
        public string UserName;
        public int Score;
        public Sprite Avatar;
        public bool IsMe;
    }
}