using System.ComponentModel.DataAnnotations;

namespace Recipes_Core.Models.ViewModels.Recipe
{
    public class StepViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a description")]
        public string Description { get; set; }

        public int SortOrder { get; set; }
    }
}
