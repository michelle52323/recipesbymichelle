using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Recipes_Core.Data;
using Recipes_Core.Helpers;
using Recipes_Core.Models.Entities;
using Recipes_Core.Models.ViewModels.Recipe;
using Recipes_Core.Services;

namespace Recipes_Core.Models
{
    public class BasePageModel : PageModel
    {

        protected readonly AppDbContext _context;

        protected readonly ThemeService _themeService;

        public BasePageModel(AppDbContext context, ThemeService themeService)
        {
            _context = context;
            _themeService = themeService;
        }


        [ViewData]
        public int ThemeId { get; set; }

        [ViewData]
        public List<ThemeVariableColor> ThemeColors { get; set; }

        public string preferredLayout { get; set; }

        public string Message { get; set; }


        protected async Task LoadThemeAsync()
        {

            ThemeId = _themeService.setThemeId();

            ThemeColors = await (_themeService.GetThemeColorsAsync(ThemeId));
        }

        protected async Task LoadPublicThemeAsync()
        {
            int parsedThemeId;

            if (Request.Cookies.TryGetValue("themeCookie", out var themeCookieValue) &&
                int.TryParse(themeCookieValue, out parsedThemeId))
            {
                ThemeId = parsedThemeId;
            }
            else
            {
                ThemeId = _themeService.setThemeId();
            }

            ThemeColors = await _themeService.GetThemeColorsAsync(ThemeId);
        }

    }
}
