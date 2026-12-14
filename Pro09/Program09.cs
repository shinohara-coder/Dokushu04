global using static System.Console;
using System.Text.RegularExpressions;

namespace Pro08
{
    internal record Person(string FirstName, string LastName, int Age);

    internal class IteratorBasic
    {
        static void Main(string[] args)
        {
            var str = "仕事用はwings@example.comです。プライベート用はYAMA@example.comです。";
            //var rgx = new Regex(@"([a-z0-9.!#$%&'*+/=?^_{|}~-]+)@([a-z0-9-]+(\.[a-z0-9-]+)*)", RegexOptions.IgnoreCase);
            //var rgx = new Regex(@"(?i)([a-z0-9.!#$%&'*+/=?^_{|}~-]+)@([a-z0-9-]+(\.[a-z0-9-]+)*)");
            //var rgx = new Regex(@"(?i:([a-z0-9.!#$%&'*+/=?^_{|}~-]+))@([a-z0-9-]+(\.[a-z0-9-]+)*)");
            var rgx = new Regex(@"([a-z0-9.!#$%&'*+/=?^_{|}~-]+)@(?-i)([a-z0-9-]+(\.[a-z0-9-]+)*)", RegexOptions.IgnoreCase);

            var result = rgx.Matches(str);
            foreach(Match m in result)
            {
                WriteLine(m.Value);
            }
        }
    }
}

