using System.Collections.Generic;

namespace BallSort.LevelBalance
{
    public class LevelBalanceEntry
    {
        public static readonly LevelBalanceEntry None = new() { StrategyKey = LevelBalanceStrategyKeys.None };

        public string StrategyKey { get; private set; }
        public List<int> ColorReductionPerLayer { get; private set; }
        public List<int> CompletedColorsPerLayer { get; private set; }
        public int MinHolder { get; private set; }
        public int MaxHolder { get; private set; }
        public int MinLayer { get; private set; }
        public int MaxLayer { get; private set; }

        public static LevelBalanceEntry Reduce(List<int> colorReductionPerLayer, List<int> completedColorsPerLayer)
        {
            return new LevelBalanceEntry
            {
                StrategyKey = LevelBalanceStrategyKeys.Reduce,
                ColorReductionPerLayer = colorReductionPerLayer,
                CompletedColorsPerLayer = completedColorsPerLayer
            };
        }

        public static LevelBalanceEntry Random(int minHolder, int maxHolder, int minLayer, int maxLayer)
        {
            return new LevelBalanceEntry
            {
                StrategyKey = LevelBalanceStrategyKeys.Random,
                MinHolder = minHolder,
                MaxHolder = maxHolder,
                MinLayer = minLayer,
                MaxLayer = maxLayer
            };
        }

        public override string ToString()
        {
            return StrategyKey switch
            {
                LevelBalanceStrategyKeys.Reduce =>
                    $"reduce (giảm màu [{Join(ColorReductionPerLayer)}], đủ bộ [{Join(CompletedColorsPerLayer)}])",
                LevelBalanceStrategyKeys.Random =>
                    $"random (holder {MinHolder}-{MaxHolder}, layer {MinLayer}-{MaxLayer})",
                _ => "none (giữ nguyên level)"
            };
        }

        private static string Join(List<int> values)
        {
            return values == null ? string.Empty : string.Join(",", values);
        }
    }
}
