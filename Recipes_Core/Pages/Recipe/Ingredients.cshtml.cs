using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Recipes_Core.Data;
using Recipes_Core.Enums;
using Recipes_Core.Helpers;
using Recipes_Core.Models;
using Recipes_Core.Models.Entities;
using Recipes_Core.Models.Entities.Recipe;
using Recipes_Core.Models.ViewModels.Recipe;
using Recipes_Core.Services;

namespace Recipes_Core.Pages.Recipe
{

    public class IngredientGridViewModel
    {
        public List<IngredientViewModel> IngredientViewModel { get; set; } = new();
        public IngredientViewModel NewIngredientViewModel { get; set; } = new();
        public List<Unit> ValidUnits { get; set; }

        public string RecipeName { get; set; }

        public bool ShowAbbreviations {  get; set; }

    }

    public class IngredientsModel : BasePageModel
    {

        public IngredientsModel(AppDbContext context, ThemeService themeService)
        : base(context, themeService)
        {
        }

        [BindProperty(SupportsGet = true)]
        public string? Id { get; set; }


        [BindProperty]
        public IngredientGridViewModel IngredientGridViewModel { get; set; }

        public List<FractionDecimal> FractionDecimalLookupTable { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var redirect = AuthHelper.RedirectIfUnauthenticated(HttpContext);
            if (redirect != null) return redirect;

            redirect = ValidateQueryString();
            if (redirect is RedirectToPageResult) return redirect;

            await LoadThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            await GetIngredients();

            await GetRecipeInfo();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string action, string jsAction, int? ingredientId, int? rowId)
        {

            var resolvedAction = action ?? jsAction;

            switch (resolvedAction?.ToLowerInvariant())
            {
                case "add":
                    await AddIngredient();
                    break;
                case "update":
                    await UpdateIngredient(ingredientId, rowId);
                    break;
                case "delete":
                    await DeleteIngredient(ingredientId);
                    break;
                case "sort":
                    await UpdateSortOrder();
                    break;
                    // Add more cases as needed
            }


            await LoadThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            ModelState.Clear();

            await GetIngredients();

            await GetRecipeInfo();

            TempData["Message"] = Message;

            return RedirectToPage("/Recipe/Ingredients", new { id = Id });
        }

