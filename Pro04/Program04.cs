using System.Diagnostics;
using System.Text.RegularExpressions;
using static System.Console;

namespace SelfCSharp.Chap09.Priority1
{
    internal class Program
    {

        static void Main(string[] args)
        {
            var str = "お問い合わせはhoge@example.comまで";
            var rgx = new Regex(@"(?i)([a-z0-9.!#$%&'*+/=?^_{|}~-]+)@([a-z0-9-]+(\.[a-z0-9-]+)*)");
            WriteLine(rgx.Replace(str, "<a href=\"mailto:$0\">$0</a>"));
        }
    }
}

