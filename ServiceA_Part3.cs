using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Third partial declaration of ServiceA — more regex calls
internal partial class ServiceA
{
    public static bool IsEmail(string input)
    {
        return MyRegex4.IsMatch(input);
    }

    public static int CountWords(string input)
    {
        return MyRegex5.Matches(input).Count;
    }

    public static string RemoveHtml(string input)
    {
        return MyRegex6.Replace(input, "");
    }

    [GeneratedRegex(@"<[^>]+>")]
    private static partial Regex MyRegex6 { get; }

    [GeneratedRegex(@"^[\w.+-]+@[\w-]+\.[\w.]+$")]
    private static partial Regex MyRegex4 { get; }

    [GeneratedRegex(@"\b\w+\b")]
    private static partial Regex MyRegex5 { get; }
}
