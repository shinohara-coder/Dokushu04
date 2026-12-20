using System.Text.RegularExpressions;
using static System.Console;

namespace Pro08
{
    internal class DelegateAnonymous
    {
        static void Main(string[] args)
        {
            var filePath = @"C:\Learning_Programming\独習C#\sample\SelfCSharp\Chap07\ConstractorStatic.cs";
            var file = new FileInfo(filePath);

            //WriteLine(file.Exists);
            //WriteLine(file.Name);
            //WriteLine(file.DirectoryName);

            WriteLine(file.IsReadOnly);
            WriteLine(file.LastAccessTime);
            WriteLine(file.LastWriteTime);
            WriteLine(file.Length);
        }
    }
}
