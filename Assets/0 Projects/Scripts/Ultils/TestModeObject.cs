using UnityEngine;

namespace BallSort.Utils
{
    public class TestModeObject : MonoBehaviour
    {
        public static bool isTestMode = false;

        private void Awake()
        {
            if (!isTestMode)
            {
                this.gameObject.SetActive(false);
            }
        }
    }
}