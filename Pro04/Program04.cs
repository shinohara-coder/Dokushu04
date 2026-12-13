using System.Diagnostics;
using System.Text.RegularExpressions;
using static System.Console;

namespace SelfCSharp.Chap09.Priority1
{
    internal class Program
    {

        static void Main(string[] args)
        {
            //WriteLine("プログラミング".Substring(4, 3));
            var result = "鈴木\t太郎\t男\t50歳\t広島県".Split('\t');
            foreach (var str in result)
            {
                WriteLine(str);
            }
        }
    }
}

