global using static System.Console;
using System.Text;
using System.Text.RegularExpressions;

namespace Pro12
{
    internal class LockBasicBad
    {
        static void Main(string[] args)
        {
            #region comment out1
            //foreach(var str in args)
            //{
            //    WriteLine(str);
            //}

            //WriteLine(Math.Pow(5, 3));
            //WriteLine(Math.Abs(-12));
            //var array = new[] { 105, 18, 25, 30 };
            //array.Sort();
            //for(int i = 0; i < array.Length; i++)
            //{
            //    WriteLine(array[i]);
            //}
            #endregion

            #region comment out 2
            //var filePath = @"C:\Learning_Programming\独習C#\sample\SelfCSharp\data.log";
            //Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            //using (var writer = new StreamWriter(filePath, true, Encoding.GetEncoding("Shift-JIS")))
            //{
            //    writer.WriteLine(string.Join(",", args));
            //}


            //var list = new List<string>()
            //{
            //    "あいうえお",
            //    "かきくけこ",
            //    "さしすせそ"
            //};

            //list.ForEach(s => WriteLine(s));


            //var flower = new Dictionary<string, string>();
            //flower.Add("Rose", "バラ");
            //flower.Add("SunFlower", "ひまわり");
            //flower.Add("Morning Glory", "あさがお");
            ////flower.Add("Rose", "薔薇");

            //foreach(var key in flower.Keys)
            //{
            //    WriteLine(flower[key]);
            //}
            #endregion


            var list = new List<string>();
            list.Add("バラ");
            list.Add("ひまわり");
            list.Add("バラ");

            var enu = list.GetEnumerator();
            while (enu.MoveNext())
            {
                WriteLine(enu.Current);
            }

            WriteLine(enu.MoveNext());
            WriteLine(enu.Current);
        }
    }
}

