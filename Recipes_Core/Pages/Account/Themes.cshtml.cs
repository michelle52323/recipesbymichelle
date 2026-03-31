using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Recipes_Core.Data;
using Recipes_Core.Helpers;
using Recipes_Core.Models;
using Recipes_Core.Models.Entities;
using Recipes_Core.Models.Entities.Recipe;
using Recipes_Core.Models.ViewModels.Account;
using Recipes_Core.Services;

namespace Recipes_Core.Pages.Account
{
    public class ThemesModel : BasePageModel
    {
        public ThemesModel(AppDbContext context, ThemeService themeService) : base(context, themeService)
        {
        }

        [BindProperty]
        public ThemeSelectorViewModel ThemeSelectorViewModel { get; set; }

        [BindProperty]
        public int SelectedThemeId { get; set; }
        public List<Theme> Themes { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {

            ThemeSelectorViewModel = new ThemeSelectorViewModel();

            var redirect = AuthHelper.RedirectIfUnauthenticated(HttpContext);
            if (redirect != null) return redirect;

            await LoadThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            SetViewModelDefaults();

            GetThemeId();

            await GetThemes();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string action, string jsAction)
        {

            var resolvedAction = action ?? jsAction;

            switch (resolvedAction)
            {
                case "setTheme":
                    SetThemeId();
                    await LoadTemporaryThemeAsync();
                    break;
                case "revertTheme":
                    return RedirectToPage("/Account/Themes");
                    break;
                case "save":
                    await SaveTheme();
                    return RedirectToPage("/Account/Themes");
                    break;
                case "saveContinue":
                    await SaveTheme();
                    return RedirectToPage("/Dashboard");
                    break;
                    // Add more cases as needed
            }


            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            GetThemeId();

            await GetThemes();

            return Page();
        }

        private async Task GetThemes()
        {
            Themes = await _context.Themes
                .Where(t => t.IsActive)
                .ToListAsync();
        }

        private void SetViewModelDefaults()
        {
            ThemeSelectorViewModel.ThemeId = 0;
        }

        private void GetThemeId()
        {
            ThemeSelectorViewModel.OriginalThemeId = int.Parse(User.FindFirst("ThemeId").Value);
            
            if (ThemeSelectorViewModel.ThemeId == 0)
            {
                ThemeSelectorViewModel.ThemeId = ThemeSelectorViewModel.OriginalThemeId;
                SelectedThemeId = ThemeSelectorViewModel.OriginalThemeId;
            }
            

        }

        private void SetThemeId()
        {
            ThemeSelectorViewModel.ThemeId = SelectedThemeId;
        }

        private void RevertThemeId()
        {
            ThemeSelectorViewModel.ThemeId = ThemeSelectorViewModel.OriginalThemeId;
            SelectedThemeId = ThemeSelectorViewModel.OriginalThemeId;
        }

        private async Task SaveTheme()
        {
            

            try
            {
                int userId = int.Parse(User.FindFirst("UserId").Value);

                var user = await _context.Users
                    .Include(u => u.UserType)
                    .Include(u => u.Gender)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user != null)
                {

                    user.ThemeId = SelectedThemeId;
                    await _context.SaveChangesAsync();
                    var authService = HttpContext.RequestServices.GetRequiredService<AuthService>();
                    await authService.SignInUserAsync(user);
                    CookieHelper.SetOrReplaceCookie(Request, Response, "themeCookie", SelectedThemeId.ToString());
                }


                Message = "Theme updated successfully!";
                TempData["Message"] = Message;
            }
            catch (Exception ex)
            {
                Message = "Error updating theme.";
            }
        }

        protected async Task LoadTemporaryThemeAsync()
        {

            ThemeColors = await (_themeService.GetThemeColorsAsync(SelectedThemeId));
        }
    }
}
