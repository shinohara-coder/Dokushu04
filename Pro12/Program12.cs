global using static System.Console;
using System.Text;
using System.Text.RegularExpressions;

namespace Pro12
{
    internal class LockBasicBad
    {
        static void PrintList<T>(List<T> list)
        {
            WriteLine(String.Join(", ", list.ToArray()));
        }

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

            #region comment out2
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

            #region comment out3
            //var list = new List<string>();
            //list.Add("バラ");
            //list.Add("ひまわり");
            //list.Add("バラ");

            //var enu = list.GetEnumerator();
            //while (enu.MoveNext())
            //{
            //    WriteLine(enu.Current);
            //}

            //WriteLine(enu.MoveNext());
            //WriteLine(enu.Current);
            #endregion

            

            var list = new List<int> { 10, 15, 30, 60 };
            var list2 = new List<int> { 1, 5, 3, 6 };

            list.Insert(2, 7);
            list.Add(120);

            //list.ForEach(i => WriteLine(i));
            PrintList(list);
            list.Remove(60);

            list.AddRange(list2);
            PrintList(list);

            PrintList(list.GetRange(2, 4));

            list.Reverse();
            PrintList(list);

            var ary = new int[3];
            list.CopyTo(2, ary, 0, 3);
            WriteLine(String.Join(", ", ary));
        }
    }
}

