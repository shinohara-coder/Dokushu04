global using static System.Console;

namespace Pro23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            foreach (var tmp in args)
            {
                int i = Int32.Parse(tmp);
                WriteLine(i * 1.5);
            }
        }
    }
}

