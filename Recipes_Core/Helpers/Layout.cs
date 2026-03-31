namespace Recipes_Core.Helpers
{
    public class Layout
    {

        public static string HexToRgba(string hex, double alpha)
        {
            if (hex.StartsWith("#")) hex = hex.Substring(1);

            int r = Convert.ToInt32(hex.Substring(0, 2), 16);
            int g = Convert.ToInt32(hex.Substring(2, 2), 16);
            int b = Convert.ToInt32(hex.Substring(4, 2), 16);

            return $"rgba({r}, {g}, {b}, {alpha})";
        }
    }
}
