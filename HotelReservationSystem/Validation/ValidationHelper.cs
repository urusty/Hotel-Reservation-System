using System.Linq;
using System.Text.RegularExpressions;

namespace HotelReservationSystem.Validation
{
    public static class ValidationHelper
    {
        private static readonly Regex EmailRegex = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled);

        public static bool IsValidEmail(string email)
        {
            return !string.IsNullOrWhiteSpace(email) && EmailRegex.IsMatch(email.Trim());
        }

        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return true;

            string trimmed = phone.Trim();
            if (trimmed.Length < 7 || trimmed.Length > 20)
                return false;

            int digitCount = trimmed.Count(char.IsDigit);
            return digitCount >= 7 && Regex.IsMatch(trimmed, @"^[\d\s\-\+\(\)]+$");
        }
    }
}
