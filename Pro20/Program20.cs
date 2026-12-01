global using static System.Console;
using System.Diagnostics;

namespace Pro20
{
    internal class AsyncReturn
    {
        static void Main(string[] args)
        {
            Task<TimeSpan> t = RunAsync();
            while (!t.IsCompleted)
            {
                t.Wait(100);
                Write(".");
            }
            WriteLine(t.Result);
        }

        static async Task<TimeSpan> RunAsync()
        {
            var watch = Stopwatch.StartNew();
            await Task.Run(() =>
            {
                var result = "";
                for (int i = 0; i < 100000; i++)
                {
                    result += "いろは";
                }
            });
            watch.Stop();
            return watch.Elapsed;
        }
    }
}
