global using static System.Console;

namespace Pro16.Util
{
    internal partial class MyNewPatial
    {
        static void Main(string[] args)
        {
            Task t1 = Task.Run(() => Count(1));
            Task t2 = Task.Run(() => Count(2));
            Task t3 = Task.Run(() => Count(3));

            //t1.Wait();
            //t2.Wait();
            t3.Wait();

            //t1.Wait(500);
            //Task.WaitAny(t1, t2, t3);
            //Task.WaitAll(t1, t2, t3);

            WriteLine("すべての処理を終了しました。");
        }

        static void Count(int n)
        {
            for (int i = 0; i < 500; i++)
            {
                WriteLine($"Task{n}: {i}");
            }
        }
    }
}
