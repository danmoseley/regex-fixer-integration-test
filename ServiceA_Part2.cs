using System.Text.RegularExpressions;

namespace regex_fixer_integration_test;

// Second partial declaration of ServiceA
internal partial class ServiceA
{
    public static string[] Split(string input)
    {
        return new Regex("[,;]+").Split(input);
    }

    public static string Normalize(string input)
    {
        return new Regex(@"\s+").Replace(input, " ");
    }
}
