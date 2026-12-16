global using static System.Console;
using System.Text.RegularExpressions;

namespace Pro01
{
    internal class Program
    {
        static void ShowMatch(string msg,Regex reg)
        {
            var results = reg.Matches(msg);
            foreach (Match result in results)
            {
                WriteLine(result.Value);
            }
            WriteLine("-----------------------------------");
        }
        static void Main(string[] args)
        {
            var msg = "ただいま、WINGSプロジェクトメンバー募集中です！";
            //ShowMatch(msg, new Regex(@"\p{IsHiragana}+"));
            //ShowMatch(msg, new Regex(@"\P{IsHiragana}+"));
            //ShowMatch(msg, new Regex(@"\p{IsKatakana}+"));
            //ShowMatch(msg, new Regex(@"\P{IsKatakana}+"));
            ShowMatch(msg, new Regex(@"\p{IsCJKUnifiedIdeographs}+"));
            ShowMatch(msg, new Regex(@"\P{IsCJKUnifiedIdeographs}+"));
        }
    }
}

