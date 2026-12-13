using IronPython.Runtime.Operations;
using System.Globalization;
using static System.Console;

namespace SelfCSharp.Chap09.Priority1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //var str = "叱る";
            //var strInfo = new StringInfo(str);
            //WriteLine(strInfo.LengthInTextElements);

            //var str = "WINGS2号";
            //WriteLine(str.Any(ch => char.IsDigit(ch)));

            //var str4 = "うめ,もも,さくら,あんず";
            //var result4 = str4.Split(',', 3);
            //WriteLine(string.Join("&", result4));

            //var str5 = "うめ\t\tもも\tすもも\tあんず";
            //var result5 = str5.Split('\t');
            //var result5 = str5.Split('\t',StringSplitOptions.RemoveEmptyEntries);
            //WriteLine(string.Join("&", result5));

            //WriteLine(string.Format("指数（大文字）:{0:E1}", 12345));
            var price = 12345;
            WriteLine($"価格：{price:c}");
        }
    }
}

