using TMPro;
using UnityEngine;

namespace Games.Core.Ui
{
    public interface IUiTheme
    {
        TMP_FontAsset Font { get; }
        Material GetFontMaterial(string style);
    }
}
