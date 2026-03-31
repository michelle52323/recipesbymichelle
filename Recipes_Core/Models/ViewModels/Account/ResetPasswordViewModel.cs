using System.ComponentModel.DataAnnotations;
using Recipes_Core.Models.Entities;

namespace Recipes_Core.Models.ViewModels.Account
{
    public class ResetPasswordViewModel : PasswordUpdateViewModel
    {

        public Guid Token {  get; set; }

        public ForgotPasswordRequest? ForgotPasswordRequest { get; set; }

        public User? User { get; set; }
    }
}
