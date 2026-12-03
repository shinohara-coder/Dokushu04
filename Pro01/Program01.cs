global using static System.Console;

namespace Pro23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WriteLine($"1. 開始 (スレッド:{Environment.CurrentManagedThreadId})");
            HeavyWork();
            WriteLine($"4. 終了 (スレッド:{Environment.CurrentManagedThreadId})");
        }

        internal static void HeavyWork()
        {
            WriteLine($"2. 重い処理を開始 (スレッド:{Environment.CurrentManagedThreadId})");
            Thread.Sleep(3000);
            WriteLine($"3. 重い処理が完了 (スレッド:{Environment.CurrentManagedThreadId})");
        }
    }
}

