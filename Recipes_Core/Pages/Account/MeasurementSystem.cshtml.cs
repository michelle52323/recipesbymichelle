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
using Recipes_Core.Models.Entities.Recipe;
using Recipes_Core.Security;
using Recipes_Core.Enums;
using System.ComponentModel.DataAnnotations;



namespace Recipes_Core.Pages.Account
{
    public class MeasurementSystemModel : BasePageModel
    {

        public MeasurementSystemModel(AppDbContext context, ThemeService themeService)
        : base(context, themeService)
        {
        }

        [BindProperty]
        [Required(ErrorMessage = "Please select a measurement system")]
        [Display(Name = "Measurement System")]
        public MeasurementSystem? SelectMeasurementSystem { get; set; }


        public int SelectedGenderId { get; set; }
        public List<Gender> Genders { get; set; }
        public async Task<IActionResult> OnGetAsync()
        {

            var redirect = AuthHelper.RedirectIfUnauthenticated(HttpContext);
            if (redirect != null) return redirect;


            await LoadPublicThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string action)
        {

            if (!ModelState.IsValid)
            {

                await LoadPublicThemeAsync();

                preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";


                return Page();
            }

            if (action == "Save")
            {
                await PerformSave();

                TempData["Message"] = Message;

                return RedirectToPage("/Dashboard");
            }

            await LoadPublicThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            TempData["Message"] = Message;

            return RedirectToPage("/Dashboard");
        }


        private async Task PerformSave()
        {

            try
            {
                int userId = int.Parse(User.FindFirst("UserId").Value);
                //var user = await _context.Users.FindAsync(userId);
                var user = await _context.Users
                    .Include(u => u.UserType)
                    .Include(u => u.Gender)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user != null)
                {
                    user.HasSelectedMeasurementSystem = true;
                    user.MeasurementSystem = SelectMeasurementSystem ?? MeasurementSystem.Imperial;

                    await _context.SaveChangesAsync();

                    var authService = HttpContext.RequestServices.GetRequiredService<AuthService>();
                    await authService.SignInUserAsync(user);

                    ModelState.Clear();

                    Message = "Measurement system set successfully!";
                }
                else
                {
                    Message = "User not found";
                }

            }
            catch (Exception ex)
            {
                Message = "Error in setting measurement system";
            }

        }

    }
}
