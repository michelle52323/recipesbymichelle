using Microsoft.EntityFrameworkCore;
using Recipes_Core.Data;
using Recipes_Core.Helpers;
using Recipes_Core.Models.Entities;

namespace Recipes_Core.Services
{
    public class ThemeService
    {

        private readonly IHttpContextAccessor _httpContextAccessor;

        private readonly AppDbContext _context;

        public ThemeService(AppDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<ThemeVariableColor>> GetThemeColorsAsync(int themeId)
        {
            List<ThemeVariableColor> themeColors = await _context.ThemeVariablesColors
                .Where(tvc => tvc.ThemeId == themeId)
                .Include(tvc => tvc.ThemeVariable)
                .ToListAsync();

            return themeColors;
        }

        public int setThemeId()
        {
            var themeClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("ThemeId")?.Value;
            return Convert.ToInt32(themeClaim ?? new DefaultData().DefaultThemeId.ToString());
        }
    }
}
