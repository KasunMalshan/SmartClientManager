using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace SmartClientManager.Helpers
{
    /// <summary>
    /// Centralizes input validation rules for client records, file passphrases, and form fields.
    /// </summary>
    public static class ValidationHelper
    {
        private static readonly Regex ClientIdRegex = new(@"^[A-Za-z0-9\-_]{3,20}$", RegexOptions.Compiled);
        private static readonly Regex UsernameRegex = new(@"^[A-Za-z0-9._\-]{3,50}$", RegexOptions.Compiled);
        private static readonly Regex PhoneAllowedCharsRegex = new(@"^[\d\s\+\-\(\)]{7,25}$", RegexOptions.Compiled);
        private static readonly Regex EmailDomainRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", RegexOptions.Compiled);

        public static bool IsValidClientId(string? clientId)
        {
            return !string.IsNullOrWhiteSpace(clientId) && ClientIdRegex.IsMatch(clientId.Trim());
        }

        public static bool IsValidUsername(string? username)
        {
            return !string.IsNullOrWhiteSpace(username) && UsernameRegex.IsMatch(username.Trim());
        }

        public static bool IsValidName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            string trimmed = name.Trim();
            return trimmed.Length >= 2 && trimmed.Length <= 100;
        }

        public static bool IsValidAddress(string? address)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                return false;
            }

            string trimmed = address.Trim();
            return trimmed.Length >= 5 && trimmed.Length <= 250;
        }

        public static bool IsValidPhoneNumber(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return false;
            }

            string trimmed = phone.Trim();
            if (!PhoneAllowedCharsRegex.IsMatch(trimmed))
            {
                return false;
            }

            int digitCount = 0;
            foreach (char ch in trimmed)
            {
                if (char.IsDigit(ch))
                {
                    digitCount++;
                }
            }

            return digitCount >= 7 && digitCount <= 15;
        }

        public static bool IsValidEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            string trimmed = email.Trim();
            if (!EmailDomainRegex.IsMatch(trimmed))
            {
                return false;
            }

            try
            {
                var parsed = new MailAddress(trimmed);
                return string.Equals(parsed.Address, trimmed, StringComparison.OrdinalIgnoreCase);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public static bool IsValidEncryptionPassword(string? password)
        {
            return !string.IsNullOrWhiteSpace(password) && password.Length >= 6;
        }

        /// <summary>
        /// Validates all client fields at once and returns user-friendly validation errors.
        /// </summary>
        public static IReadOnlyList<string> ValidateClientInputs(
            string? clientId,
            string? clientName,
            string? address,
            string? phoneNumber,
            string? email)
        {
            var errors = new List<string>();

            if (!IsValidClientId(clientId))
            {
                errors.Add("Client ID is required (3-20 characters: letters, numbers, '-' or '_').");
            }

            if (!IsValidName(clientName))
            {
                errors.Add("Client Name is required and must be 2 to 100 characters.");
            }

            if (!IsValidAddress(address))
            {
                errors.Add("Address is required and must be 5 to 250 characters.");
            }

            if (!IsValidPhoneNumber(phoneNumber))
            {
                errors.Add("Phone Number must contain 7 to 15 digits (spaces, +, -, () allowed).");
            }

            if (!IsValidEmail(email))
            {
                errors.Add("Email must be a valid email address (e.g., client@domain.com).");
            }

            return errors;
        }
    }
}
