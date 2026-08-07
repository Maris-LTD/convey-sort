using System.Collections.Generic;

namespace BallSort.LevelBalance
{
    // Format: <ranges>_<segments>
    //   ranges: "1-30,31-60,...,501" — mốc cuối không có cận trên nghĩa là tới vô hạn.
    //   segments: các đoạn ngăn bởi '|', cứ 2 đoạn là một lần retry (cặp đầu = retry 1; lượt chơi đầu
    //     không tra bảng, luôn giữ nguyên level).
    //     Đoạn trước = số màu giảm đi ở mỗi layer (số âm), đoạn sau = số màu đủ bộ 8 cần có ở mỗi layer.
    //     Trong mỗi đoạn, các giá trị ngăn bởi ',' và chia đều cho các khoảng level theo thứ tự.
    //     Ô trống = không ràng buộc. Ô đầu của một khoảng là token "random-holder(a-b)-layer(c-d)"
    //     thì cả khoảng đó dùng RandomLayerStrategy.
    public class LevelBalanceConfigParser : ILevelBalanceConfigParser
    {
        private const char SectionSeparator = '_';
        private const char SegmentSeparator = '|';
        private const char ValueSeparator = ',';
        private const char BoundSeparator = '-';

        public LevelBalanceConfig Parse(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return null;

            var sections = raw.Split(new[] { SectionSeparator }, 2);
            if (sections.Length != 2)
            {
                LevelBalanceLog.Warn("Sai format: thiếu dấu '_' ngăn khoảng level với bảng config");
                return null;
            }

            var ranges = ParseRanges(sections[0]);
            if (ranges.Count == 0)
            {
                if (LevelBalanceLog.Enabled)
                    LevelBalanceLog.Warn($"Không đọc được khoảng level nào từ '{sections[0]}'");
                return null;
            }

            var segments = sections[1].Split(SegmentSeparator);
            int attemptCount = segments.Length / 2;
            if (attemptCount == 0)
            {
                LevelBalanceLog.Warn("Bảng config cần ít nhất 2 đoạn '|' cho 1 lượt chơi");
                return null;
            }

            var entries = new LevelBalanceEntry[attemptCount][];
            for (int attempt = 0; attempt < attemptCount; attempt++)
            {
                entries[attempt] = ParseAttempt(segments[attempt * 2], segments[attempt * 2 + 1], ranges.Count);
            }

            return new LevelBalanceConfig(ranges, entries);
        }

        private static List<LevelRange> ParseRanges(string section)
        {
            var result = new List<LevelRange>();
            var tokens = section.Split(ValueSeparator);

            for (int i = 0; i < tokens.Length; i++)
            {
                var bounds = tokens[i].Split(BoundSeparator);
                if (!int.TryParse(bounds[0], out int from)) continue;

                int to = bounds.Length > 1 && int.TryParse(bounds[1], out int parsedTo) ? parsedTo : int.MaxValue;
                result.Add(new LevelRange(from, to));
            }

            return result;
        }

        private static LevelBalanceEntry[] ParseAttempt(string reductionSegment, string completedSegment,
            int rangeCount)
        {
            var row = new LevelBalanceEntry[rangeCount];

            var reductionValues = reductionSegment.Split(ValueSeparator);
            var completedValues = completedSegment.Split(ValueSeparator);
            int layerCount = reductionValues.Length / rangeCount;
            if (layerCount <= 0 && LevelBalanceLog.Enabled)
            {
                LevelBalanceLog.Warn($"Đoạn '{reductionSegment}' có {reductionValues.Length} ô, không chia đủ cho {rangeCount} khoảng level");
            }

            for (int i = 0; i < rangeCount; i++)
            {
                row[i] = layerCount > 0
                    ? ParseEntry(reductionValues, completedValues, i * layerCount, layerCount)
                    : LevelBalanceEntry.None;
            }

            return row;
        }

        private static LevelBalanceEntry ParseEntry(string[] reductionValues, string[] completedValues,
            int offset, int layerCount)
        {
            var head = ValueAt(reductionValues, offset);
            if (RandomLayerToken.IsRandom(head)) return RandomLayerToken.Parse(head);

            var reduction = ReadLayers(reductionValues, offset, layerCount, true);
            var completed = ReadLayers(completedValues, offset, layerCount, false);
            if (!HasTarget(reduction) && !HasTarget(completed)) return LevelBalanceEntry.None;

            return LevelBalanceEntry.Reduce(reduction, completed);
        }

        // Cột giảm màu ghi số âm (-1 = bớt 1 màu), cột đủ bộ ghi số dương. Cả hai quy về số dương cho strategy.
        private static List<int> ReadLayers(string[] values, int offset, int layerCount, bool negated)
        {
            var result = new List<int>(layerCount);
            for (int i = 0; i < layerCount; i++)
            {
                int value = int.TryParse(ValueAt(values, offset + i), out int parsed) ? parsed : 0;
                if (negated) value = -value;
                result.Add(value > 0 ? value : 0);
            }
            return result;
        }

        private static bool HasTarget(List<int> values)
        {
            for (int i = 0; i < values.Count; i++)
            {
                if (values[i] > 0) return true;
            }
            return false;
        }

        private static string ValueAt(string[] values, int index)
        {
            return index >= 0 && index < values.Length ? values[index] : string.Empty;
        }
    }
}
