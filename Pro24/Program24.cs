global using static System.Console;
using System.Runtime.Serialization;

namespace Pro24
{
    internal class PassBasic
    {
        static async Task Main(string[] args)
        {
            WriteLine($"1. 開始 (スレッド:{Environment.CurrentManagedThreadId})");

            //Task task = HeavyWorkAsync();
            await HeavyWorkAsync();

            WriteLine($"3. Main側で別の作業中... (スレッド:{Environment.CurrentManagedThreadId})");

            //await task;

            WriteLine($"5. すべて終了 (スレッド:{Environment.CurrentManagedThreadId})");
        }

        static async Task HeavyWorkAsync()
        {
            WriteLine($"2. 重い処理を開始 (スレッド:{Environment.CurrentManagedThreadId})");

            await Task.Delay(3000);

            WriteLine($"4. 重い処理が完了 (スレッド:{Environment.CurrentManagedThreadId})");
        }
    }
}
