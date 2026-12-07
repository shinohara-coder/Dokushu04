global using static System.Console;
using System.Diagnostics;
using System.Text;

namespace Pro12
{
    internal class LambdaMember
    {
        static void Main(string[] args)
        {
            var result = "";
            Stopwatch st1 = new Stopwatch();
            Stopwatch st2 = new Stopwatch();
            st1.Start();
            for (System.Int32 i = 0; i < 1e+5; i++)
            {
                result += "いろは";
            }
            st1.Stop();
            WriteLine($"文字列連結1：{st1.Elapsed}");

            var builder = new StringBuilder();
            st2.Start();
            for (int i = 0; i < 1e+5; i++)
            {
                builder.Append("いろは");
            }
            var result2 = builder.ToString();
            st2.Stop();
            WriteLine($"文字列連結2：{st2.Elapsed}");
        }
    }
}

