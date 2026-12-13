using System.Text.RegularExpressions;
using static System.Console;

namespace Pro08
{
    internal class DelegateAnonymous
    {
        static void Main(string[] args)
        {
            var str = "初めまして。\nよろしくお願いします。";
            var rgx = new Regex(@"(?s:^.+)");
            //var rgx = new Regex(@"^.+",RegexOptions.Singleline);
            var result = rgx.Matches(str);

            foreach(Match m in result)
            {
                WriteLine(m.Value);
            }
        }
    }
}
