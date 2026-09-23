using Electron.Eject;
using TMPro;
using UnityEngine;

namespace Games.Core.Ui
{
    [DefaultExecutionOrder(-100)]
    [RequireComponent(typeof(TMP_Text))]
    public class ThemedText : MonoBehaviour
    {
        public const string DefaultStyle = "default";

        [SerializeField] private string style = DefaultStyle;

        [Inject] private readonly IUiTheme _theme;

        private void Awake()
        {
            Apply();
        }

        public void Apply()
        {
            if (_theme == null || _theme.Font == null)
                return;

            TMP_Text text = GetComponent<TMP_Text>();
            text.font = _theme.Font;
            text.fontSharedMaterial = _theme.GetFontMaterial(style);
        }
    }
}
