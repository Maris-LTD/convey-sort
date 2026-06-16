using UnityEngine;
using VcGame.Gameplay;

namespace VcGame.MapTool.Modifiers
{
    /// <summary>
    /// Converts modifier configs to/from the runtime <c>metaData</c> string used by HolderData/MoverData.
    /// The envelope is serialized with JsonUtility to match <see cref="ModifierFactory"/>, which parses it
    /// with JsonUtility.FromJson.
    /// </summary>
    public static class ModifierMetaCodec
    {
        public static string EncodeHolder(HolderModifierConfig config)
        {
            if (config == null) return string.Empty;
            return JsonUtility.ToJson(new HolderMechanicData
            {
                mechanicType = (int)config.Type,
                mechanicData = config.ToMechanicData(),
            });
        }

        public static string EncodeMover(MoverModifierConfig config)
        {
            if (config == null) return string.Empty;
            return JsonUtility.ToJson(new MoverMechanicData
            {
                mechanicType = (int)config.Type,
                mechanicData = config.ToMechanicData(),
            });
        }

        public static HolderModifierConfig DecodeHolder(string metaData)
        {
            if (string.IsNullOrEmpty(metaData)) return null;
            var envelope = JsonUtility.FromJson<HolderMechanicData>(metaData);
            if (envelope == null) return null;

            var config = ModifierConfigRegistry.CreateHolder((MechanicType)envelope.mechanicType);
            config?.FromMechanicData(envelope.mechanicData);
            return config;
        }

        public static MoverModifierConfig DecodeMover(string metaData)
        {
            if (string.IsNullOrEmpty(metaData)) return null;
            var envelope = JsonUtility.FromJson<MoverMechanicData>(metaData);
            if (envelope == null) return null;

            var config = ModifierConfigRegistry.CreateMover((MechanicType)envelope.mechanicType);
            config?.FromMechanicData(envelope.mechanicData);
            return config;
        }
    }
}
