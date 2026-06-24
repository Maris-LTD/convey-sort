using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class ButtonSetting : MyButton
    {
        protected void Awake()
        {
            GetComponent<Button>().onClick.AddListener(() => PopupManager.Instance.Show<PopupSettings>());
        }
    }
}