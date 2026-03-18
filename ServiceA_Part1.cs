using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Partial class spread across 3 files, each with Regex calls
internal partial class ServiceA
{
    public static bool Check(string input)
    {
        return new Regex("^[a-z]+$").IsMatch(input);
    }

    public static string Extract(string input)
    {
        return new Regex(@"\d+").Match(input).Value;
    }
}
