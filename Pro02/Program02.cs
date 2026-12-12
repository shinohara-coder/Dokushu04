global using static System.Console;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Pro24
{
    internal class PassBasic
    {
        static async Task Main(string[] args)
        {
            //string lang = "Visual Basic";
            //string lang = "Python";
            string lang = "Java";
            switch (lang)
            {
                case "C#":
                case "Visual Basic":
                case "F#":
                    WriteLine(".Net対応言語");
                    break;

                case "Python":
                case "Ruby":
                    WriteLine("スクリプト言語");
                    break;

                default:
                    WriteLine("不明");
                    break;
            }
        }
    }
}
