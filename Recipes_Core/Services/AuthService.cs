using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Recipes_Core.Models.Entities;
using System.Security.Claims;

namespace Recipes_Core.Services
{
    public class AuthService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task SignInUserAsync(User user)
        {
            if (user != null)
            {
                // Build claims
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim("UserId", user.Id.ToString()),
                    new Claim("ThemeId", user.ThemeId.ToString()),
                    new Claim("FirstName", user.FirstName.ToString()),
                    new Claim("MeasurementSystem", user.MeasurementSystem.ToString()),
                    new Claim(ClaimTypes.Role, user.UserType.Description ?? "User")
                };

                if (user.Gender != null)
                {
                    claims.Add(new Claim(ClaimTypes.Gender, user.Gender.Description));
                }

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await _httpContextAccessor.HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            }
        }
    }
}
