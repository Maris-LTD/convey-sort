using System.Collections.Generic;
using UnityEngine;

namespace BallSort.GameData
{
    [System.Serializable]
    public class ColorConfig
    {
        public int colorId;
        [ColorUsage(false, true)] public Color mainColor;
        [ColorUsage(false, true)] public Color starColor;
        [ColorUsage(false, true)] public Color keyColor;
        [ColorUsage(false, true)] public Color sameColorInColor;
        [ColorUsage(false, true)] public Color sameColorOutColor;
        [ColorUsage(false, true)] public Color camouflageColor;
        public Material mainMaterial;
        public Material starMaterial;
        public Material keyMaterial;
        public Material camouflageMaterial;
        public Material sameColorInMaterial;
        public Material sameColorOutMaterial;
        public List<Material> extraMaterials = new();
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

        // Chưa có art riêng cho lớp ngụy trang thì trả về null để caller fallback sang main material.
        public Material GetCamouflageMaterial(int id)
        {
            if (!_colorConfigDict.ContainsKey(id))
            {
                BuildConfig();
            }

            return _colorConfigDict.TryGetValue(id, out var config) ? config.camouflageMaterial : null;
        }

        public Material GetKeyMaterial(int id)
        {
            if (!_colorConfigDict.ContainsKey(id))
            {
                BuildConfig();
            }

            return _colorConfigDict[id].keyMaterial;
        }

        // public Material GetSameColorInMaterial(int id)
        // {
        //     if (!_colorConfigDict.ContainsKey(id))
        //     {
        //         BuildConfig();
        //     }
        //
        //     return _colorConfigDict[id].sameColorInMaterial;
        // }

        public Material GetSameColorOutMaterial(int id)
        {
            if (!_colorConfigDict.ContainsKey(id))
            {
                BuildConfig();
            }

            return _colorConfigDict[id].sameColorOutMaterial;
        }

        public static IEnumerable<Material> GetMainGroupMaterials(ColorConfig config)
        {
            if (config.mainMaterial != null) yield return config.mainMaterial;
            if (config.extraMaterials == null) yield break;
            foreach (var mat in config.extraMaterials)
            {
                if (mat != null) yield return mat;
            }
        }
    }
}