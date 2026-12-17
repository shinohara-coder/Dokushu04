using Pro05;
using System.Diagnostics;
using System.Text.RegularExpressions;
using static System.Console;

namespace SelfCSharp.Chap09.Priority1
{
    internal class AsyncStream
    {
        static void Main(string[] args)
        {
            //WriteLine(DateTime.Now);
            //WriteLine(DateTime.Today);

            DateTime dt = default;
            //WriteLine(dt);
            var str = "2026-12-17 8:5:3";
            if (DateTime.TryParse(str, out dt))
            {
                WriteLine(dt);
            }
            else
            {
                WriteLine("日付変換失敗");
            }
        }
    }
}

