using static System.Console;

namespace Pro15
{
    internal partial class MyPartialMethod
    {
        static void Main(string[] args)
        {
            int i = 1;
            int sum = 0;
            while (i <= 100)
            {
                sum += i;
                if (sum > 1000)
                {
                    break;
                }
                i++;
            }

            WriteLine($"合計が1000を越えるのは、1～{i}を加算したときです。");
        }
    }
}