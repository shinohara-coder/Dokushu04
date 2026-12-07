global using static System.Console;

namespace Pro08
{
    internal record Person(string FirstName, string LastName, int Age);

    internal class IteratorBasic
    {
        static void Main(string[] args)
        {
            var jagged = new int[4][];
            jagged[0] = new[] { 10, 11, 12, 13 };
            jagged[1] = new[] { 20, 21 };
            jagged[2] = new[] { 30, 31, 32 };
            jagged[3] = new[] { 40, 41, 42, 43, 44 };

            WriteLine(jagged.Rank);

            for (int i = 0; i < jagged.Length; i++)
            {
                for (int j = 0; j < jagged[i].Length; j++)
                {
                    Write($"{jagged[i][j]} ");
                }
                WriteLine();
            }
        }
    }
}

