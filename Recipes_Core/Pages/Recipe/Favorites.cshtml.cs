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
    public class FavoritesModel : BasePageModel
    {

        public FavoritesModel(AppDbContext context, ThemeService themeService)
        : base(context, themeService)
        {
        }

        [BindProperty]
        public List<FavoritesViewModel> FavoritesViewModel { get; set; }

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

            return RedirectToPage("/Recipe/Favorites");
        }

        public async Task GetRecipes()
        {

            int userId = int.TryParse(
                User?.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value,
                out var parsedId
            ) ? parsedId : 0;


            var recipeList = _context.Favorites
                .Include(f => f.Recipe)
                .Where(f => f.UserId == userId)
                .Select(f => new
                {
                    Recipe = f.Recipe,
                    SortOrder = f.SortOrder,
                    IsMine = f.IsMine
                })
                .OrderBy(f => f.SortOrder)
                .ToList();

            FavoritesViewModel = recipeList.Select(r => new FavoritesViewModel
            {
                Id = r.Recipe.Id,
                Name = r.Recipe.Name,
                Description = r.Recipe.Description,
                ShowAbbreviations = r.Recipe.ShowAbbreviations,
                IsMine = r.IsMine,
                IsActive = r.Recipe.IsActive,
                SortOrder = r.Recipe.SortOrder,
                // Map other fields as needed
            }).ToList();
        }

        public async Task UpdateSortOrder()
        {
            try
            {
                int userId = int.TryParse(
                User?.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value,
                out var parsedId
                ) ? parsedId : 0;

                // Get all IDs from the incoming list
                var idsToUpdate = FavoritesViewModel.Select(f => f.Id).ToList();

                // Fetch all matching recipes from the database in one query
                var recipesInDb = await _context.Favorites
                .Where(f => idsToUpdate.Contains(f.RecipeId) && f.UserId == userId)
                .ToListAsync();

                // Update SortOrder using LINQ join
                foreach (var dbRecipe in recipesInDb)
                {
                    var updated = FavoritesViewModel.FirstOrDefault(vm => vm.Id == dbRecipe.RecipeId);
                    if (updated != null)
                    {
                        dbRecipe.SortOrder = updated.SortOrder;
                    }
                }

                await _context.SaveChangesAsync();

                Message = "Favorite recipes successfully re-ordered!";
            }
            catch (Exception ex)
            {
                Message = Message = "Error occurred during sorting"; ;

            }



        }

        public async Task DeleteRecipe(int? recipeId)
        {
            try
            {

                int userId = int.TryParse(
                User?.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value,
                out var parsedId
                ) ? parsedId : 0;

                var recipe = _context.Favorites.FirstOrDefault(f => f.RecipeId == recipeId && f.UserId == userId);

                if (recipe != null)
                {
                    _context.Favorites.Remove(recipe);

                    _context.SaveChanges();
                }

                Message = "Recipe successfully removed from favorites!";
            }
            catch (Exception ex)
            {
                Message = "Error occurred during deletion";
            }



        }

    }
}
