using BallSort.GameData;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    public static class ColorConfigTintBaker
    {
        private static readonly int TintRId = Shader.PropertyToID("_TintR");
        private static readonly int TintBId = Shader.PropertyToID("_TintB");

        public static void Bake(ColorConfigDb db)
        {
            if (db == null) return;
            foreach (var config in db.Configs)
            {
                foreach (var mat in ColorConfigDb.GetMainGroupMaterials(config))
                {
                    Write(mat, config.mainColor, TintRId);
                }
                Write(config.starMaterial, config.starColor, TintRId);
                Write(config.keyMaterial, config.keyColor, TintRId);
                Write(config.camouflageMaterial, config.camouflageColor, TintRId);
                Write(config.sameColorInMaterial, config.sameColorInColor, TintRId);
                Write(config.sameColorOutMaterial, config.sameColorOutColor, TintBId);
            }
            AssetDatabase.SaveAssets();
        }

        public static void PullFromMaterials(ColorConfigDb db)
        {
            if (db == null) return;
            Undo.RecordObject(db, "Pull Tint Colors");
            foreach (var config in db.Configs)
            {
                Read(config.mainMaterial, ref config.mainColor, TintRId);
                Read(config.starMaterial, ref config.starColor, TintRId);
                Read(config.keyMaterial, ref config.keyColor, TintRId);
                Read(config.camouflageMaterial, ref config.camouflageColor, TintRId);
                Read(config.sameColorInMaterial, ref config.sameColorInColor, TintRId);
                Read(config.sameColorOutMaterial, ref config.sameColorOutColor, TintBId);
            }
            EditorUtility.SetDirty(db);
        }

        private static void Write(Material mat, Color color, int propId)
        {
            if (mat == null) return;
            Undo.RecordObject(mat, "Bake Tint Color");
            mat.SetColor(propId, color);
            EditorUtility.SetDirty(mat);
        }

        private static void Read(Material mat, ref Color color, int propId)
        {
            if (mat != null && mat.HasProperty(propId)) color = mat.GetColor(propId);
        }
    }
}
