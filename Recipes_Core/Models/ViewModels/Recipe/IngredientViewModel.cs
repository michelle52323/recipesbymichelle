using System.ComponentModel.DataAnnotations;

namespace Recipes_Core.Models.ViewModels.Recipe
{
    public class IngredientViewModel
    {
        public int Id { get; set; }

        public string Quantity { get; set; }

        public string Unit {  get; set; }

        [Required(ErrorMessage = "Please enter a description")]
        public string Description { get; set; }

        public string Instructions { get; set; }

        public int SortOrder { get; set; }

    }
}
