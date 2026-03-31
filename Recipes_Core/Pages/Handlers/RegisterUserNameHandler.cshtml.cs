using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Recipes_Core.Data;
using System.Text.Json;

namespace Recipes_Core.Pages.Handlers
{
    public class RegisterUserNameHandlerModel : PageModel
    {
        private readonly AppDbContext _context;

        public RegisterUserNameHandlerModel(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            using var reader = new StreamReader(Request.Body);
            var body = await reader.ReadToEndAsync();

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var payload = JsonSerializer.Deserialize<UserNamePayload>(body, options);

            if (payload == null || string.IsNullOrWhiteSpace(payload.UserName))
            {
                return BadRequest(new { error = "Invalid or missing username" });
            }

            var normalizedUserName = payload.UserName.ToLowerInvariant();
            bool available = !await _context.Users.AnyAsync(u => u.Username.ToLower() == normalizedUserName);

            return new JsonResult(new { available });
        }

        public class UserNamePayload
        {
            public string UserName { get; set; }
        }
    }
}