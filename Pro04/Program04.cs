using System.Text.RegularExpressions;
using static System.Console;

namespace SelfCSharp.Chap09.Priority1
{
    internal class Program
    {
        
        static async Task Main(string[] args)
        {
            
        }

        static async Task<string> DownloadAsync(string name,int ms)
        {
            await Task.Delay(ms);
            return $"{name}の取得完了（{ms}ms）";
        }
    }
}

