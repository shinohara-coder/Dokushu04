global using static System.Console;

namespace Pro10
{
    internal class MyAppExceptionClient
    {
        static void Main(string[] args)
        {
            var value = 10.0;
            string name = "田中";
            WriteLine($"こんにちは{name}さん！");
            Nullable<int> i = null;
            var data = new[,]
            {
                {1,2,3,4 },
                {11,12,13,14 },
                {21,22,23,24 }
            };

            var jagged = new int[3][];
            jagged[0] = new[] { 2, 3, 5 };
            jagged[1] = new[] { 1, 2 };
            jagged[0] = new[] { 10, 11, 12, 13 };
        }
    }
}