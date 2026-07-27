using BallSort.GameData;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    public static class ColorConfigTintBaker
    {
        private static readonly int TintRId = Shader.PropertyToID("_TintR");

        public static void Bake(ColorConfigDb db)
        {
            if (db == null) return;
            foreach (var config in db.Configs)
            {
                foreach (var mat in ColorConfigDb.GetMainGroupMaterials(config))
                {
                    Write(mat, config.mainColor);
                }
                Write(config.starMaterial, config.starColor);
                Write(config.keyMaterial, config.keyColor);
                Write(config.sameColorInMaterial, config.sameColorInColor);
                Write(config.sameColorOutMaterial, config.sameColorOutColor);
            }
            AssetDatabase.SaveAssets();
        }

        public static void PullFromMaterials(ColorConfigDb db)
        {
            if (db == null) return;
            Undo.RecordObject(db, "Pull Tint Colors");
            foreach (var config in db.Configs)
            {
                Read(config.mainMaterial, ref config.mainColor);
                Read(config.starMaterial, ref config.starColor);
                Read(config.keyMaterial, ref config.keyColor);
                Read(config.sameColorInMaterial, ref config.sameColorInColor);
                Read(config.sameColorOutMaterial, ref config.sameColorOutColor);
            }
            EditorUtility.SetDirty(db);
        }

        private static void Write(Material mat, Color color)
        {
            if (mat == null) return;
            Undo.RecordObject(mat, "Bake Tint Color");
            mat.SetColor(TintRId, color);
            EditorUtility.SetDirty(mat);
        }

        private static void Read(Material mat, ref Color color)
        {
            if (mat != null && mat.HasProperty(TintRId)) color = mat.GetColor(TintRId);
        }
    }
}
