using System.Diagnostics;
using System.Text.RegularExpressions;
using static System.Console;

namespace SelfCSharp.Chap09.Priority1
{
    internal class Program
    {

        static async Task Main(string[] args)
        {
            var sw = Stopwatch.StartNew();

            Task<string> t1 = DownloadAsync("データA", 2000);
            Task<string> t2 = DownloadAsync("データB", 3000);
            Task<string> t3 = DownloadAsync("データC", 1000);
            Task<string> t4 = DownloadAsync("データD", 500);
            Task<string> t5 = DownloadAsync("データE", 2500);

            WriteLine("5つ同時にダウンロード開始！完了を待ちます...");

            string[] results = await Task.WhenAll(t1, t2, t3, t4, t5);

            sw.Stop();
            WriteLine($"すべて完了！かかった時間: {sw.ElapsedMilliseconds}ミリ秒");

            foreach (var r in results)
            {
                WriteLine($" - {r}");
            }
        }

        static async Task<string> DownloadAsync(string name, int ms)
        {
            await Task.Delay(ms);
            return $"{name}の取得完了（{ms}ms）";
        }
    }
}

