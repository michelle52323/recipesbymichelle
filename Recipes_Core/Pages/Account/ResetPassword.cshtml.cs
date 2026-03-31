using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Recipes_Core.Data;
using Recipes_Core.Models;
using Recipes_Core.Services;
using Recipes_Core.Models.ViewModels.Account;
using Recipes_Core.Helpers;
using Recipes_Core.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Recipes_Core.Security;

namespace Recipes_Core.Pages.Account
{
    public class ResetPasswordModel : BasePageModel
    {
        public ResetPasswordModel(AppDbContext context, ThemeService themeService) : base(context, themeService)
        {
        }

        [BindProperty(SupportsGet = true)]
        public string? Token { get; set; }

        [BindProperty]
        public ResetPasswordViewModel ResetPasswordViewModel { get; set; }

        private User User { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {

            ResetPasswordViewModel = new ResetPasswordViewModel();

            var redirect = ValidateQueryString();
            if (redirect is RedirectToPageResult) return redirect;



            await LoadPublicThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string action)
        {

            var redirect = ValidateQueryString();
            if (redirect is RedirectToPageResult) return redirect;

            //var isValid = await ValidatePassword();

            if (!ModelState.IsValid)
            {

                await LoadPublicThemeAsync();

                preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

                return Page();
            }

            if (action == "SaveContinue")
            {
                await PerformSave();

                await UpdatePasswordRequest();

                TempData["Message"] = Message;

                return RedirectToPage("/SignIn");
            }
            else if (action == "Cancel")
            {
                return RedirectToPage("/SignIn");
            }

            await LoadPublicThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";


            TempData["Message"] = Message;

            return RedirectToPage("/Account/ChangePassword");
        }

        public IActionResult ValidateQueryString() // token = Guid from ?token=###
        {
            bool isValid = QueryStringHelper.ValidateGuid(Token);
            var redirect = QueryStringHelper.RedirectInvalidQueryStringSignIn(isValid);
            if (redirect != null) return redirect;

            var forgotPasswordRequest = _context.ForgotPasswordRequests
            .FirstOrDefault(r => r.Token == Guid.Parse(Token) && !r.Updated && r.ExpiresAt > DateTime.UtcNow);

            if (forgotPasswordRequest == null)
            {
                redirect = QueryStringHelper.RedirectInvalidQueryStringSignIn(false);
                if (redirect != null) return redirect;
            }
            else
            {
                ResetPasswordViewModel.ForgotPasswordRequest = forgotPasswordRequest;

                var user = _context.Users
                    .FirstOrDefault(u => u.Id == ResetPasswordViewModel.ForgotPasswordRequest.UserId);

                ResetPasswordViewModel.User = user;
            }

            //redirect = QueryStringHelper.RedirectInvalidQueryStringSignIn(recipe != null);
            //if (redirect != null) return redirect;

            return Page();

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

            

            return errorCount == 0;
        }

        public async Task PerformSave()
        {
            User = ResetPasswordViewModel.User;

            // Update only the password
            User.Password = PasswordHasher.Hash(ResetPasswordViewModel.NewPassword);
            User.IsLegacyPassword = false;
            User.LegacyPassword = null;

            // Optionally: hash it here if needed
            // User.Password = HashPassword(NewPassword.Value);

            // Save changes
            await _context.SaveChangesAsync();

            // Optional: add a success message or redirect
            Message = "Password changed successfully!";
        }

        public async Task UpdatePasswordRequest()
        {
            var forgotPasswordRequest = ResetPasswordViewModel.ForgotPasswordRequest;

            if (forgotPasswordRequest != null)
            {
                forgotPasswordRequest.Updated = true;
                await _context.SaveChangesAsync();
            }
        }
    }
}
