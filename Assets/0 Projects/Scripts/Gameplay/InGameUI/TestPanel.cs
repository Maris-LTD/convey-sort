using BallSort.Global;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class TestPanel : MonoBehaviour
    {
        private static TestPanel _instance;

        public static bool SetVisible(bool visible)
        {
            if (visible && !AppBuildVariant.TestToolsEnabled)
                return false;

            TestPanel panel = Resolve();

            if (panel == null)
                return false;

            panel.gameObject.SetActive(visible);
            return true;
        }

        private static TestPanel Resolve()
        {
            if (_instance == null)
                _instance = FindAnyObjectByType<TestPanel>(FindObjectsInactive.Include);

            return _instance;
        }

        private void Awake()
        {
            _instance = this;

            if (!AppBuildVariant.TestToolsEnabled)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
