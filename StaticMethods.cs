using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Uses Regex static methods instead of constructors
internal partial class StaticMethodUser
{
    public static bool CheckStatic1(string input)
    {
        return MyRegex.IsMatch(input);
    }

    public static string ReplaceStatic(string input)
    {
        return MyRegex1.Replace(input, "#");
    }

    [GeneratedRegex(@"^yes|no$")]
    private static partial Regex MyRegex { get; }

    [GeneratedRegex(@"\d")]
    private static partial Regex MyRegex1 { get; }
}
