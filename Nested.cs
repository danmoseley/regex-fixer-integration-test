using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Nested type scenario — inner and outer both have Regex calls
internal partial class Outer
{
    public static bool RunOuter(string input)
    {
        return MyRegex.IsMatch(input);
    }

    internal partial class Inner
    {
        public static bool RunInner(string input)
        {
            return MyRegex.IsMatch(input);
        }

        [GeneratedRegex(@"^inner\d+$")]
        private static partial Regex MyRegex { get; }
    }

    [GeneratedRegex(@"^outer\d+$")]
    private static partial Regex MyRegex { get; }
}
