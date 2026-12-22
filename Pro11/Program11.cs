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
            var rgx = new Regex(@"http(s)?://([\w-]+\.)+[\w-]+(/[a-z_0-9-./?%&=]*)?",
                RegexOptions.IgnoreCase);

            var filePath = @"C:\Learning_Programming\独習C#\sample\SelfCSharp\data.log";
            using (var reader = new StreamReader(filePath))
            {
                while (!reader.EndOfStream)
                {
                    var result = rgx.Matches(reader.ReadLine());
                    foreach (Match m in result)
                    {
                        WriteLine(m.Value);
                    }
                }
            }
        }
    }
}

