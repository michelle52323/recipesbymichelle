using Recipes_Core.Models.Entities.Recipe;
namespace Recipes_Core.Models.ViewModels.Recipe
{
    public class SearchViewModel
    {

        public string SearchPhrase { get; set; }

        public bool SearchAttempted { get; set; }

        public List<Recipes_Core.Models.Entities.Recipe.Recipe> RecipeResults { get; set; }
    }
}
