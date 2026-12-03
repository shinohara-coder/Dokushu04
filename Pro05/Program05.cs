using Pro05;
using System.Diagnostics;
using static System.Console;

namespace SelfCSharp.Chap09.Priority1
{
    internal class AsyncStream
    {
        static async Task Main(string[] args)
        {
            var results = fetchAsync();
            
            await foreach (var result in results)
            {
                Console.WriteLine(result.Substring(0, 500));
                Console.WriteLine("----------------------");
            }
        }
        private static async IAsyncEnumerable<string> fetchAsync()
        {
            var list = new[]
            {
                "https://www.microsoft.com/ja-jp",
                "https://www.mitsubishicorp.com/jp/ja/",
                "https://www.nintendo.com/jp/index.html"
            };

            var client = new HttpClient();
            foreach (var url in list)
            {
                var result = await client.GetStringAsync(url);
                yield return result;
            }
        }
    }
}

