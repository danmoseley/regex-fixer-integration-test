using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Non-partial class with multiple Regex calls in one file
internal partial class ServiceB
{
    public static bool Validate(string input)
    {
        return new Regex(@"^[A-Z][a-z]+$").IsMatch(input);
    }

    public static string Replace(string input)
    {
        return new Regex(@"[^\w]").Replace(input, "_");
    }

    public static bool IsUrl(string input)
    {
        return new Regex(@"^https?://[\w./%-]+$").IsMatch(input);
    }

    public static string[] Tokenize(string input)
    {
        return new Regex(@"\W+").Split(input);
    }
}
