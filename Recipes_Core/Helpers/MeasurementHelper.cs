using Microsoft.AspNetCore.Html;
using Recipes_Core.Models.Entities.Recipe;
using Recipes_Core.Models.ViewModels.Recipe;

namespace Recipes_Core.Helpers
{
    public class MeasurementHelper
    {
        public static IHtmlContent BuildUnitDisplayString(string quantity, string? unit, List<Unit> ValidUnits)
        {
            var builder = new HtmlContentBuilder();

            if (!string.IsNullOrWhiteSpace(unit))
            {
                var matchedUnit = ValidUnits
                    .FirstOrDefault(u =>
                        string.Equals(u.Description, unit, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(u.Plural, unit, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(u.Abbreviation, unit, StringComparison.OrdinalIgnoreCase));

                var unitDisplay = matchedUnit != null && !string.IsNullOrWhiteSpace(matchedUnit.Abbreviation)
                    ? matchedUnit.Abbreviation
                    : unit;

                builder.AppendHtml($"{unitDisplay}");
            }

            return builder;
        }
    }
}
