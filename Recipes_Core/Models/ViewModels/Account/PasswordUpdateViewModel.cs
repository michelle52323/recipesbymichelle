using System.ComponentModel.DataAnnotations;

namespace Recipes_Core.Models.ViewModels.Account
{
    public class PasswordUpdateViewModel
    {

        [Required(ErrorMessage = "Please enter a new password")]
        [Display(Name = "New Password")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Please confirm password")]
        [Compare("NewPassword", ErrorMessage = "Passwords must match.")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

    }
}
