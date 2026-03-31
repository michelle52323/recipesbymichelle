using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Recipes_Core.Data;
using Recipes_Core.Models;
using Recipes_Core.Services;
using Recipes_Core.Models.ViewModels.Account;
using Recipes_Core.Helpers;
using Recipes_Core.Models.Entities;
using Recipes_Core.Security;

namespace Recipes_Core.Pages.Account
{
    public class ChangePasswordModel : BasePageModel
    {
        public ChangePasswordModel(AppDbContext context, ThemeService themeService) : base(context, themeService)
        {
        }

        [BindProperty]
        public ChangePasswordViewModel ChangePasswordViewModel { get; set; }

        private User User {  get; set; }

        public async Task<IActionResult> OnGetAsync()
        {


            var redirect = AuthHelper.RedirectIfUnauthenticated(HttpContext);
            if (redirect != null) return redirect;

            await LoadThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string action)
        {

            var redirect = AuthHelper.RedirectIfUnauthenticated(HttpContext);
            if (redirect != null) return redirect;

           var isValid =  await ValidatePassword();

            if (!ModelState.IsValid || !isValid)
            {

                await LoadThemeAsync();

                preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

                return Page();
            }

            if (action == "SaveContinue")
            {
                await PerformSave();

                TempData["Message"] = Message;

                return RedirectToPage("/Dashboard");
            }
            else if (action == "Cancel")
            {
                return RedirectToPage("/Dashboard");
            }

            await LoadThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";


            TempData["Message"] = Message;

            return RedirectToPage("/Account/ChangePassword");
        }

        public async Task<bool> ValidatePassword()
        {
            int errorCount = 0;

            // 1. Get user ID from auth cookie
            var userIdClaim = HttpContext.User.FindFirst("UserId")?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return false;
            }

            // 2. Fetch user from DB
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                return false;
            }

            User = user;

            // 3. Validate current password (case-sensitive)
            if (!String.IsNullOrEmpty(ChangePasswordViewModel.CurrentPassword))
            {
                if (!PasswordHasher.Verify(ChangePasswordViewModel.CurrentPassword, user.Password))
                {
                    ModelState.AddModelError("ChangePasswordViewModel.CurrentPassword", "Current password is incorrect.");
                    errorCount++;
                }
            }
            

            // 4. Ensure new password ≠ current password
            if (ChangePasswordViewModel.NewPassword == ChangePasswordViewModel.CurrentPassword)
            {
                ModelState.AddModelError("ChangePasswordViewModel.NewPassword", "New password must be different from current password.");
                errorCount++;
            }

            return errorCount == 0;
        }

        public async Task PerformSave()
        {
            

            // Update only the password
            User.Password = PasswordHasher.Hash(ChangePasswordViewModel.NewPassword);

            // Save changes
            await _context.SaveChangesAsync();

            // Optional: add a success message or redirect
            Message = "Password changed successfully!";
        }
    }
}
