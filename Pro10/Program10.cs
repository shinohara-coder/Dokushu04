global using static System.Console;
using System.Numerics;
using System.Runtime.InteropServices;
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

            #region コメントアウト3
            //var list = new[] { 10, 20, 30, 40, 50, 60 };

            //var sp = new Span<int>(list, 2, 3);
            //var sp = list.AsSpan(2, 3);
            //sp[1] = 999;


            //var str = "WINGSプロジェクト";
            //var sp = str.AsSpan(5, 5);

            //unsafe
            //{
            //    int* list = stackalloc int[5];
            //    list[0] = 1;
            //    list[1] = 2;
            //    list[2] = 3;
            //    list[99] = 100;
            //}


            //Span<int> list = stackalloc[] { 10, 20, 30, 40, 50 };
            //list[99] = 100;
            #endregion

            //var str1 = "となりのきゃくはよくきゃくくうきゃくだ";
            //WriteLine(str1.LastIndexOf("きゃく"));

            //WriteLine(string.Format("{0}の気温は{1:00.0}です。", "弘前", 15.156));

            //var str2 = "ボクの名前は太郎です。";
            //WriteLine(str2.Replace("ボク", "私"));

            //var dt = DateTime.Now;
            //WriteLine(dt.Add(new TimeSpan(5, 4, 0, 0)));

            var dt1 = new DateTime(2020, 02, 13);
            var dt2 = new DateTime(2022, 08, 04);

            WriteLine(dt2.Subtract(dt1).Days);
        }
    }
}