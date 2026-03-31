using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using Recipes_Core.Models;
using Recipes_Core.Models.ViewModels;
using Recipes_Core.Models.Entities;
using Recipes_Core.Helpers;
using Recipes_Core.Services;
using Recipes_Core.Data;

namespace Recipes_Core.Pages
{
    public class DashboardModel : BasePageModel
    {

        public DashboardModel(AppDbContext context, ThemeService themeService)
        : base(context, themeService)
        {
        }

        public async Task<IActionResult> OnGetAsync()
        {

            var redirect = AuthHelper.RedirectIfUnauthenticated(HttpContext);
            if (redirect != null) return redirect;

            await (LoadThemeAsync());

            // continue with page logic
            SetThemeCookie();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            return Page();

        }

        //public void OnPostAsync() { 
        //}

        public void SetThemeCookie()
        {
            // Step 1: Check if the themeId cookie already exists
            if (!Request.Cookies.ContainsKey("UserTheme"))
            {
                // Step 2: Extract themeId from auth claims
                var themeIdFromClaims = User?.FindFirst("ThemeId")?.Value;

                if (!string.IsNullOrEmpty(themeIdFromClaims))
                {
                    // Step 3: Create the themeId cookie
                    Response.Cookies.Append("UserTheme", themeIdFromClaims, new CookieOptions
                    {
                        HttpOnly = false,
                        Secure = true,
                        SameSite = SameSiteMode.Strict,
                        Expires = DateTimeOffset.UtcNow.AddDays(90)
                    });
                }
            }
        }
    }
}
