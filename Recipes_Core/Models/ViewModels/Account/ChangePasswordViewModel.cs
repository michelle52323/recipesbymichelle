using System.ComponentModel.DataAnnotations;

namespace Recipes_Core.Models.ViewModels.Account
{
    public class ChangePasswordViewModel : PasswordUpdateViewModel
    {

        [Required(ErrorMessage = "Please enter your current password")]
        [Display(Name = "Current Password")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; }
    }
}
