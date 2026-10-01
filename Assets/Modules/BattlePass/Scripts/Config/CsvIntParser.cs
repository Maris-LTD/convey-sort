using System.Globalization;

namespace Games.Modules.BattlePass
{
    public static class CsvIntParser
    {
        public const char Separator = ',';

        public static bool TryParseCells(string raw, out int?[] cells)
        {
            cells = null;
            if (raw == null)
                return false;

            string[] tokens = raw.Split(Separator);
            var result = new int?[tokens.Length];
            for (int i = 0; i < tokens.Length; i++)
            {
                if (!TryParseCell(tokens[i], out result[i]))
                    return false;
            }

            cells = result;
            return true;
        }

        public static bool TryParseRequired(string raw, out int[] values)
        {
            values = null;
            if (!TryParseCells(raw, out int?[] cells))
                return false;

            var result = new int[cells.Length];
            for (int i = 0; i < cells.Length; i++)
            {
                if (!cells[i].HasValue)
                    return false;

                result[i] = cells[i].Value;
            }

            values = result;
            return true;
        }

        public static bool TryParseCell(string token, out int? value)
        {
            value = null;
            string trimmed = token?.Trim();
            if (string.IsNullOrEmpty(trimmed))
                return true;

            if (!int.TryParse(trimmed, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int parsed)
                || parsed < 0)
                return false;

            value = parsed;
            return true;
        }
    }
}
