global using static System.Console;
using System.Text.RegularExpressions;

namespace Pro02
{
    internal class PassBasic
    {
        static async Task Main(string[] args)
        {
            var str = "サポートサイトはhttps://wings.msn.to/です。";
            var rgx = new Regex(@"(?<url><http(s)?://([\w-]+\.)+[\w-]+(/[a-z_0-9-./?%&=]*)?)", RegexOptions.IgnoreCase);

            WriteLine(rgx.Replace(str, "<a href='${url}'>${url}</a> '$1' '$2' '$3'"));
        }
    }
}
