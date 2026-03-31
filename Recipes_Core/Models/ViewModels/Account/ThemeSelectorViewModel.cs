using System.ComponentModel.DataAnnotations;

namespace Recipes_Core.Models.ViewModels.Account
{
    public class ThemeSelectorViewModel
    {

        //OriginalThemeId is the themeID from the User authentication cookie
        public int OriginalThemeId { get; set; }
        
        [Display(Name = "Select a Theme")]
        public int ThemeId { get; set; }

    }
}
