using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Partial struct — tests struct support
internal partial struct Utilities
{
    public static bool IsDigits(string input)
    {
        return MyRegex.IsMatch(input);
    }

    public static bool IsAlpha(string input)
    {
        return MyRegex1.IsMatch(input);
    }

    [GeneratedRegex(@"^\d+$")]
    private static partial Regex MyRegex { get; }

    [GeneratedRegex(@"^[a-zA-Z]+$")]
    private static partial Regex MyRegex1 { get; }
}