        public IActionResult ValidateQueryString() // id = recipeId from ?id=###
        {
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

        public async Task GetIngredients()
        {
            FractionHelperDB fh = new FractionHelperDB(_context);

            FractionDecimalLookupTable = await fh.LoadFractionTableAsync();

            int RecipeId = Convert.ToInt32(Id);

            MeasurementSystem? measurementSystem = AuthClaimHelper.GetMeasurementSystem(User);

            var recipeList = await _context.Ingredients
                    .Include(i => i.RecipeIngredient)
                    .Where(i => i.RecipeIngredient.RecipeId == RecipeId && i.IsActive)
                    .OrderBy(i => i.SortOrder)
                    .ToListAsync();

            IngredientGridViewModel = new IngredientGridViewModel();

            IngredientGridViewModel.IngredientViewModel = recipeList.Select(i => new IngredientViewModel
            {
                Id = i.Id,
                Quantity = i.Quantity != null ?  FractionHelper.ConvertDbValueToStringBySystem(i.Quantity.Value, FractionDecimalLookupTable, measurementSystem) : null,
                Unit = i.Unit,
                Description = i.Description,
                Instructions = i.Instructions,
                SortOrder = Convert.ToInt32(i.SortOrder)
                // Map other fields as needed
            }).ToList();

            IngredientGridViewModel.ValidUnits = await _context.Units
                .Where(u => u.System == (int)measurementSystem || u.System == null)
                .ToListAsync();
                    }

        public async Task UpdateSortOrder()
        {
            try
            {
                // Get all IDs from the incoming list
                var idsToUpdate = IngredientGridViewModel.IngredientViewModel.Select(i => i.Id).ToList();

                // Fetch all matching recipes from the database in one query
                var ingredientsInDb = await _context.Ingredients
                    .Where(i => idsToUpdate.Contains(i.Id))
                    .ToListAsync();

                // Update SortOrder using LINQ join
                foreach (var dbIngredient in ingredientsInDb)
                {
                    var updated = IngredientGridViewModel.IngredientViewModel.FirstOrDefault(vm => vm.Id == dbIngredient.Id);
                    if (updated != null)
                    {
                        dbIngredient.SortOrder = updated.SortOrder;
                    }
                }

                await _context.SaveChangesAsync();

                Message = "Ingredients successfully re-ordered!";
            }
            catch (Exception ex)
            {
                
                Message = "Error occurred during sorting";

            }



        }

        public async Task DeleteIngredient(int? ingredientId)
        {
            try
            {
                var ingredient = _context.Ingredients.FirstOrDefault(i => i.Id == ingredientId && i.IsActive);

                if (ingredient != null)
                {
                    ingredient.IsActive = false; // Or recipe.IsActive = 0 if it's an int
                    _context.SaveChanges();
                }

                Message = "Ingredient successfully deleted!";
            }
            catch (Exception ex)
            {
                Message = "Error occurred during deletion";
            }



        }

        public async Task AddIngredient()
        {

            try
            {
                FractionHelperDB fh = new FractionHelperDB(_context);

                FractionDecimalLookupTable = await fh.LoadFractionTableAsync();

                // Get max sort order for this user
                int maxSortOrder = await GetMaxSortOrder();

                // Create new RecipeIngredient first
                var newRecipeIngredient = new RecipeIngredient
                {
                    RecipeId = Convert.ToInt32(Id),
                    // IngredientId will be set automatically once Ingredient is saved
                };

                var measurementSystem = AuthClaimHelper.GetMeasurementSystem(User);
                float? qtyToInsert = null;
                var qtyString = IngredientGridViewModel.NewIngredientViewModel.Quantity;

                if (string.IsNullOrWhiteSpace(qtyString))
                {
                    qtyToInsert = null;
                }
                else if (measurementSystem == Enums.MeasurementSystem.Imperial)
                {
                    qtyToInsert = FractionHelper.ConvertStringToDbValue(qtyString, FractionDecimalLookupTable);
                }
                else if (measurementSystem == Enums.MeasurementSystem.Metric)
                {
                    qtyToInsert = float.TryParse(qtyString, out var parsedQty) ? parsedQty : null;
                }



                // Create new Ingredient entity
                var newIngredient = new Ingredient
                    {

                        Description = IngredientGridViewModel.NewIngredientViewModel.Description?.Trim(),
                        Quantity = qtyToInsert,
                        Unit = IngredientGridViewModel.NewIngredientViewModel.Unit?.Trim(),
                        Instructions = IngredientGridViewModel.NewIngredientViewModel.Instructions?.Trim(),
                        SortOrder = maxSortOrder + 1,
                        IsActive = true,
                        RecipeIngredient = newRecipeIngredient

                    };


                // Add Ingredient (EF will cascade and insert RecipeIngredient)
                _context.Ingredients.Add(newIngredient);
                await _context.SaveChangesAsync();

                TempData["LastAction"] = "add";
                TempData["LastUpdatedRowId"] = "";
                TempData["LastUpdatedItemId"] = "";

                Message = "Ingredient successfully added!";
            }
            catch (Exception ex)
            {
                Message = "Error adding ingredient";
            }
            

        }

        public async Task UpdateIngredient(int? ingredientId, int? rowId)
        {
            try
            {
                FractionHelperDB fh = new FractionHelperDB(_context);

                FractionDecimalLookupTable = await fh.LoadFractionTableAsync();

                var ingredient = _context.Ingredients.FirstOrDefault(i => i.Id == ingredientId && i.IsActive);

                var measurementSystem = AuthClaimHelper.GetMeasurementSystem(User);

                if (ingredient != null && IngredientGridViewModel.IngredientViewModel != null)
                {
                    var vm = IngredientGridViewModel.IngredientViewModel.FirstOrDefault(i => i.Id == ingredientId);

                    if (vm != null)
                    {
                        float? qtyToInsert = null;
                        var qtyString = vm.Quantity;

                        if (string.IsNullOrWhiteSpace(qtyString))
                        {
                            qtyToInsert = null;
                        }
                        else if (measurementSystem == Enums.MeasurementSystem.Imperial)
                        {
                            qtyToInsert = FractionHelper.ConvertStringToDbValue(qtyString, FractionDecimalLookupTable);
                        }
                        else if (measurementSystem == Enums.MeasurementSystem.Metric)
                        {
                            qtyToInsert = float.TryParse(qtyString, out var parsedQty) ? parsedQty : null;
                        }


                        ingredient.Quantity = qtyToInsert; 
                        ingredient.Unit = vm.Unit?.Trim();
                        ingredient.Description = vm.Description?.Trim();
                        ingredient.Instructions = vm.Instructions?.Trim();

                        await _context.SaveChangesAsync();
                    }
                }

                TempData["LastAction"] = "update";
                TempData["LastUpdatedRowId"] = rowId.ToString();
                TempData["LastUpdatedItemId"] = ingredientId.ToString();

                Message = "Ingredient successfully updated!";
            }
            catch (Exception ex)
            {
                Message = "Error updating ingredient";
            }
        }

        public async Task<int> GetMaxSortOrder()
        {
            var maxSortOrder = _context.Ingredients
            .Where(i => i.RecipeIngredient.RecipeId == Convert.ToInt32(Id) && i.IsActive)
            .Max(i => (int?)i.SortOrder) ?? 0;

            return maxSortOrder;
        }

        public async Task GetRecipeInfo()
        {
            var recipe = await _context.Recipes
                .FirstOrDefaultAsync(r => r.Id == Convert.ToInt32(Id));

            IngredientGridViewModel.RecipeName = recipe.Name;
            IngredientGridViewModel.ShowAbbreviations = recipe.ShowAbbreviations;
        }
    }
}
