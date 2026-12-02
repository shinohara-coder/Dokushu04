global using static System.Console;

namespace Pro22
{    
    internal class AsyncStream
    {
        static async Task Main(string[] args)
        {
            var results = fetchAsync();
            await foreach(var result in results)
            {
                WriteLine(result.Substring(0, 500));
                WriteLine("\n-------------------------------------------------------------------------------------------------------\n");
            }
        }

        private static async IAsyncEnumerable<string> fetchAsync()
        {
            var list = new[]
            {
                "https://www.microsoft.com/ja-jp",
                "https://www.berry.co.jp/",
                "https://www.fromsoftware.jp/"
            };

            var client = new HttpClient();
            foreach(var url in list)
            {
                var result = await client.GetStringAsync(url);
                yield return result;
            }
        }
    }
}
