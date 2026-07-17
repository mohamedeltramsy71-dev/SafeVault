using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace SafeVault.Api.Services
{
    public interface IValidationService
    {
        string SanitizeInput(string input);
        bool ValidateUsername(string username);
        bool ValidateEmail(string email);
        bool ValidatePassword(string password);
    }

    public class ValidationService : IValidationService
    {
        public string SanitizeInput(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            // Use HtmlEncode to neutralize any HTML/JS — safer than regex tag-stripping
            return System.Net.WebUtility.HtmlEncode(input);
        }

        public bool ValidateUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            // Alphanumeric only, 3 to 20 characters
            return Regex.IsMatch(username, @"^[a-zA-Z0-9]{3,20}$");
        }

        public bool ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Simple robust check for email format
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public bool ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8 || password.Length > 72)
                return false;

            bool hasUpper = password.Any(char.IsUpper);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSpecial = password.Any(c => !char.IsLetterOrDigit(c));

            return hasUpper && hasDigit && hasSpecial;
        }
    }
}
