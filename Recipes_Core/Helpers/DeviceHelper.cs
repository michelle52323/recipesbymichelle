namespace Recipes_Core.Helpers
{
    public static class DeviceHelper
    {
        public static string GetDeviceType(HttpRequest request)
        {
            var userAgent = request.Headers["User-Agent"].ToString();

            //if (string.IsNullOrWhiteSpace(userAgent))
            //{
            //    return "Android"; // Fallback assumption
            //}

            if (userAgent.Contains("iPhone", StringComparison.OrdinalIgnoreCase))
            {
                return "iPhone";
            }

            if (userAgent.Contains("iPad", StringComparison.OrdinalIgnoreCase))
            {
                return "iPad";
            }

            if (userAgent.Contains("Android", StringComparison.OrdinalIgnoreCase))
            {
                return "Android";
            }

            return "Desktop";
        }
    }
}
