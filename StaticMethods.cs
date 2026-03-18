using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Uses Regex static methods instead of constructors
internal partial class StaticMethodUser
{
    public static bool CheckStatic1(string input)
    {
        return Regex.IsMatch(input, @"^yes|no$");
    }

    public static string ReplaceStatic(string input)
    {
        return Regex.Replace(input, @"\d", "#");
    }
}
