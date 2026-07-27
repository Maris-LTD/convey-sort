using BallSort.GameData;
using Electron.Runtime;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    public enum TintTarget { Main, Star, Key, SameColorIn, SameColorOut }

    [CreateAssetMenu(fileName = "ColorPickSettings", menuName = "VcGame/Tool/Color Pick Settings")]
    public class ColorConfigTintSettings : ScriptableObject, IMaterialPropertySettings
    {
        [SerializeField] private ColorConfigDb db;
        [SerializeField] private TintTarget previewTarget = TintTarget.Main;

        private static readonly int TintRId = Shader.PropertyToID("_TintR");

        public ColorConfigDb Db => db;

        public int Count => db != null ? db.Configs.Count : 0;

        public void Set(int index, MaterialPropertyBlock mpb)
        {
            if (db == null) return;
            var config = db.Configs[index];
            var color = previewTarget switch
            {
                TintTarget.Star => config.starColor,
                TintTarget.Key => config.keyColor,
                TintTarget.SameColorIn => config.sameColorInColor,
                TintTarget.SameColorOut => config.sameColorOutColor,
                _ => config.mainColor,
            };
            mpb.SetVector(TintRId, color);
        }
    }
}
