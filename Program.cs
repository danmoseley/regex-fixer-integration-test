// Entry point — just call into the partial classes to prove it compiles.
using regex_fixer_integration_test;

Console.WriteLine(ServiceA.Check("hello"));
Console.WriteLine(ServiceA.Extract("world"));
Console.WriteLine(ServiceA.Split("a,b,c"));
Console.WriteLine(ServiceB.Validate("test@email.com"));
Console.WriteLine(ServiceB.Replace("foo bar"));
Console.WriteLine(Utilities.IsDigits("12345"));
Console.WriteLine(Utilities.IsAlpha("abcde"));
Console.WriteLine(Outer.RunOuter("test"));
Console.WriteLine(Outer.Inner.RunInner("test"));
