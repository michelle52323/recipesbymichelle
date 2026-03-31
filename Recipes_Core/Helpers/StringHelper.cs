using Microsoft.AspNetCore.Html;
using System.IO;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Encodings.Web;

namespace Recipes_Core.Helpers
{
    public class StringHelper
    {
        public static string? SafeTrim(string? input)
        {
            return input?.Trim();
        }

        public static string TruncateWithElipses(string input, int maxChars)
        {
            string truncatedTitle = input.Length > maxChars
            ? input.Substring(0, maxChars) + "…"
            : input;

            return truncatedTitle;
        }

        public static string RenderHtmlContent(IHtmlContent content)
        {
            using var writer = new StringWriter();
            content.WriteTo(writer, HtmlEncoder.Default);
            return writer.ToString();
        }

    }
}
