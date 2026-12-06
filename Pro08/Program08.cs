using static System.Console;

namespace Pro08
{
    internal class DelegateAnonymous
    {
        static void Main(string[] args)
        {
            var data = new[,]
            {
               {10,11,12 },
               {20,21,22 },
               {30,31,32 },
               {40,41,42 }
            };

            for (int i = 0; i < data.GetLength(0); i++)
            {
                for (int j = 0; j < data.GetLength(1); j++)
                {
                    Write($"{data[i, j]} ");
                }
                WriteLine();
            }

            WriteLine(data.Length);
        }
    }
}
