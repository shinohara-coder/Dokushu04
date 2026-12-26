global using static System.Console;
using System.Text.RegularExpressions;

namespace Pro13
{

    internal class NameOfNull
    {
        static void PrintList<T>(LinkedList<T> list, StreamWriter writer)
        {
            writer.WriteLine(String.Join(",", list.ToArray()));
        }

        static void Main(string[] args)
        {
            var animals = new[] { "とら", "うさぎ", "たつ" };
            LinkedList<string>? list = new LinkedList<string>(animals);

            var filePath = @"C:\Learning_Programming\独習C#\sample\SelfCSharp\data.log";
            using (var writer = new StreamWriter(filePath, true))
            {
                //PrintList(list, writer);

                writer.WriteLine(list.Count);
                writer.WriteLine(list.Contains("とら"));

                list.AddFirst("ねずみ");
                list.AddLast("いのしし");
                list.AddBefore(list.Last, "いぬ");
                list.AddAfter(list.First, "うし");
                PrintList(list, writer);

                list.Remove("たつ");
                list.RemoveLast();
                PrintList(list, writer);

                var node = list.First;
                list.Remove(node);
                list.AddLast(node);
                PrintList(list, writer);
            }
        }
    }
}
