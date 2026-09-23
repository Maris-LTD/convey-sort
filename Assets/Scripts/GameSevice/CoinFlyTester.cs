using UnityEngine;

namespace MNV
{
    public class CoinFlyTester : MonoBehaviour
    {
        [SerializeField] private RectTransform spawnPoint;

        private void Update()
        {
            if (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.gKey.wasPressedThisFrame)
            {
                UIEffects.Current.FlyCoin(
                    spawnPoint,
                    15,
                    () =>
                    {
                        Debug.Log("Coin fly completed");
                        UserData.Save();
                        UserData.UpdateCoinUI();
                    });
            }

            if (UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.hKey.wasPressedThisFrame)
            {
                UIEffects.Current.FlyBooster(
                    spawnPoint,
                    1,
                    () =>
                    {
                        Debug.Log("Booster fly completed");
                    });
            }
        }
    }
}