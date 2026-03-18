using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Second partial using Regex static methods
internal partial class StaticMethodUser
{
    public static string[] SplitStatic(string input)
    {
        return Regex.Split(input, @"[,;]");
    }

    public static int CountStatic(string input)
    {
        return Regex.Matches(input, @"\w+").Count;
    }
}
