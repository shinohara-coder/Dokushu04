using System.Text.RegularExpressions;
using static System.Console;

namespace Pro08
{
    internal class DelegateAnonymous
    {
        static void Main(string[] args)
        {
            var filePath = @"C:\Learning_Programming\独習C#\sample\SelfCSharp\data.log";
            //using (var writer = new StreamWriter(filePath, true))
            //{
            //    writer.Write(DateTime.Now + "\r\n");
            //}
            var lines = new[] { "2021/12/31 23:59:59", "2022/01/01 06:15:30","2026/12/19 20:58:53" };
            File.WriteAllLines(filePath, lines);
        }
    }
}
