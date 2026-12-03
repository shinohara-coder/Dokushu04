using System.Globalization;
using static System.Console;

namespace SelfCSharp.Chap09.Priority1
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            WriteLine("計算を依頼します...");

            int result = await GetDataAsync();

            WriteLine($"受け取った結果: {result}");
        }

        static async Task<int> GetDataAsync()
        {
            await Task.Delay(2000);
            return 100;
        }
    }
}

