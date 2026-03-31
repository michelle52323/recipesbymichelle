using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Recipes_Core.Data;
using Recipes_Core.Models;
using Recipes_Core.Services;

namespace Recipes_Core.Pages.FlavorLink
{
    public class ManageModel : BasePageModel
    {
        public ManageModel(AppDbContext context, ThemeService themeService) : base(context, themeService)
        {
        }

        public async Task<IActionResult> OnGetAsync()
        {

            await LoadThemeAsync();
            
            return Page();

        }
    }
}
