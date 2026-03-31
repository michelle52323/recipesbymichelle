using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Recipes_Core.Data;
using Recipes_Core.Helpers;
using Recipes_Core.Models;
using Recipes_Core.Models.Entities.Recipe;
using Recipes_Core.Models.ViewModels.Recipe;
using Recipes_Core.Services;
using Microsoft.AspNetCore.Html;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
using Recipes_Core.Enums;

namespace Recipes_Core.Pages.Recipe
{

    public class StepDisplay
    {
        public string textSegment {  get; set; }

        public IHtmlContent htmlSegment { get; set; }

        public bool isFraction {  get; set; }
    }

    public class ViewModel : BasePageModel
    {
        public ViewModel(AppDbContext context, ThemeService themeService) : base(context, themeService)
        {
        }

        [BindProperty]
        public ViewRecipeViewModel ViewRecipeViewModel { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Id { get; set; }

        [BindProperty]
        public bool IsMyRecipe { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? IsSearch { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchPhrase { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? IsFavorites { get; set; }

        public List<FractionDecimal> FractionDecimalLookupTable { get; set; }



        public async Task<IActionResult> OnGetAsync()
        {
            var redirect = AuthHelper.RedirectIfUnauthenticated(HttpContext);
            if (redirect != null) return redirect;

            redirect = ValidateQueryString();
            if (redirect is RedirectToPageResult) return redirect;

            await LoadThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            ViewRecipeViewModel = new ViewRecipeViewModel();

            await GetRecipeInfo();

            await GetIngredients();

            await GetSteps();

            return Page();
        }

        public IActionResult ValidateQueryString() // id = recipeId from ?id=###
        {
            bool isValid = QueryStringHelper.ValidateInt(Id);
            var redirect = QueryStringHelper.RedirectInvalidQueryString(isValid);
            if (redirect != null) return redirect;

            int userId = int.Parse(User.FindFirst("UserId").Value);

            int recipeId = Convert.ToInt32(Id);

            var recipe = _context.Recipes
                .Include(r => r.UserRecipe)
                .Where(r => r.Id == recipeId && r.IsActive &&
                (r.UserRecipe.UserId == userId || r.RecipeVisibility == RecipeVisibility.AllUsers))
                .FirstOrDefault();

            redirect = QueryStringHelper.RedirectInvalidQueryString(recipe != null);
            if (redirect != null) return redirect;

            if (recipe.UserRecipe.UserId == userId)
                IsMyRecipe = true;
            else
                IsMyRecipe = false;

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


            ViewRecipeViewModel.IngredientViewModel = recipeList.Select(i => new IngredientViewModel
            {
                Id = i.Id,
                Quantity = i.Quantity != null ? FractionHelper.ConvertDbValueToStringBySystem(i.Quantity.Value, FractionDecimalLookupTable, measurementSystem) : null,
                Unit = i.Unit,
                Description = i.Description,
                Instructions = i.Instructions,
                SortOrder = Convert.ToInt32(i.SortOrder)
                // Map other fields as needed
            }).ToList();

            ViewRecipeViewModel.ValidUnits = await _context.Units.ToListAsync();

        }

        public async Task GetSteps()
        {

            int RecipeId = Convert.ToInt32(Id);

            var recipeList = await _context.Steps
                    .Include(s => s.RecipeStep)
                    .Where(s => s.RecipeStep.RecipeId == RecipeId && s.IsActive)
                    .OrderBy(s => s.SortOrder)
                    .ToListAsync();


            ViewRecipeViewModel.StepViewModel = recipeList.Select(s => new StepViewModel
            {
                Id = s.Id,
                Description = s.Description,
                SortOrder = Convert.ToInt32(s.SortOrder)
                // Map other fields as needed
            }).ToList();

            //ViewRecipeViewModel.ValidUnits = await _context.Units.ToListAsync();
        }

        public async Task GetRecipeInfo()
        {


            int RecipeId = Convert.ToInt32(Id);

            var recipe = await _context.Recipes
                .FirstOrDefaultAsync(r => r.Id == RecipeId);

            ViewRecipeViewModel.RecipeName = recipe.Name;
            ViewRecipeViewModel.RecipeDescription = recipe.Description;
            ViewRecipeViewModel.ShowAbbreviations = recipe.ShowAbbreviations;

        }

        public IHtmlContent BuildIngredientDisplayString(string quantity, string? unit, string? description, bool showAbbreviations, bool isMobile)
        {
            var builder = new HtmlContentBuilder();

            MeasurementSystem? measurementSystem = AuthClaimHelper.GetMeasurementSystem(User);

            // Handle quantity
            if (!string.IsNullOrWhiteSpace(quantity))
            {
                
                if (measurementSystem == MeasurementSystem.Imperial)
                {
                    var renderedQuantity = FractionHelper.RenderMixedNumberDisplay(quantity, isMobile, Request);
                    MixedNumber mixedNumber = FractionHelper.ConvertStringToMixedNumber(quantity);

                    builder.AppendHtml(renderedQuantity);
                    builder.AppendHtml(isMobile && mixedNumber.Fraction.Numerator > 0 ? " &nbsp;" : " ");
                }
                else if (measurementSystem == MeasurementSystem.Metric)
                {
                    builder.AppendHtml(quantity);
                    builder.AppendHtml(" ");
                }
                
            }


            // Handle unit
            if (!string.IsNullOrWhiteSpace(unit))
            {
                var matchedUnit = ViewRecipeViewModel.ValidUnits
                    .FirstOrDefault(u =>
                        string.Equals(u.Description, unit, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(u.Plural, unit, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(u.Abbreviation, unit, StringComparison.OrdinalIgnoreCase));

                float qtyFloat = FractionHelper.ConvertStringToDbValueBySystem(quantity, FractionDecimalLookupTable, measurementSystem);

                var unitDisplay = matchedUnit != null
                ? (showAbbreviations && !string.IsNullOrWhiteSpace(matchedUnit.Abbreviation)
                    ? matchedUnit.Abbreviation
                    : (qtyFloat > 1
                        ? matchedUnit.Plural
                        : matchedUnit.Description))
                : unit;

                builder.AppendHtml($"{unitDisplay} ");
            }

            // Handle description
            if (!string.IsNullOrWhiteSpace(description))
            {
                builder.AppendHtml(description.Trim());
            }

            return builder;
        }


        public IHtmlContent BuildStepDisplayString(string? description, bool isMobile)
        {
            var builder = new HtmlContentBuilder();
            var segments = new List<StepDisplay>();

            if (string.IsNullOrWhiteSpace(description))
                return builder;

            var pattern = @"\b\d+\s*/\s*\d+\b";
            var matches = Regex.Matches(description, pattern);

            int lastIndex = 0;
            foreach (Match match in matches)
            {
                // Text before the fraction
                if (match.Index > lastIndex)
                {
                    var before = description.Substring(lastIndex, match.Index - lastIndex);
                    var words = before.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var word in words)
                    {
                        segments.Add(new StepDisplay { textSegment = word, isFraction = false });
                    }
                }

                // The fraction itself
                segments.Add(new StepDisplay { textSegment = match.Value.Trim(), isFraction = true });

                lastIndex = match.Index + match.Length;
            }

            // Remaining text after last match
            if (lastIndex < description.Length)
            {
                var after = description.Substring(lastIndex);
                var words = after.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var word in words)
                {
                    segments.Add(new StepDisplay { textSegment = word, isFraction = false });
                }
            }

            foreach (StepDisplay s in segments)
            {
                if (s.isFraction)
                    s.htmlSegment = FractionHelper.RenderMixedNumberDisplay(Regex.Replace(s.textSegment, @"\s*", ""), isMobile, Request);
                else
                    s.htmlSegment = new HtmlString(s.textSegment);
            }
            
            foreach (StepDisplay s in segments)
            {
                builder.AppendHtml(s.htmlSegment);

                if (s.isFraction)
                    builder.AppendHtml(isMobile ? new HtmlString(" &nbsp;") : new HtmlString(" "));
                else
                    builder.AppendHtml(" ");

            }

            return builder;
        }
    }
}
