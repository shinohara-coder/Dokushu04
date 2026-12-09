global using static System.Console;

namespace Pro13
{
    internal class DelegateUse
    {
        static void Main(string[] args)
        {
            int i = System.Int32.MinValue;
            WriteLine(Convert.ToString(i, 2));
            WriteLine(Convert.ToString(i >> 5, 2));

            System.UInt32 m = (System.UInt32)i;
            WriteLine(Convert.ToString(m, 2));
            WriteLine($"{Convert.ToString(m >> 5, 2),32}");
        }
    }
}
