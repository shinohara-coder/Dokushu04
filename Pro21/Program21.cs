global using static System.Console;
using System.Net;

namespace Pro21
{
    internal class LambdaMember
    {
        //static async Task Main(string[] args)
        //{
        //    var client = new HttpClient();
        //    var result = await client.GetStringAsync("https://www.microsoft.com/ja-jp");
        //    WriteLine(result);
        //}

        static void Main(string[] args)
        {
            var client = new WebClient();
            client.DownloadStringCompleted += (sender, e) =>
            {
                WriteLine(e.Result);
            };
            client.DownloadStringAsync(new Uri("https://www.microsoft.com/ja-jp"));
            ReadLine();
        }
    }
}
