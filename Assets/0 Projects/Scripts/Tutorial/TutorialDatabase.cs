using System.Collections.Generic;
using BallSort.Gameplay;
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
            if (tutorialsData == null)
                return null;

            var instance = tutorialsData.Find(x => x != null && x.level == level)?.tutorialInstance;
            if (instance == null || !IsTutorialSupported(instance))
                return null;

            return instance;
        }

        private static bool IsTutorialSupported(TutorialInstance instance)
        {
            var boosterSteps = instance.GetComponentsInChildren<ClickBoosterButtonStep>(true);
            for (int i = 0; i < boosterSteps.Length; i++)
            {
                if (boosterSteps[i] != null && !BoosterAvailability.IsEnabled(boosterSteps[i].BoosterType))
                    return false;
            }

            return true;
        }
    }
}