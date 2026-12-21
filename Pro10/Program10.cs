global using static System.Console;
using System.Numerics;
using System.Text.RegularExpressions;

namespace Pro10
{
    internal class MyAppExceptionClient
    {
        static void Main(string[] args)
        {
            #region コメントアウト1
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


            //long result = 1;
            //BigInteger result = 1;
            //for (var i = 1; i < 26; i++)
            //{
            //    result *= i;
            //    WriteLine(result);
            //}
            #endregion

            #region コメントアウト2
            //var array1 = new[] { "dog", "cat", "mouse", "fox", "lion" };
            //Array.Sort(array1);
            //WriteLine(string.Join(" & ", array1));
            //WriteLine(Array.BinarySearch(array1, "lion"));

            //var array2 = new[] { "あ", "い", "う", "え", "お" };
            //var array3 = new string[5];
            //Array.Copy(array2, 2, array3, 2, 3);
            //WriteLine(string.Join(" & ", array3));

            //Array.Resize(ref array1, array1.Length + 3);
            //WriteLine(string.Join(" & ", array1));

            //Array.Clear(array2, 1, 3);

            //var multi1 = new string[,] {
            //    { "ハ","ニ","ホ","へ","ト" }, { "ど","れ","み","ふぁ","そ" } };
            //var multi2 = new string[2, 3];

            //Array.Copy(multi1, 2, multi2, 2, 3);
            //foreach(var v in multi2)
            //{
            //    WriteLine(v);
            #endregion

            var list = new[] { 10, 20, 30, 40, 50, 60 };

            var sp = new Span<int>(list, 2, 3);
            sp[1] = 999;

        }
    }
}