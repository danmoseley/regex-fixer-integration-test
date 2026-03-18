using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Second partial of MixedFixable — more fixable calls
internal partial class MixedFixable
{
    // Fixable
    public static bool F(string input) => MyRegex3.IsMatch(input);

    // Fixable
    public static bool G(string input) => MyRegex4.IsMatch(input);

    // NOT fixable — Regex.Escape is not a fixable method
    public static string H(string input) => Regex.Escape(input);

    [GeneratedRegex("fff")]
    private static partial Regex MyRegex3 { get; }

    [GeneratedRegex("ggg")]
    private static partial Regex MyRegex4 { get; }
}
