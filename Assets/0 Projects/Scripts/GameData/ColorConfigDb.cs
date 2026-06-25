using System.Collections.Generic;
using UnityEngine;

namespace BallSort.GameData
{
    [System.Serializable]
    public class ColorConfig
    {
        public int colorId;
        public Color mainColor;
        public Material mainMaterial;
        public Material starMaterial;
    }

    [CreateAssetMenu(fileName =  "ColorConfigs", menuName = "VcGame/Shared/ColorConfig", order = 0)]
    public class ColorConfigDb : ScriptableObject
    {
        [SerializeField] private List<ColorConfig> colorConfigs = new ();
        private readonly Dictionary<int, ColorConfig> _colorConfigDict = new ();

        // Read-only access to the configured colors, used by the map authoring tools to list choices.
        public IReadOnlyList<ColorConfig> Configs => colorConfigs;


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

        public Material GetMainMaterial(int id)
        {
            if (!_colorConfigDict.ContainsKey(id))
            {
                BuildConfig();
            }
            
            return _colorConfigDict[id].mainMaterial;
        }

        public Material GetStarMaterial(int id)
        {
            if (!_colorConfigDict.ContainsKey(id))
            {
                BuildConfig();
            }

            return _colorConfigDict[id].starMaterial;
        }
    }
}