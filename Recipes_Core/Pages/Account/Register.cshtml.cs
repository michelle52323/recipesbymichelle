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



namespace Recipes_Core.Pages.Account
{
    public class RegisterModel : BasePageModel
    {

        public RegisterModel(AppDbContext context, ThemeService themeService)
        : base(context, themeService)
        {
        }


        [BindProperty]
        public RegisterViewModel RegisterViewModel { get; set; }


        public int SelectedGenderId { get; set; }
        public List<Gender> Genders { get; set; }
        public async Task<IActionResult> OnGetAsync()
        {
            RegisterViewModel = new RegisterViewModel();

            await LoadPublicThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            //await GetGenders();

            //await PopulateViewModel();

            RegisterViewModel.EmailIsValid = true;

            RegisterViewModel.UserNameIsValid = true;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string action)
        {

            if (!ModelState.IsValid || !RegisterViewModel.EmailIsValid || !RegisterViewModel.UserNameIsValid)
            {

                await LoadPublicThemeAsync();

                preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

                //await GetGenders();

                //await PopulateViewModel();

                return Page();
            }

            if (action == "Save")
            {
                await PerformSave();

                TempData["Message"] = Message;

                return RedirectToPage("/Signin");
            }

            await LoadPublicThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            //await GetGenders();

            //await PopulateViewModel();

            RegisterViewModel.EmailIsValid = true;

            RegisterViewModel.UserNameIsValid = true;

            TempData["Message"] = Message;

            return RedirectToPage("/Account/Register");
        }

        private async Task GetGenders()
        {
            Genders = await _context.Genders.ToListAsync();
        }

        private async Task PopulateViewModel()
        {
            

            //var model = await _context.Users
            //    .Where(u => u.Id == userId)
            //    .Select(u => new RegisterViewModel
            //    {
            //        FirstName = u.FirstName,
            //        MiddleName = u.MiddleName,
            //        LastName = u.LastName,
            //        Email = u.Email,
            //        GenderId = u.GenderId
            //    })
            //    .FirstOrDefaultAsync();

            //RegisterViewModel = model;


        }

        private async Task PerformSave()
        {

            try
            {
                var newUser = new User
                {
                    Username = RegisterViewModel.UserName.Trim(),
                    Password = PasswordHasher.Hash(RegisterViewModel.Password), // Securely hashed
                    FirstName = RegisterViewModel.FirstName?.Trim(),
                    //MiddleName = RegisterViewModel.MiddleName?.Trim(),
                    //LastName = RegisterViewModel.LastName?.Trim(),
                    Email = RegisterViewModel.Email?.Trim(),
                    //MeasurementSystem = RegisterViewModel.MeasurementSystem ?? MeasurementSystem.Imperial,
                    MeasurementSystem = MeasurementSystem.Imperial,
                    HasSelectedMeasurementSystem = false,
                    //GenderId = Convert.ToInt32(RegisterViewModel.GenderId),
                    UserTypeId = 4,
                    ThemeId = 1,
                    IsLegacyPassword = false,
                    LegacyPassword = null
                };

                _context.Users.Add(newUser);

                await _context.SaveChangesAsync();

                ModelState.Clear();

                Message = "Registration successful! You may now sign in.";
            }
            catch (Exception ex)
            {
                Message = "Error in registration";
            }

        }
    }
}
