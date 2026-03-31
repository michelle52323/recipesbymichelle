using Azure.Core;
using Microsoft.AspNetCore.Mvc;

namespace Recipes_Core.Helpers
{
    public class QueryStringHelper
    {
        public static bool ValidateExists(string? query)
        {
            return !string.IsNullOrWhiteSpace(query);
        }

        public static bool ValidateInt(string? query)
        {
            return !string.IsNullOrWhiteSpace(query) && int.TryParse(query, out _);
        }

        public static bool ValidateGuid(string? query)
        {
            return !string.IsNullOrWhiteSpace(query) && Guid.TryParse(query, out _);
        }

        public static IActionResult RedirectInvalidQueryString(bool isValid)
        {

            if (!isValid)
            {
                return new RedirectToPageResult("/Dashboard");
            }

            return null;
        }

        public static IActionResult RedirectInvalidQueryStringSignIn(bool isValid)
        {

            if (!isValid)
            {
                return new RedirectToPageResult("/SignIn");
            }

            return null;
        }
    }
}
