using System.Text.RegularExpressions;

namespace BlogNest.Helpers
{
    public static class HtmlHelper
    {
        public static string RemoveHtmlTags(string input)
        {
            return Regex.Replace(input, "<.*?>|&.*?;", string.Empty); // This removes any HTML tags.
        }
    }
}
