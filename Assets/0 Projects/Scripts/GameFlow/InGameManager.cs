using UnityEngine;

namespace VcGame.GameFlow
{
    public class InGameManager : MonoBehaviour
    {
        public static InGameManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}