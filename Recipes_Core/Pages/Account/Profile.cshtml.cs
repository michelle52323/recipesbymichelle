using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Recipes_Core.Data;
using Microsoft.EntityFrameworkCore;
using Recipes_Core.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Recipes_Core.Models;
using Recipes_Core.Models.Entities;
using Recipes_Core.Helpers;
using Recipes_Core.Models.ViewModels.Account;
using Recipes_Core.Models.ViewModels;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;



namespace Recipes_Core.Pages.Account
{
    public class ProfileModel : BasePageModel
    {

        public ProfileModel(AppDbContext context, ThemeService themeService)
        : base(context, themeService)
        {
        }


        [BindProperty]
        public ProfileViewModel ProfileViewModel { get; set; }


        public int SelectedGenderId { get; set; }
        public List<Gender> Genders { get; set; }
        public async Task<IActionResult> OnGetAsync()
        {


            var redirect = AuthHelper.RedirectIfUnauthenticated(HttpContext);
            if (redirect != null) return redirect;

            await LoadThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            await GetGenders();

            await PopulateViewModel();

            ProfileViewModel.EmailIsValid = true;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string action)
        {

            var redirect = AuthHelper.RedirectIfUnauthenticated(HttpContext);
            if (redirect != null) return redirect;

            
            if (!ModelState.IsValid || !ProfileViewModel.EmailIsValid)
            {

                await LoadThemeAsync();

                preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

                await GetGenders();

                await PopulateViewModel();

                return Page();
            }

            if (action == "Save")
            {
                await PerformSave();
            }
            else if (action == "SaveContinue")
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

            await GetGenders();

            await PopulateViewModel();

            ProfileViewModel.EmailIsValid = true;

            TempData["Message"] = Message;

            return RedirectToPage("/Account/Profile");
        }

        private async Task GetGenders()
        {
            Genders = await _context.Genders.ToListAsync();
        }

        private async Task PopulateViewModel()
        {
            int userId = int.Parse(User.FindFirst("UserId").Value);

            var model = await _context.Users
                .Where(u => u.Id == userId)
                .Select(u => new ProfileViewModel
                {
                    FirstName = u.FirstName,
                    MiddleName = u.MiddleName,
                    LastName = u.LastName,
                    Email = u.Email,
                    OriginalEmail = u.Email,
                    Pronouns = u.Pronouns,
                    GenderId = u.GenderId
                })
                .FirstOrDefaultAsync();

            ProfileViewModel = model;
        }

        private async Task PerformSave()
        {
            
            string userIdValue = User.FindFirst("UserId")?.Value;

            if (!userIdValue.IsNullOrEmpty())
            {
                try
                {
                    int userId = int.Parse(userIdValue);
                    //var user = await _context.Users.FindAsync(userId);
                    var user = await _context.Users
                    .Include(u => u.UserType)
                    .Include(u => u.Gender)
                    .FirstOrDefaultAsync(u => u.Id == userId);


                    if (user != null)
                    {
                        user.FirstName = ProfileViewModel.FirstName?.Trim();
                        user.MiddleName = ProfileViewModel.MiddleName?.Trim();
                        user.LastName = ProfileViewModel.LastName?.Trim();
                        user.Email = ProfileViewModel.Email?.Trim();
                        user.Pronouns = ProfileViewModel.Pronouns?.Trim();
                        user.GenderId = ProfileViewModel.GenderId;

                        await _context.SaveChangesAsync();

                        var authService = HttpContext.RequestServices.GetRequiredService<AuthService>();
                        await authService.SignInUserAsync(user);

                        ModelState.Clear();

                        Message = "User profile updated successfully!";
                    }
                    else
                    {
                        Message = "User not found";
                    }
                }
                catch (Exception ex)
                {
                    Message = "Error updating user profile";
                }
 
            }
            
        }
    }
}
