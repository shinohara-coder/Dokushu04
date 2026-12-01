global using static System.Console;

namespace Pro19
{
    internal class AsyncBasic
    {
        static void Main(string[] args)
        {
            Task t = RunAsync();
            WriteLine("...他の処理...");
            t.Wait();
        }

        static async Task RunAsync()
        {
            await Task.Run(() => Count(1));
            WriteLine("処理が完了しました。");
        }

        static void Count(int n)
        {
            for (int i = 0; i < 50; i++)
            {
                WriteLine($"Task{n}: {i}");
            }
        }
    }
}
