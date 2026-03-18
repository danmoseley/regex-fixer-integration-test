using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Partial class spread across 3 files, each with Regex calls
internal partial class ServiceA
{
    public static bool Check(string input)
    {
        return MyRegex.IsMatch(input);
    }

    public static string Extract(string input)
    {
        return MyRegex1.Match(input).Value;
    }

    [GeneratedRegex("^[a-z]+$")]
    private static partial Regex MyRegex { get; }

    [GeneratedRegex(@"\d+")]
    private static partial Regex MyRegex1 { get; }
}
