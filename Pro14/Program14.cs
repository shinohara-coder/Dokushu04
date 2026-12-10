global using static System.Console;

namespace Pro14
{
    internal class DelegeteUseCounter
    {
        static void Main(string[] args)
        {
            var score = Random.Shared.Next(0, 100);
            WriteLine($"{nameof(score)}: {score}");
            WriteLine((score >= 90) ? "優" : (score >= 70) ? "良" : (score >= 50) ? "可" : "不可");
        }
    }
}
