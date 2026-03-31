using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace Recipes_Core.Helpers
{
    public class AuthHelper
    {

        public static IActionResult RedirectIfUnauthenticated(HttpContext context)
        {
            if (!context.User.Identity.IsAuthenticated)
            {
                return new RedirectToPageResult("/Signin");
            }

            return null;
        }


    }
}
