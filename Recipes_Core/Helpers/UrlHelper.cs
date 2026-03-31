using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace Recipes_Core.Helpers
{
    public static class UrlHelper
    {
        public static string ToUrlFriendly(string phrase)
        {
            if (string.IsNullOrWhiteSpace(phrase))
                return string.Empty;

            // Normalize and remove diacritics
            string normalized = phrase.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (char c in normalized)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }

            string cleaned = sb.ToString().Normalize(NormalizationForm.FormC);

            // Lowercase, trim, and replace spaces with hyphens
            cleaned = cleaned.ToLowerInvariant().Trim();
            cleaned = Regex.Replace(cleaned, @"\s+", "-");

            // Remove invalid characters
            cleaned = Regex.Replace(cleaned, @"[^a-z0-9\-]", "");

            // Encode for safety (optional if already clean)
            return HttpUtility.UrlEncode(cleaned);
        }

        public static string FromUrlFriendly(string normalized)
        {
            if (string.IsNullOrWhiteSpace(normalized))
                return string.Empty;

            // Decode any encoded characters (e.g., %20, %2F)
            string decoded = HttpUtility.UrlDecode(normalized);

            // Replace hyphens with spaces
            string restored = decoded.Replace("-", " ");

            return restored;
        }

    }
}
