global using static System.Console;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Pro07
{

    internal class DelegateMultiResult
    {
        static void Main(string[] args)
        {
            var str = "自宅の電話番号は、084-000-0000です。携帯は、080-0000-0000です。";
            var rgx = new Regex(@"(\d{2,4})-(\d{2,4})-(\d{4})");
            var results = rgx.Matches(str);

            foreach (Match m in results)
            {
                WriteLine($"位置:{m.Index} 長さ：{m.Length} マッチ文字列：{m.Value}");

                foreach(Group g in m.Groups)
                {
                    WriteLine($"位置:{g.Index} 長さ:{g.Length} マッチ文字列{g.Value}");
                }
                WriteLine();
            }
            
        }
    }
}
