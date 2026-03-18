using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Second partial of struct
internal partial struct Utilities
{
    public static bool IsHex(string input)
    {
        return MyRegex2.IsMatch(input);
    }

    public static bool IsGuid(string input)
    {
        return MyRegex3.IsMatch(input);
    }

    [GeneratedRegex(@"^[0-9a-fA-F]+$")]
    private static partial Regex MyRegex2 { get; }

    [GeneratedRegex(@"^[0-9a-fA-F]{8}-([0-9a-fA-F]{4}-){3}[0-9a-fA-F]{12}$")]
    private static partial Regex MyRegex3 { get; }
}
