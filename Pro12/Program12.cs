global using static System.Console;
using System.Text;

namespace Pro12
{
    internal class LockBasicBad
    {
        static void Main(string[] args)
        {
            //System.String? str = null;
            //str ??= "権兵衛";
            //WriteLine(str);

            string? value = null;
            WriteLine(value ?? "規定値");
            WriteLine(value == null ? "規定値" : value);
        }
    }
}

