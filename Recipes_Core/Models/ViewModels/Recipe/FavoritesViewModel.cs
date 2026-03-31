namespace Recipes_Core.Models.ViewModels.Recipe
{
    public class FavoritesViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool ShowAbbreviations { get; set; }

        public bool IsMine { get; set; }

        public bool IsActive { get; set; }

        public int SortOrder { get; set; }
    }
}
