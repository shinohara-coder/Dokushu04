global using static System.Console;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace Pro12
{
    internal class LambdaMember
    {
        static void Main(string[] args)
        {
            var str = "電話番号は、084-000-0000です。";
            var rgx = new Regex(@"(?<area>\d{2,4})-(?<city>\d{2,4})-(?<local>\d{4})");
            var match = rgx.Match(str);
            if (match.Success)
            {
                var gp = match.Groups;
                WriteLine($"市外：{gp["area"].Value}\n市内：{gp["city"].Value}\n加入者：{gp["local"].Value}");
            }
        }
    }
}

