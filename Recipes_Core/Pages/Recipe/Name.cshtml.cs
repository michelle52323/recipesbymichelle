using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Recipes_Core.Data;
using Recipes_Core.Helpers;
using Recipes_Core.Models;
using Recipes_Core.Models.Entities;
using Recipes_Core.Models.Entities.Recipe;
using Recipes_Core.Models.ViewModels.Account;
using Recipes_Core.Models.ViewModels.Recipe;
using Recipes_Core.Services;

namespace Recipes_Core.Pages.Recipe
{
    public class NameModel : BasePageModel
    {
        public NameModel(AppDbContext context, ThemeService themeService) : base(context, themeService)
        {
        }

        [BindProperty]
        public AddEditRecipeViewModel AddEditRecipeViewModel { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Id { get; set; }

        [BindProperty]
        public bool IsAddMode { get; set; }

        [BindProperty]
        public int NewRecipeId {  get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var redirect = AuthHelper.RedirectIfUnauthenticated(HttpContext);
            if (redirect != null) return redirect;

            redirect = ValidateQueryString();
            if (redirect is RedirectToPageResult) return redirect;

            await LoadThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            if (IsAddMode)
            {
                AddEditRecipeViewModel = new AddEditRecipeViewModel();
                AddEditRecipeViewModel.ShowAbbreviations = true;
                AddEditRecipeViewModel.RecipeVisibility = Enums.RecipeVisibility.MeOnly;
            }
            else
            {
                await PopulateViewModel();
            }


            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string action)
        {

            var redirect = AuthHelper.RedirectIfUnauthenticated(HttpContext);
            if (redirect != null) return redirect;


            if (!ModelState.IsValid)
            {
                await LoadThemeAsync();

                preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

                return Page();
            }

            if (action == "Save")
            {
                await PerformSave();

                TempData["Message"] = Message;

                return RedirectToPage("/Recipe/Name", new { id = IsAddMode ? NewRecipeId : Convert.ToInt32(Id) });

            }
            else if (action == "SaveContinue")
            {
                await PerformSave();

                TempData["Message"] = Message;

                return RedirectToPage("/Recipe/Ingredients", new { id = IsAddMode ? NewRecipeId : Convert.ToInt32(Id) });
                
            }
            else if (action == "Cancel")
            {
                return RedirectToPage("/Dashboard");
            }

            await LoadThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            await PopulateViewModel();

            return Page();


        }


        public IActionResult ValidateQueryString() // id = recipeId from ?id=###
        {
            bool isEmpty = !QueryStringHelper.ValidateExists(Id);

            if (isEmpty)
            {
                IsAddMode = true;
                return Page();
            }

            IsAddMode = false;

            bool isValid = QueryStringHelper.ValidateInt(Id);
            var redirect = QueryStringHelper.RedirectInvalidQueryString(isValid);
            if (redirect != null) return redirect;

            int userId = int.Parse(User.FindFirst("UserId").Value);

            int recipeId = Convert.ToInt32(Id);

            var recipe = _context.Recipes
                .Where(r => r.Id == recipeId && r.IsActive && r.UserRecipe.UserId == userId)
                .FirstOrDefault();

            redirect = QueryStringHelper.RedirectInvalidQueryString(recipe != null);
            if (redirect != null) return redirect;

            return Page();

        }

        public async Task PopulateViewModel()
        {


            int RecipeId = Convert.ToInt32(Id);

            var recipe = await _context.Recipes
                .FirstOrDefaultAsync(r => r.Id == RecipeId);

            AddEditRecipeViewModel = new AddEditRecipeViewModel
            {
                Name = recipe.Name,
                Description = recipe.Description,
                ShowAbbreviations = recipe.ShowAbbreviations,
                RecipeVisibility = recipe.RecipeVisibility
            };

        }

        private async Task PerformSave()
        {

            string userIdValue = User.FindFirst("UserId")?.Value;

            if (!userIdValue.IsNullOrEmpty())
            {
                if (IsAddMode)
                    await AddRecipe(Convert.ToInt32(userIdValue));
                else
                    await UpdateRecipe();
            }
        }

        private async Task AddRecipe(int userId)
        {
            // Get max sort order for this user
            int maxSortOrder = await GetMaxSortOrder(userId);

            // Create new UserRecipe first
            var newUserRecipe = new UserRecipe
            {
                UserId = userId,
                // RecipeId will be set automatically once Recipe is saved
            };

            var newRecipe = new Models.Entities.Recipe.Recipe
            {
                Name = AddEditRecipeViewModel.Name.Trim(),
                Description = AddEditRecipeViewModel.Description?.Trim(),
                ShowAbbreviations= AddEditRecipeViewModel.ShowAbbreviations,
                RecipeVisibility = AddEditRecipeViewModel.RecipeVisibility,
                IsActive = true,
                SortOrder = maxSortOrder+1,
                UserRecipe = newUserRecipe
            };

            // Add Recipe (EF will cascade and insert RecipeIngredient)
            _context.Recipes.Add(newRecipe);
            await _context.SaveChangesAsync();

            NewRecipeId = newRecipe.Id;

            Message = "Recipe successfully added!";
        }

        private async Task UpdateRecipe()
        {
            var recipe = _context.Recipes.FirstOrDefault(r => r.Id == Convert.ToInt32(Id) && r.IsActive);

            if (recipe != null && AddEditRecipeViewModel != null)
            {
                recipe.Name = AddEditRecipeViewModel.Name.Trim();
                recipe.Description = AddEditRecipeViewModel.Description?.Trim();
                recipe.ShowAbbreviations = AddEditRecipeViewModel.ShowAbbreviations;
                recipe.RecipeVisibility = AddEditRecipeViewModel.RecipeVisibility;

                await _context.SaveChangesAsync();
                
            }

            Message = "Recipe successfully updated!";
        }

        public async Task<int> GetMaxSortOrder(int userId)
        {
            var maxSortOrder = _context.Recipes
            .Where(r => r.UserRecipe.UserId == userId && r.IsActive)
            .Max(r => (int?)r.SortOrder) ?? 0;

            return maxSortOrder;
        }
    }
}
