using System;
using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Mix of fixable and non-fixable Regex calls
internal partial class MixedFixable
{
    // Fixable
    public static bool A(string input) => new Regex("aaa").IsMatch(input);

    // NOT fixable — has timeout
    public static bool B(string input) => new Regex("bbb", RegexOptions.None, TimeSpan.FromSeconds(1)).IsMatch(input);

    // Fixable
    public static bool C(string input) => new Regex("ccc").IsMatch(input);

    // NOT fixable — non-constant pattern
    public static bool D(string input, string pattern) => new Regex(pattern).IsMatch(input);

    // Fixable
    public static bool E(string input) => Regex.IsMatch(input, "eee");
}
