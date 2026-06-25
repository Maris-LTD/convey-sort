using System.Collections.Generic;
using BallSort.Gameplay;
using Newtonsoft.Json;

namespace BallSort.MapTool.Modifiers
{
    /// <summary>
    /// Converts modifier configs to/from the runtime <c>metaData</c> string used by HolderData/MoverData.
    /// Encodes a JSON array of <see cref="MechanicEntry"/> and decodes via <see cref="ModifierFactory.ParseMechanics"/>
    /// so the format always matches the runtime parser.
    /// </summary>
    public static class ModifierMetaCodec
    {
        public static string EncodeHolder(HolderModifierConfig config) => Encode(config);

        public static string EncodeMover(MoverModifierConfig config) => Encode(config);

        public static HolderModifierConfig DecodeHolder(string metaData)
        {
            var entry = FirstEntry(metaData);
            if (entry == null) return null;

            var config = ModifierConfigRegistry.CreateHolder((MechanicType)entry.mechanicType);
            config?.FromMechanicData(entry.mechanicData);
            return config;
        }

        public static MoverModifierConfig DecodeMover(string metaData)
        {
            var entry = FirstEntry(metaData);
            if (entry == null) return null;

            var config = ModifierConfigRegistry.CreateMover((MechanicType)entry.mechanicType);
            config?.FromMechanicData(entry.mechanicData);
            return config;
        }

        private static string Encode(ModifierConfig config)
        {
            if (config == null) return string.Empty;
            return JsonConvert.SerializeObject(new List<MechanicEntry>
            {
                new MechanicEntry
                {
                    mechanicType = (int)config.Type,
                    mechanicData = config.ToMechanicData(),
                }
            });
        }

        private static MechanicEntry FirstEntry(string metaData)
        {
            var entries = ModifierFactory.ParseMechanics(metaData);
            return entries != null && entries.Count > 0 ? entries[0] : null;
        }
    }
}
