using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Recipes_Core.Models.ViewModels.Account
{
    public class ProfileViewModel
    {

        
        [Required(ErrorMessage = "Please enter a first name")]
        [Display(Name ="First Name")]
        public string FirstName { get; set; }      

        [Display(Name = "Middle Name")]
        public string? MiddleName { get; set; }

        [Display(Name = "Last Name")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Please enter an email address")]
        public string Email { get; set; }

        public string OriginalEmail { get; set; }

        public bool EmailIsValid { get; set; }

        public string? Pronouns { get; set; }

        [Display(Name = "Gender")]
        public int? GenderId { get; set; }
    }

}
