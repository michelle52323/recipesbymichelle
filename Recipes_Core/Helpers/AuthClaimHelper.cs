using Recipes_Core.Enums;
using System.Security.Claims;

namespace Recipes_Core.Helpers
{
    public class AuthClaimHelper
    {

        public static MeasurementSystem? GetMeasurementSystem(ClaimsPrincipal user)
        {
            var systemClaim = user.FindFirst("MeasurementSystem")?.Value;

            if (Enum.TryParse(systemClaim, out MeasurementSystem system))
            {
                return system;
            }

            return null; // or fallback to Imperial if you prefer
        }
    }
}
