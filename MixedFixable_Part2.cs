using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Second partial of MixedFixable — more fixable calls
internal partial class MixedFixable
{
    // Fixable
    public static bool F(string input) => new Regex("fff").IsMatch(input);

    // Fixable
    public static bool G(string input) => Regex.IsMatch(input, "ggg");

    // NOT fixable — Regex.Escape is not a fixable method
    public static string H(string input) => Regex.Escape(input);
}
