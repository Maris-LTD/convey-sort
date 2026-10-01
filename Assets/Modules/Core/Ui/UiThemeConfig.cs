using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Games.Core.Ui
{
    [CreateAssetMenu(menuName = "Games/Core/Ui Theme", fileName = "UiTheme")]
    public class UiThemeConfig : ScriptableObject, IUiTheme
    {
        [Serializable]
        private struct FontStyle
        {
            public string style;
            public Material material;
        }

        [SerializeField] private TMP_FontAsset font;
        [SerializeField] private List<FontStyle> styles = new();

        public TMP_FontAsset Font => font;

        public Material GetFontMaterial(string style)
        {
            for (int i = 0; i < styles.Count; i++)
            {
                if (styles[i].style == style && styles[i].material != null)
                    return styles[i].material;
            }

            return font != null ? font.material : null;
        }
    }
}
