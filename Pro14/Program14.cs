global using static System.Console;

namespace Pro14
{
    internal class DelegeteUseCounter
    {
        static void Main(string[] args)
        {
            //for (int i = 1; i < 6; WriteLine($"{i++}番目のループです。")) ;

            goto THERE;
            WriteLine("スキップされる");

        THERE:
            WriteLine("コードが終了");
        }
    }
}
