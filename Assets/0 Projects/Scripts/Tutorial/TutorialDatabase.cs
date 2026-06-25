using System.Collections.Generic;
using UnityEngine;

namespace BallSort.Tutorial
{
    [System.Serializable]
    public class TutorialData
    {
        public int level;
        public TutorialInstance tutorialInstance;
    }
    
    [CreateAssetMenu(fileName = "TutorialData", menuName = "VcGame/Shared/TutorialData")]
    public class TutorialDatabase : ScriptableObject
    {
        public List<TutorialData> tutorialsData;

        public TutorialInstance GetInstance(int level)
        {
            return tutorialsData.Find(x => x.level == level)?.tutorialInstance;
        }
    }
}