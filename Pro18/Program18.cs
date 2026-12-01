global using static System.Console;

namespace Pro18
{
    internal class LockBasic
    {
        object lockObj = new object();
        //public int Count { get; private set; } = 0;
        public volatile int Count = 0;


        static void Main(string[] args)
        {
            const int TaskNum = 500000;
            var ts = new Task[TaskNum];
            var tb = new LockBasic();

            for (var i = 0; i < TaskNum; i++)
            {
                ts[i] = Task.Run(() => tb.Increment());
            }

            for (var i = 0; i < TaskNum; i++)
            {
                ts[i].Wait();
            }

            WriteLine(tb.Count);
        }

        internal void Increment()
        {
            lock (lockObj)
            {
                this.Count++;
            }
        }
    }
}

