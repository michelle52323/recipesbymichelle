using System.ComponentModel.DataAnnotations;
using Recipes_Core.Enums;

namespace Recipes_Core.Models.ViewModels.Account
{
    public class RegisterViewModel
    {

        [Required(ErrorMessage = "Please enter a user name")]
        [Display(Name = "Username")]
        public string UserName { get; set; }

        public bool UserNameIsValid { get; set; }


        [Required(ErrorMessage = "Please enter a password")]
        [Display(Name = "Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Please confirm password")]
        [Compare("Password", ErrorMessage = "Passwords must match.")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }



        [Required(ErrorMessage = "Please enter a first name")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }


        //[Display(Name = "Middle Name")]
        //public string? MiddleName { get; set; }


        //[Display(Name = "Last Name")]
        //public string? LastName { get; set; }


        [Required(ErrorMessage = "Please enter an email address")]
        public string Email { get; set; }

        public bool EmailIsValid { get; set; }

        
        //[Display(Name = "Measurement System")]
        //public MeasurementSystem? MeasurementSystem { get; set; }


        
        //[Display(Name = "Gender")]
        //public int? GenderId { get; set; }


    }
}
