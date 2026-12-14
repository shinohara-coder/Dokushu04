global using static System.Console;
using System.Text;
using System.Text.RegularExpressions;

namespace Pro12
{
    internal class LockBasicBad
    {
        static void Main(string[] args)
        {
            var str = "<p>サポートサイト<a href='https://www.wings.msn.to/'>https://www.wings.msn.to/</a></p>";
            //var rgx = new Regex(@"<a href='(.+?)'>\1</a>");
            var rgx = new Regex(@"<a href='(?<url>.+?)'>\k<url></a>");

            var match = rgx.Match(str);
            if (match.Success)
            {
                WriteLine(match.Value);
            }
        }
    }
}

