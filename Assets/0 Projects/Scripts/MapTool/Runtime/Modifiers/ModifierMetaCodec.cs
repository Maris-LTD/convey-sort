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

        public static string EncodeHolders(IEnumerable<HolderModifierConfig> configs) => EncodeMany(configs);

        public static string EncodeMovers(IEnumerable<MoverModifierConfig> configs) => EncodeMany(configs);

        public static HolderModifierConfig DecodeHolder(string metaData)
        {
            var list = DecodeHolders(metaData);
            return list.Count > 0 ? list[0] : null;
        }

        public static MoverModifierConfig DecodeMover(string metaData)
        {
            var list = DecodeMovers(metaData);
            return list.Count > 0 ? list[0] : null;
        }

        public static List<HolderModifierConfig> DecodeHolders(string metaData)
        {
            var result = new List<HolderModifierConfig>();
            var entries = ModifierFactory.ParseMechanics(metaData);
            if (entries == null) return result;

            foreach (var entry in entries)
            {
                var config = ModifierConfigRegistry.CreateHolder((MechanicType)entry.mechanicType);
                if (config == null) continue;
                config.FromMechanicData(entry.mechanicData);
                result.Add(config);
            }
            return result;
        }

        public static List<MoverModifierConfig> DecodeMovers(string metaData)
        {
            var result = new List<MoverModifierConfig>();
            var entries = ModifierFactory.ParseMechanics(metaData);
            if (entries == null) return result;

            foreach (var entry in entries)
            {
                var config = ModifierConfigRegistry.CreateMover((MechanicType)entry.mechanicType);
                if (config == null) continue;
                config.FromMechanicData(entry.mechanicData);
                result.Add(config);
            }
            return result;
        }

        private static string Encode(ModifierConfig config)
        {
            if (config == null) return string.Empty;
            return EncodeMany(new[] { config });
        }

        private static string EncodeMany(IEnumerable<ModifierConfig> configs)
        {
            if (configs == null) return string.Empty;

            var entries = new List<MechanicEntry>();
            foreach (var config in configs)
            {
                if (config == null) continue;
                entries.Add(new MechanicEntry
                {
                    mechanicType = (int)config.Type,
                    mechanicData = config.ToMechanicData(),
                });
            }
            return entries.Count == 0 ? string.Empty : JsonConvert.SerializeObject(entries);
        }
    }
}
