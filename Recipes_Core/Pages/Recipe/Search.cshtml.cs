using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Recipes_Core.Data;
using Recipes_Core.Helpers;
using Recipes_Core.Models;
using Recipes_Core.Models.Entities;
using Recipes_Core.Models.ViewModels.Recipe;
using Recipes_Core.Services;
using Microsoft.AspNetCore.WebUtilities;

namespace Recipes_Core.Pages.Recipe
{
    public class SearchModel : BasePageModel
    {
        public SearchModel(AppDbContext context, ThemeService themeService) : base(context, themeService)
        {
        }

        [BindProperty]
        public SearchViewModel SearchViewModel { get; set ; }

        [BindProperty(SupportsGet = true)]
        public string? SearchPhrase { get; set; }


        public async Task<IActionResult> OnGetAsync()
        {
            var redirect = AuthHelper.RedirectIfUnauthenticated(HttpContext);
            if (redirect != null) return redirect;

            await LoadThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";

            SearchViewModel = new SearchViewModel
            {
                RecipeResults = new List<Models.Entities.Recipe.Recipe>(),
                SearchAttempted = false
            };

            
            if (Request.Query.ContainsKey("searchPhrase"))
            {
                if (!String.IsNullOrWhiteSpace(SearchPhrase))
                {
                    SearchViewModel.SearchPhrase = UrlHelper.FromUrlFriendly(SearchPhrase);
                    ModelState.Remove(nameof(SearchViewModel.SearchPhrase));
                    await SearchRecipes();
                }
                else {
                    await SearchRecipes();
                }
            }

                return Page();
        }

        public async Task<IActionResult> OnPostAsync(string action, string jsAction)
        {

            var resolvedAction = action ?? jsAction;

            switch (resolvedAction?.ToLowerInvariant())
            {
                case "search":
                    if (String.IsNullOrWhiteSpace(SearchViewModel.SearchPhrase))
                    {
                        var url = QueryHelpers.AddQueryString("/Recipe/Search", new Dictionary<string, string?>
                        {
                            ["searchPhrase"] = UrlHelper.ToUrlFriendly(SearchViewModel.SearchPhrase ?? "")
                        });
                        return Redirect(url);
                    }
                    else
                        return RedirectToPage("/Recipe/Search", new { searchPhrase = UrlHelper.ToUrlFriendly(SearchViewModel.SearchPhrase) });

                    break;
                    // Add more cases as needed
            }


            await LoadThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";


            TempData["Message"] = Message;

            return Page();
        }

        public async Task SearchRecipes()
        {
            SearchViewModel.SearchAttempted = true;

            int userId = int.TryParse(
                User?.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value,
                out var parsedId
            ) ? parsedId : 0;

            var recipeList = await _context.Recipes
            .Include(r => r.UserRecipe)
                    .Where(r => r.UserRecipe.UserId != userId && r.IsActive && r.RecipeVisibility == Enums.RecipeVisibility.AllUsers)
                    .OrderBy(r => r.SortOrder)
                    .ToListAsync();

            if (recipeList != null)
                FilterBySearchPhrase(recipeList);
        }

        public void FilterBySearchPhrase(List<Recipes_Core.Models.Entities.Recipe.Recipe> recipeList)
        {            

            //empty search phrase returns entire list
            if (string.IsNullOrWhiteSpace(SearchViewModel.SearchPhrase))
                SearchViewModel.RecipeResults = recipeList;
            else
            {
                var normalizedTerm = NormalizeWord(SearchViewModel.SearchPhrase);

                //Search by exact match or recipe name contains search phrase
                var recipeList2 = recipeList
                    .Where(r => r.Name.Contains(SearchViewModel.SearchPhrase, StringComparison.OrdinalIgnoreCase) ||
                                NormalizeWord(r.Name).Contains(normalizedTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (recipeList2 != null)
                    SearchViewModel.RecipeResults = recipeList2;
            }

                

        }

        string NormalizeWord(string word)
        {
            word = word.ToLower();

            var fragileWords = new HashSet<string> { "pies", "fries", "cookies" };

            List<string> tokens = word.Split(' ').ToList();

            var normalizedWord = string.Empty;

            foreach (var token in tokens) {
                var (isFragile, newToken) = NormalizeFragileWord(token);

                if (!isFragile)
                {
                    if (token.EndsWith("ies") && token.Length > 3)
                        newToken = token.Substring(0, token.Length - 3) + "y";

                    else if (token.EndsWith("ied") && token.Length > 4)
                        newToken = token.Substring(0, token.Length - 3) + "y";

                    else if (token.EndsWith("es") && token.Length > 2)
                        newToken = token.Substring(0, token.Length - 2);

                    else if (token.EndsWith("ed") && token.Length > 2)
                        newToken = token.Substring(0, token.Length - 2);

                    else if (token.EndsWith("s") && token.Length > 1)
                        newToken = token.Substring(0, token.Length - 1);
                }

                normalizedWord += newToken + " ";
            }

            return normalizedWord.Trim();
        }

        (bool isFragile, string normalized) NormalizeFragileWord(string token)
        {
            var fragileMap = new Dictionary<string, string>
            {
                { "cookies", "cookie" },
                { "fries", "fries" },
                { "pies", "pie" },
                { "veggies", "veggie" },
                { "smoothies", "smoothie" },
                { "goodies", "goodie" },
                { "pickles", "pickle" },
                { "noodles", "noodle" },
                { "sauces", "sauce" },
                { "spices", "spice" },
                { "cakes", "cake" }

            };

            return fragileMap.ContainsKey(token)
                ? (true, fragileMap[token])
                : (false, token);
        }
    }
}
