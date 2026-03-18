using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Second partial using Regex static methods
internal partial class StaticMethodUser
{
    public static string[] SplitStatic(string input)
    {
        return MyRegex2.Split(input);
    }

    public static int CountStatic(string input)
    {
        return MyRegex3.Matches(input).Count;
    }

    [GeneratedRegex(@"[,;]")]
    private static partial Regex MyRegex2 { get; }

    [GeneratedRegex(@"\w+")]
    private static partial Regex MyRegex3 { get; }
}
