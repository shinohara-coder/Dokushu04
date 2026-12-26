global using static System.Console;
using System.Text.RegularExpressions;
using static IronPython.Modules._ast;

namespace Pro14
{
    internal class DelegeteUseCounter
    {
        static void Main(string[] args)
        {
            var s = new Stack<int>();
            s.Push(10);
            s.Push(15);
            s.Push(30);
            s.Push(60);

            foreach (var v in s)
            {
                WriteLine(v);
            }

            var filePath = @"C:\Learning_Programming\独習C#\sample\SelfCSharp\data.log";
            using (var writer = new StreamWriter(filePath, true))
            {
                writer.WriteLine("------------------------");
                writer.WriteLine(s.Count);
                writer.WriteLine(s.Contains(30));
                writer.WriteLine(s.Pop());
                writer.WriteLine(s.Peek());
                writer.WriteLine(s.Pop());

                writer.WriteLine(String.Join(", ", s.ToArray()));
            }
        }
    }
}
