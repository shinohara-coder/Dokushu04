global using static System.Console;
using System.Text.RegularExpressions;

namespace Pro02
{
    internal class PassBasic
    {
        static async Task Main(string[] args)
        {
            //var str = "サポートサイトはhttps://wings.msn.to/です。";
            //var rgx = new Regex(@"http(s)?://([\w-]+\.)+[\w-]+(/[a-z_0-9-./?%&=]*)?", RegexOptions.IgnoreCase);
            //WriteLine(rgx.Replace(str, "<a href='$0'>$0</a> '$1' '$2' '$3'"));

            //var str = "メールアドレスはwings@example.comです。";
            //var rgx = new Regex(@"([a-z0-9.!#$%&'*+/=?^_{|}~-]+)@([a-z0-9-]+(\.[a-z0-9-]+)*)");

            //WriteLine(rgx.Replace(str, m => m.Value.ToUpper()));

            var str = "にわに3わうらにわに51わにわとりがいる";
            var rgx = new Regex(@"\d{1,}わ");
            var result = rgx.Split(str);
            //foreach(var s in result)
            //{
            //    WriteLine(s);
            //}
            WriteLine(string.Join("、", result));
        }
    }
}
