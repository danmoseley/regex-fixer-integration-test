using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Second partial of Outer, with more calls in both outer and inner
internal partial class Outer
{
    public static string CleanOuter(string input)
    {
        return new Regex(@"\s+").Replace(input, "-");
    }

    internal partial class Inner
    {
        public static string CleanInner(string input)
        {
            return new Regex(@"[^a-z]").Replace(input, "");
        }
    }
}
