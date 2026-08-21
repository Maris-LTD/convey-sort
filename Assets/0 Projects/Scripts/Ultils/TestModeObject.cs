using BallSort.Global;
using UnityEngine;

namespace BallSort.Utils
{
    public class TestModeObject : MonoBehaviour
    {
        private static bool? _isTestMode;

        public static bool isTestMode
        {
            get => _isTestMode ?? AppBuildVariant.TestToolsEnabled;
            set => _isTestMode = value;
        }

        private void Awake()
        {
            if (!isTestMode)
            {
                this.gameObject.SetActive(false);
            }
        }
    }
}
