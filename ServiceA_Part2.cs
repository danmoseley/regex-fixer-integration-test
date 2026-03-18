using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Second partial declaration of ServiceA
internal partial class ServiceA
{
    public static string[] Split(string input)
    {
        return MyRegex2.Split(input);
    }

    public static string Normalize(string input)
    {
        return MyRegex3.Replace(input, " ");
    }

    [GeneratedRegex("[,;]+")]
    private static partial Regex MyRegex2 { get; }

    [GeneratedRegex(@"\s+")]
    private static partial Regex MyRegex3 { get; }
}
