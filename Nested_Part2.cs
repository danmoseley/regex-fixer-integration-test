using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Second partial of Outer, with more calls in both outer and inner
internal partial class Outer
{
    public static string CleanOuter(string input)
    {
        return MyRegex1.Replace(input, "-");
    }

    internal partial class Inner
    {
        public static string CleanInner(string input)
        {
            return MyRegex1.Replace(input, "");
        }

        [GeneratedRegex(@"[^a-z]")]
        private static partial Regex MyRegex1 { get; }
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex MyRegex1 { get; }
}
