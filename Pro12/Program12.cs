global using static System.Console;

namespace Pro12
{
    internal class LockBasicBad
    {
        static void Main(string[] args)
        {
            //WriteLine(3 / 4);
            //WriteLine(3 / 4d);
            //WriteLine(Math.Floor((0.7 + 0.1) * 10));
            WriteLine(0.7 + 0.1);
            WriteLine(0.7M + 0.1M);
        }
    }
}

