using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Non-partial class with multiple Regex calls in one file
internal partial class ServiceB
{
    public static bool Validate(string input)
    {
        return MyRegex.IsMatch(input);
    }

    public static string Replace(string input)
    {
        return MyRegex1.Replace(input, "_");
    }

    public static bool IsUrl(string input)
    {
        return MyRegex2.IsMatch(input);
    }

    public static string[] Tokenize(string input)
    {
        return MyRegex3.Split(input);
    }

    [GeneratedRegex(@"^https?://[\w./%-]+$")]
    private static partial Regex MyRegex2 { get; }

    [GeneratedRegex(@"^[A-Z][a-z]+$")]
    private static partial Regex MyRegex { get; }

    [GeneratedRegex(@"[^\w]")]
    private static partial Regex MyRegex1 { get; }

    [GeneratedRegex(@"\W+")]
    private static partial Regex MyRegex3 { get; }
}
