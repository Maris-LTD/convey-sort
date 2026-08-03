using System.Text.RegularExpressions;

namespace MNV
{
    public static class UsernameValidator
    {
        public const int MaxLength = 16;

        private static readonly Regex AllowedChars =
            new Regex(@"[^a-zA-Z0-9_]", RegexOptions.Compiled);

        // Mọi tên bắt đầu bằng "Player" đều là tên mặc định sinh tự động -> bắt buộc đổi
        private static readonly Regex DefaultName =
            new Regex(@"^player", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static string Filter(string value) => AllowedChars.Replace(value, string.Empty);

        public static bool IsDefaultName(string username) =>
            string.IsNullOrEmpty(username) || DefaultName.IsMatch(username);

        public static bool IsValid(string username, out string error)
        {
            if (string.IsNullOrEmpty(username))
            {
                error = "Username cannot be empty!";
                return false;
            }

            if (username.Length > MaxLength)
            {
                error = $"Username cannot exceed {MaxLength} characters!";
                return false;
            }

            if (DefaultName.IsMatch(username))
            {
                error = "This username is not allowed. Please choose another one!";
                return false;
            }

            error = null;
            return true;
        }
    }
}
