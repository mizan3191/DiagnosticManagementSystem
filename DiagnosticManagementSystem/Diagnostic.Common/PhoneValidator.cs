using System.Text.RegularExpressions;

namespace Diagnostic.Common
{
    /// <summary>Single source of truth for phone number rules: 11 digits, starting with 0 (e.g. 01712345678).</summary>
    public static class PhoneValidator
    {
        public const string Message = "Phone number must start with 0 and be exactly 11 digits (e.g. 01712345678).";

        /// <summary>True when the phone is exactly 11 digits and starts with 0.</summary>
        public static bool IsValid(string? phone) => Regex.IsMatch((phone ?? string.Empty).Trim(), @"^0\d{10}$");

        /// <summary>True when the phone is empty or valid (for optional phone fields).</summary>
        public static bool IsValidOrEmpty(string? phone) => string.IsNullOrWhiteSpace(phone) || IsValid(phone);
    }
}
