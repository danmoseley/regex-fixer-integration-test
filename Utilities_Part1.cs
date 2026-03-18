using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Partial struct — tests struct support
internal partial struct Utilities
{
    public static bool IsDigits(string input)
    {
        return new Regex(@"^\d+$").IsMatch(input);
    }

    public static bool IsAlpha(string input)
    {
        return new Regex(@"^[a-zA-Z]+$").IsMatch(input);
    }
}
