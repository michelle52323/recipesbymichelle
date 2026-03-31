using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Recipes_Core.Data;
using Microsoft.EntityFrameworkCore;
using Recipes_Core.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Recipes_Core.Models.ViewModels;
using Recipes_Core.Models.Entities;
using Recipes_Core.Helpers;
using Recipes_Core.Models;
using Recipes_Core.Security;
using System.Net;

namespace Recipes_Core.Pages
{
    public class SignInModel : BasePageModel
    {

        private readonly AuthService _authService;

        private readonly LoginAttemptAnalyzerService _loginAttemptAnalyzerService;
        public SignInModel(AppDbContext context, ThemeService themeService, AuthService authService, LoginAttemptAnalyzerService loginAttemptAnalyzerService)
        : base(context, themeService)
        {
            _authService = authService;
            _loginAttemptAnalyzerService = loginAttemptAnalyzerService;
        }

        [BindProperty]
        public LoginUserModel LoginUserModel { get; set; }

        public string? ClientIpAddress { get; private set; }

        public async Task OnGetAsync()
        {
            await LoadPublicThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ClientIpAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

            var allowByUsername = await _loginAttemptAnalyzerService.CheckLoginAttemptsByUsernameAsync(LoginUserModel.Username);
            var allowByIp = await _loginAttemptAnalyzerService.CheckLoginAttemptsByIpAsync(ClientIpAddress);

            if (allowByUsername.Status == LoginAttemptStatus.Success && allowByIp.Status == LoginAttemptStatus.Success)
            {
                if (!ModelState.IsValid)
                {
                    await LoadPublicThemeAsync();
                    return Page();
                }

                var user = await _context.Users
                .Include(u => u.Gender)
                .Include(u => u.UserType)
                .FirstOrDefaultAsync(u => u.Username.ToLower() == LoginUserModel.Username.Trim().ToLower());



                if (user != null)
                {
                    bool isAuthenticated = false;

                    if (user.IsLegacyPassword && user.LegacyPassword != null)
                    {
                        // Verify legacy password (plaintext or legacy hash)
                        if (user.LegacyPassword == LoginUserModel.Password)
                        {
                            // Upgrade to bcrypt
                            user.Password = PasswordHasher.Hash(LoginUserModel.Password);
                            user.LegacyPassword = null;
                            user.IsLegacyPassword = false;

                            _context.Update(user);
                            await _context.SaveChangesAsync();

                            isAuthenticated = true;
                        }
                    }
                    else
                    {
                        // Verify bcrypt password
                        isAuthenticated = PasswordHasher.Verify(LoginUserModel.Password, user.Password);
                    }

                    if (!isAuthenticated)
                    {
                        user = null;
                    }
                }


                if (user != null)
                {

                    await InsertLoginAttempt(user.Id, LoginUserModel.Username, user.Email, true);

                    Message = "Sign-in successful";

                    await _authService.SignInUserAsync(user);
                    CookieHelper.SetOrReplaceCookie(Request, Response, "themeCookie", user.ThemeId.ToString());

                    //If measurement system is not set, redirect to measurement system page
                    //else, redirect to dashboard
                    if (!user.HasSelectedMeasurementSystem)
                        return RedirectToPage("/Account/MeasurementSystem");
                    else
                        return RedirectToPage("/Dashboard");
                }
                else
                {
                    await InsertLoginAttempt(null, LoginUserModel.Username, null, false);

                    Message = "Invalid Username or Password";
                }
            }
            else
            {
                if (allowByUsername.Status == LoginAttemptStatus.Blocked)
                {
                    Message = allowByUsername.Message;
                }
                else
                {
                    Message = allowByIp.Message;
                }
            }



                await (LoadPublicThemeAsync());

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            return Page();


        }

        public async Task InsertLoginAttempt(int? userId, string username, string? email, bool wasSuccessful)
        {
            try
            {
                
                string? failureReason = wasSuccessful? null : "Invalid username or password";
                ClientIpAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

                var attempt = new LoginAttempt
                    {
                        UserId = userId,
                        UserName = username.ToLower(),
                        Email = email,
                        IPAddress = ClientIpAddress,
                        Timestamp = DateTime.UtcNow,
                        WasSuccessful = wasSuccessful,
                        FailureReason = failureReason
                    };

                    _context.LoginAttempts.Add(attempt);
                    await _context.SaveChangesAsync();
                
            }
            catch (Exception ex)
            {
            }
        }

        public int setThemeId()
        {
            var themeIdStr = Request.Cookies["UserTheme"];
            int themeId = Convert.ToInt16(themeIdStr ?? new DefaultData().DefaultThemeId.ToString());
            return themeId;
        }

    }
}
