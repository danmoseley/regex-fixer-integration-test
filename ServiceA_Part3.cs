using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Third partial declaration of ServiceA — more regex calls
internal partial class ServiceA
{
    public static bool IsEmail(string input)
    {
        return new Regex(@"^[\w.+-]+@[\w-]+\.[\w.]+$").IsMatch(input);
    }

    public static int CountWords(string input)
    {
        return new Regex(@"\b\w+\b").Matches(input).Count;
    }

    public static string RemoveHtml(string input)
    {
        return new Regex(@"<[^>]+>").Replace(input, "");
    }
}
