using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Recipes_Core.Data;
using Recipes_Core.Helpers;
using Recipes_Core.Models;
using Recipes_Core.Models.Entities;
using Recipes_Core.Models.Entities.Recipe;
using Recipes_Core.Models.ViewModels;
using Recipes_Core.Models.ViewModels.Recipe;
using Recipes_Core.Services;

namespace Recipes_Core.Pages.Recipe
{
    public class MyRecipesModel : BasePageModel
    {

        public MyRecipesModel(AppDbContext context, ThemeService themeService)
        : base(context, themeService)
        {
        }

        [BindProperty]
        public List<MyRecipesViewModel> MyRecipesViewModel { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var redirect = AuthHelper.RedirectIfUnauthenticated(HttpContext);
            if (redirect != null) return redirect;

            await LoadThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            await GetRecipes();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string action, string jsAction, int? recipeId)
        {

            var resolvedAction = action ?? jsAction;

            switch (resolvedAction?.ToLowerInvariant())
            {
                case "delete":
                    await DeleteRecipe(recipeId);
                    break;
                case "sort":
                    await UpdateSortOrder();
                    break;
                    // Add more cases as needed
            }


            await LoadThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            await GetRecipes();

            TempData["Message"] = Message;

            return RedirectToPage("/Recipe/MyRecipes");
        }

        public async Task GetRecipes()
        {

            int userId = int.TryParse(
                User?.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value,
                out var parsedId
            ) ? parsedId : 0;

            var recipeList = await _context.Recipes
                    .Include(r => r.UserRecipe)
                    .Where(r=> r.UserRecipe.UserId == userId && r.IsActive)
                    .OrderBy(r => r.SortOrder)
                    .ToListAsync();

            MyRecipesViewModel = recipeList.Select(r => new MyRecipesViewModel
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                ShowAbbreviations = r.ShowAbbreviations,
                IsActive = r.IsActive,
                SortOrder = r.SortOrder,
                // Map other fields as needed
            }).ToList();
        }

        public async Task UpdateSortOrder()
        {
            try
            {
                // Get all IDs from the incoming list
                var idsToUpdate = MyRecipesViewModel.Select(r => r.Id).ToList();

                // Fetch all matching recipes from the database in one query
                var recipesInDb = await _context.Recipes
                    .Where(r => idsToUpdate.Contains(r.Id))
                    .ToListAsync();

                // Update SortOrder using LINQ join
                foreach (var dbRecipe in recipesInDb)
                {
                    var updated = MyRecipesViewModel.FirstOrDefault(vm => vm.Id == dbRecipe.Id);
                    if (updated != null)
                    {
                        dbRecipe.SortOrder = updated.SortOrder;
                    }
                }

                await _context.SaveChangesAsync();

                Message = "Recipes successfully re-ordered!";
            }
            catch (Exception ex){
                Message = Message = "Error occurred during sorting"; ;

            }

            
            
        }

        public async Task DeleteRecipe(int? recipeId)
        {
            try
            {
                var recipe = _context.Recipes.FirstOrDefault(r => r.Id == recipeId && r.IsActive);

                if (recipe != null)
                {
                    recipe.IsActive = false; // Or recipe.IsActive = 0 if it's an int
                    _context.SaveChanges();
                }

                Message = "Recipe successfully deleted!";
            }
            catch (Exception ex)
            {
                Message = "Error occurred during deletion";
            }
            
            
            
        }

    }
}
