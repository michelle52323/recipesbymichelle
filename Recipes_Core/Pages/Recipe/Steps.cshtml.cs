using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Recipes_Core.Data;
using Recipes_Core.Helpers;
using Recipes_Core.Models;
using Recipes_Core.Models.Entities;
using Recipes_Core.Models.Entities.Recipe;
using Recipes_Core.Models.ViewModels.Recipe;
using Recipes_Core.Services;

namespace Recipes_Core.Pages.Recipe
{

    public class StepGridViewModel
    {
        public List<StepViewModel> StepViewModel { get; set; } = new();
        public StepViewModel NewStepViewModel { get; set; } = new();
        public List<Unit> ValidUnits { get; set; }

        public string RecipeName { get; set; }

    }

    public class StepsModel : BasePageModel
    {

        public StepsModel(AppDbContext context, ThemeService themeService)
        : base(context, themeService)
        {
        }

        [BindProperty(SupportsGet = true)]
        public string? Id { get; set; }


        [BindProperty]
        public StepGridViewModel StepGridViewModel { get; set; }

        //public List<FractionDecimal> FractionDecimalLookupTable { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var redirect = AuthHelper.RedirectIfUnauthenticated(HttpContext);
            if (redirect != null) return redirect;

            redirect = ValidateQueryString();
            if (redirect is RedirectToPageResult) return redirect;

            await LoadThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            await GetSteps();

            await GetRecipeName();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string action, string jsAction, int? stepId, int? rowId)
        {

            var resolvedAction = action ?? jsAction;

            switch (resolvedAction?.ToLowerInvariant())
            {
                case "add":
                    await AddStep();
                    break;
                case "update":
                    await UpdateStep(stepId, rowId);
                    break;
                case "delete":
                    await DeleteStep(stepId);
                    break;
                case "sort":
                    await UpdateSortOrder();
                    break;
                    // Add more cases as needed
            }


            await LoadThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            ModelState.Clear();

            await GetSteps();

            await GetRecipeName();

            TempData["Message"] = Message;

            return RedirectToPage("/Recipe/Steps", new { id = Id });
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

        public async Task GetSteps()
        {

            int RecipeId = Convert.ToInt32(Id);

            var recipeList = await _context.Steps
                    .Include(s => s.RecipeStep)
                    .Where(s => s.RecipeStep.RecipeId == RecipeId && s.IsActive)
                    .OrderBy(s => s.SortOrder)
                    .ToListAsync();

            StepGridViewModel = new StepGridViewModel();

            StepGridViewModel.StepViewModel = recipeList.Select(s => new StepViewModel
            {
                Id = s.Id,
                Description = s.Description,
                SortOrder = Convert.ToInt32(s.SortOrder)
                // Map other fields as needed
            }).ToList();

            StepGridViewModel.ValidUnits = await _context.Units.ToListAsync();
        }

        public async Task UpdateSortOrder()
        {
            try
            {
                // Get all IDs from the incoming list
                var idsToUpdate = StepGridViewModel.StepViewModel.Select(s => s.Id).ToList();

                // Fetch all matching recipes from the database in one query
                var stepsInDb = await _context.Steps
                    .Where(s => idsToUpdate.Contains(s.Id))
                    .ToListAsync();

                // Update SortOrder using LINQ join
                foreach (var dbStep in stepsInDb)
                {
                    var updated = StepGridViewModel.StepViewModel.FirstOrDefault(vm => vm.Id == dbStep.Id);
                    if (updated != null)
                    {
                        dbStep.SortOrder = updated.SortOrder;
                    }
                }

                await _context.SaveChangesAsync();

                Message = "Steps successfully re-ordered!";
            }
            catch (Exception ex)
            {
                Message = Message = "Error occurred during sorting"; ;

            }



        }

        public async Task DeleteStep(int? stepId)
        {
            try
            {
                var step = _context.Steps.FirstOrDefault(s => s.Id == stepId && s.IsActive);

                if (step != null)
                {
                    step.IsActive = false; // Or recipe.IsActive = 0 if it's an int
                    _context.SaveChanges();
                }

                Message = "Step successfully deleted!";
            }
            catch (Exception ex)
            {
                Message = "Error occurred during deletion";
            }



        }

        public async Task AddStep()
        {

            try
            {

                // Get max sort order for this user
                int maxSortOrder = await GetMaxSortOrder();

                // Create new RecipeStep first
                var newRecipeStep = new RecipeStep
                {
                    RecipeId = Convert.ToInt32(Id),
                    // StepId will be set automatically once Step is saved
                };


                // Create new Step entity
                var newStep = new Step
                {

                    Description = StepGridViewModel.NewStepViewModel.Description?.Trim(),
                    SortOrder = maxSortOrder + 1,
                    IsActive = true,
                    RecipeStep = newRecipeStep

                };


                // Add Step (EF will cascade and insert RecipeStep)
                _context.Steps.Add(newStep);
                await _context.SaveChangesAsync();

                TempData["LastAction"] = "add";
                TempData["LastUpdatedRowId"] = "";
                TempData["LastUpdatedItemId"] = "";

                Message = "Step successfully added!";
            }
            catch (Exception ex)
            {
                Message = "Error adding step";
            }


        }

        public async Task UpdateStep(int? stepId, int? rowId)
        {
            try
            {

                var step = _context.Steps.FirstOrDefault(s => s.Id == stepId && s.IsActive);

                if (step != null && StepGridViewModel.StepViewModel != null)
                {
                    var vm = StepGridViewModel.StepViewModel.FirstOrDefault(s => s.Id == stepId);

                    if (vm != null)
                    {

                        step.Description = vm.Description?.Trim();

                        await _context.SaveChangesAsync();
                    }
                }

                TempData["LastAction"] = "update";
                TempData["LastUpdatedRowId"] = rowId.ToString();
                TempData["LastUpdatedItemId"] = stepId.ToString();

                Message = "Step successfully updated!";
            }
            catch (Exception ex)
            {
                Message = "Error updating step";
            }
        }

        public async Task<int> GetMaxSortOrder()
        {
            var maxSortOrder = _context.Steps
            .Where(s => s.RecipeStep.RecipeId == Convert.ToInt32(Id) && s.IsActive)
            .Max(s => (int?)s.SortOrder) ?? 0;

            return maxSortOrder;
        }

        public async Task GetRecipeName()
        {
            var recipe = await _context.Recipes
                .FirstOrDefaultAsync(r => r.Id == Convert.ToInt32(Id));

            StepGridViewModel.RecipeName = recipe.Name;
        }
    }
}
