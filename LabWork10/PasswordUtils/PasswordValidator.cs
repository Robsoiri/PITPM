using System.Text.RegularExpressions;

namespace PasswordUtils
{
    public static class PasswordValidator
    {
        public static bool ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return false;

            if (password.Length < 8)
                return false;

            bool hasDigit = Regex.IsMatch(password, @"\d");

            bool hasLatinChar = Regex.IsMatch(password, @"a-zA-Z");

            return hasDigit && hasLatinChar;
        }
    }
}
