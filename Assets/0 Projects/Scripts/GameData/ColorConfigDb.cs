using System.Collections.Generic;
using UnityEngine;

namespace VcGame.GameData
{
    [System.Serializable]
    public class ColorConfig
    {
        public int colorId;
        public Color mainColor;
    }

    [CreateAssetMenu(fileName =  "ColorConfigs", menuName = "VcGame/Shared/ColorConfig", order = 0)]
    public class ColorConfigDb : ScriptableObject
    {
        [SerializeField] private List<ColorConfig> colorConfigs = new List<ColorConfig>();
        private readonly Dictionary<int, ColorConfig> _colorConfigDict = new Dictionary<int, ColorConfig>();


        private void BuildConfig()
        {
            _colorConfigDict.Clear();
            foreach (var config in colorConfigs)
            {
                _colorConfigDict.TryAdd(config.colorId, config);
            }
        }

        public Color GetColor(int id)
        {
            if (!_colorConfigDict.ContainsKey(id))
            {
                BuildConfig();
            }
            return _colorConfigDict[id].mainColor;
        }
    }
}