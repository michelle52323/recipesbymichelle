using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.IO;

namespace Recipes_Core.Pages
{
    public class DetectDeviceModel : PageModel
    {
        public void OnGet()
        {
            //using (var writer = new StreamWriter("log.txt", append: true))
            //{
            //    writer.WriteLine($"[{DateTime.Now}] DetectDevice OnGet triggered");
            //}
        }

        public async Task<IActionResult> OnPostAsync()
        {

            //using (var writer = new StreamWriter("log.txt", append: true))
            //{
            //    writer.WriteLine($"[{DateTime.Now}] DetectDevice OnPostAsync triggered");
            //}

            var layout = Request.Form["preferredLayout"];
            var returnUrl = Request.Query["returnUrl"].ToString();

            if (string.IsNullOrEmpty(layout))
            {
                layout = "public"; // fallback if input is missing
            }

            Response.Cookies.Append("preferredLayout", layout, new CookieOptions
            {
                IsEssential = true,
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                SameSite = SameSiteMode.Lax,
                Secure = false, // set to true if using HTTPS
                HttpOnly = true
            });

            await Response.Body.FlushAsync();
            await Task.Delay(100); // give browser time to commit cookie

            //using (var writer = new System.IO.StreamWriter("log.txt", append: true))
            //{
            //    writer.WriteLine($"[{DateTime.Now}] Redirecting to DetectDevicePart2");
            //}
            //return RedirectToPage("/DetectDevicePart2");

            return Page();
            //return Redirect(string.IsNullOrEmpty(returnUrl) ? "/" : returnUrl);
        }
    }
}
