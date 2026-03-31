using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recipes_Core.Data;
using Recipes_Core.Models;
using Recipes_Core.Models.Entities.Recipe;
using System.Linq;

namespace Recipes_Core.Controllers
{
    public class FavoritesController : Controller
    {
        private readonly AppDbContext _context;

        public FavoritesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("Favorites/Toggle/{id}")]
        public IActionResult Toggle(int id)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
                if (!int.TryParse(userIdClaim, out int userId) || userId <= 0)
                {
                    return Unauthorized();
                }

                // Check if favorite exists (no tracking to avoid EF cache issues)
                var existingFavorite = _context.Favorites
                    .AsNoTracking()
                    .FirstOrDefault(f => f.UserId == userId && f.RecipeId == id);

                if (existingFavorite != null)
                {
                    // Remove using stub entity to avoid concurrency issues
                    _context.Favorites.Remove(new Favorite { Id = existingFavorite.Id });
                }
                else
                {
                    var recipeOwnerId = _context.Recipes
                    .Where(r => r.Id == id)
                    .Select(r => r.UserRecipe.UserId)
                    .FirstOrDefault();

                    bool isOwnRecipe = recipeOwnerId == userId;

                    // Double-check to prevent race condition
                    bool alreadyExists = _context.Favorites
                        .AsNoTracking()
                        .Any(f => f.UserId == userId && f.RecipeId == id);

                    if (!alreadyExists)
                    {
                        int maxSortOrder = _context.Favorites
                            .Where(f => f.UserId == userId)
                            .Select(f => f.SortOrder)
                            .ToList()
                            .DefaultIfEmpty(0)
                            .Max();

                        _context.Favorites.Add(new Favorite
                        {
                            UserId = userId,
                            RecipeId = id,
                            SortOrder = maxSortOrder + 1,
                            IsMine = isOwnRecipe
                        });
                    }
                }

                _context.SaveChanges();

                ViewData["RecipeId"] = id;
                return PartialView("UserControls/_FavoritesToggle");
            }
            catch (DbUpdateException dbEx)
            {
                var inner = dbEx.InnerException?.Message ?? dbEx.Message;
                return Content($"Toggle failed: DB update error → {inner}");
            }
        }
    }
}