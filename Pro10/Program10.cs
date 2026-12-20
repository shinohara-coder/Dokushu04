global using static System.Console;
using System.Numerics;
using System.Text.RegularExpressions;

namespace Pro10
{
    internal class MyAppExceptionClient
    {
        static void Main(string[] args)
        {
            #region コメントアウト
            //WriteLine(Math.Round(1234.56, MidpointRounding.AwayFromZero));

            //var rn = new Random();
            //for(var i = 0; i < 10; i++)
            //{
            //    WriteLine(rn.NextDouble());
            //}

            //var data = new byte[5];
            //rn.NextBytes(data);
            //foreach (var b in data)
            //{
            //    WriteLine(b);
            //}
            #endregion

            //long result = 1;
            BigInteger result = 1;
            for (var i = 1; i < 26; i++)
            {
                result *= i;
                WriteLine(result);
            }
        }
    }
}