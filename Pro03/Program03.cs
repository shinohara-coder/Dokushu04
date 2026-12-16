using IronPython.Runtime.Operations;
using System.Globalization;
using System.Text.RegularExpressions;
using static System.Console;

namespace Pro03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var str = "住所は〒184-0000 鎌ヶ谷市梶野町0-0-0です。\nあなたの住所は〒273-0000 嬬恋市大野町0-9-9ですね";
            var rgx = new Regex(@"\d{3}-\d{4}");
            var results = rgx.Matches(str);

            foreach(Match result in results)
            {
                WriteLine(result.Value);
            }
        }
    }
}

