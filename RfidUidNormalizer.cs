using System;
using System.Linq;

namespace SmartCashDisbursementApp
{
    internal static class RfidUidNormalizer
    {
        internal static string Normalize(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            string candidate = value.Trim();
            int separator = candidate.IndexOf(':');
            if (separator >= 0)
            {
                string prefix = candidate[..separator].Trim();
                if (prefix.Equals("UID", StringComparison.OrdinalIgnoreCase) ||
                    prefix.Equals("Card UID", StringComparison.OrdinalIgnoreCase))
                    candidate = candidate[(separator + 1)..];
            }

            return string.Concat(candidate.Where(character =>
                    !char.IsWhiteSpace(character) && character != ':' && character != '-'))
                .ToUpperInvariant();
        }

        internal static bool IsValid(string? value)
        {
            string normalized = Normalize(value);
            return normalized.Length > 0 &&
                   normalized.Length <= 50 &&
                   normalized.Length % 2 == 0 &&
                   normalized.All(Uri.IsHexDigit);
        }
    }
}