global using static System.Console;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Pro07
{

    internal class DelegateMultiResult
    {
        static void Main(string[] args)
        {
            //var dt = new DateTime(2026, 12, 19, 20, 15, 2);
            //var span = new TimeSpan(100, 16, 45, 23);
            //WriteLine(dt.Add(span));

            var dt1 = DateTime.Now;
            var dt2 = new DateTime(1946, 2, 22, 15, 25, 56);
            var sub = dt1.Subtract(dt2);
            WriteLine(sub.ToString("G"));
            WriteLine(sub.ToString(@"ddddd\.hh\:mm\:ss"));
        }
    }
}
