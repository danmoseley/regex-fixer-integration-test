using System;
using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Mix of fixable and non-fixable Regex calls
internal partial class MixedFixable
{
    // Fixable
    public static bool A(string input) => MyRegex.IsMatch(input);

    // NOT fixable — has timeout
    public static bool B(string input) => new Regex("bbb", RegexOptions.None, TimeSpan.FromSeconds(1)).IsMatch(input);

    // Fixable
    public static bool C(string input) => MyRegex1.IsMatch(input);

    // NOT fixable — non-constant pattern
    public static bool D(string input, string pattern) => new Regex(pattern).IsMatch(input);

    // Fixable
    public static bool E(string input) => MyRegex2.IsMatch(input);

    [GeneratedRegex("ccc")]
    private static partial Regex MyRegex1 { get; }

    [GeneratedRegex("aaa")]
    private static partial Regex MyRegex { get; }

    [GeneratedRegex("eee")]
    private static partial Regex MyRegex2 { get; }
}
