using Microsoft.Identity.Client;
using Recipes_Core.Models.Entities.Recipe;

namespace Recipes_Core.Models.ViewModels.Recipe
{
    public class ViewRecipeViewModel
    {
        public string RecipeName { get; set; }

        public string RecipeDescription { get; set; }

        public bool ShowAbbreviations { get; set; }

        public List<IngredientViewModel> IngredientViewModel { get; set; }

        public List<StepViewModel> StepViewModel { get; set; }

        public List<Unit> ValidUnits { get; set; }
    }
}
