global using static System.Console;

namespace Pro14
{
    internal class DelegeteUseCounter
    {
        static void Main(string[] args)
        {
            System.Int32 sum = 0;
            for (int i = 100; i < 201; i++)
            {
                if (i % 2 == 0)
                {
                    continue;
                }
                sum += i;
            }

            WriteLine($"奇数合計値：{sum}");
        }
    }
}
