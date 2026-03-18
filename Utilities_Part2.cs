using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Second partial of struct
internal partial struct Utilities
{
    public static bool IsHex(string input)
    {
        return new Regex(@"^[0-9a-fA-F]+$").IsMatch(input);
    }

    public static bool IsGuid(string input)
    {
        return new Regex(@"^[0-9a-fA-F]{8}-([0-9a-fA-F]{4}-){3}[0-9a-fA-F]{12}$").IsMatch(input);
    }
}
