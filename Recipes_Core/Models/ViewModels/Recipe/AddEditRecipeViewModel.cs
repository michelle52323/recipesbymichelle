using Recipes_Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace Recipes_Core.Models.ViewModels.Recipe
{
    public class AddEditRecipeViewModel
    {

        [Required(ErrorMessage = "Please enter recipe  name")]
        [Display(Name = "Recipe Name")]
        public string Name { get; set; }

        public string? Description { get; set; }

        [Display(Name = "Unit Display")]
        public bool ShowAbbreviations { get; set; }

        [Display(Name="Recipe Visibility")]
        public RecipeVisibility RecipeVisibility { get; set; }
    }
}
