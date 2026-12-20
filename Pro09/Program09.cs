global using static System.Console;
using System.Text.RegularExpressions;

namespace Pro08
{
    internal class IteratorBasic
    {
        static void Main(string[] args)
        {
            //var dirPath = @"C:\Learning_Programming\独習C#\sample\SelfCSharp";
            //var dir = new DirectoryInfo(dirPath);

            //var dirs = dir.GetDirectories();
            //foreach (var d in dirs)
            //{
            //    WriteLine(d.FullName);
            //}

            //WriteLine();

            //var files = dir.GetFiles();
            //foreach (var f in files)
            //{
            //    WriteLine(f.FullName);
            //}

            var dir = new DirectoryInfo(@"C:\Learning_Programming\独習C#\sample\SelfCSharp\smp");
            dir.Create();
            dir.MoveTo(@"C:\Learning_Programming\独習C#\sample\SelfCSharp\test");
            dir.CreateSubdirectory("sub");
            dir.Delete(true);
        }
    }
}

