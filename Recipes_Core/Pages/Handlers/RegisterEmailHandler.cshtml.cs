using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Recipes_Core.Data;
using System.Text.Json;

namespace Recipes_Core.Pages.Handlers
{
    public class RegisterEmailHandlerModel : PageModel
    {
        private readonly AppDbContext _context;

        public RegisterEmailHandlerModel(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            using var reader = new StreamReader(Request.Body);
            var body = await reader.ReadToEndAsync();

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var payload = JsonSerializer.Deserialize<EmailPayload>(body, options);

            if (payload == null || string.IsNullOrWhiteSpace(payload.Email))
            {
                return BadRequest(new { error = "Invalid or missing email" });
            }

            var normalizedEmail = payload.Email.ToLowerInvariant();
            bool available = !await _context.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail);

            return new JsonResult(new { available });
        }

        public class EmailPayload
        {
            public string Email { get; set; }
        }
    }
}