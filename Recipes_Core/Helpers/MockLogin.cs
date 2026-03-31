using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Recipes_Core.Data;
using Recipes_Core.Services;


namespace Recipes_Core.Helpers
{
    public class MockLoginMiddleware
    {

        private readonly RequestDelegate _next;

        public MockLoginMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var isAuthenticated = context.User?.Identity?.IsAuthenticated ?? false;
            var cookie = context.Request.Cookies[".AspNetCore.Cookies"];

            if (!isAuthenticated || string.IsNullOrEmpty(cookie))
            {
                var db = context.RequestServices.GetRequiredService<AppDbContext>();
                var authService = context.RequestServices.GetRequiredService<AuthService>();

                var mockUser = await db.Users
                    .Include(u => u.UserType)
                    .Include(u => u.Gender)
                    .FirstOrDefaultAsync(u => u.Username == "localtadmin1" && u.Password == "pass123");

                if (mockUser != null)
                {
                    await authService.SignInUserAsync(mockUser);
                }
            }

            await _next(context);
        }


    }
}
