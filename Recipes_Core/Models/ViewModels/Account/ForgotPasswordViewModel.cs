using System.ComponentModel.DataAnnotations;

namespace Recipes_Core.Models.ViewModels.Account
{
    public class ForgotPasswordViewModel
    {

        [Required(ErrorMessage = "Please enter an email")]
        public string Email { get; set; }

    }
}
