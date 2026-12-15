global using static System.Console;
using System.Text.RegularExpressions;

namespace Pro13
{
    internal class NameOfNull
    {
        static void Main(string[] args)
        {
            var msg = "仕事用はwings@example.comです。プライベート用はYAMA@example.comです。";
            //var rgx = new Regex(@"([a-z0-9.!#$%&'*+/=?^_{|}~-]+)@([a-z0-9-]+(\.[a-z0-9-]+)*)",
            //    RegexOptions.IgnoreCase);

            var rgx = new Regex(@"(?<gp1>[a-z0-9.!#$%&'*+/=?^_{|}~-]+)@(?<gp2>[a-z0-9-]+(?<gp3>\.[a-z0-9-]+)*)", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture);
            //var rgx = new Regex(@"([a-z0-9.!#$%&'*+/=?^_{|}~-]+)@([a-z0-9-]+(?:\.[a-z0-9-]+)*)", RegexOptions.IgnoreCase);

            var result = rgx.Matches(msg);
            int count = 0;
            foreach (Match m in result)
            {
                foreach (Group sub in m.Groups)
                {
                    WriteLine(sub.Value);
                }

                if (++count >= result.Count)
                {
                    break;
                }
                WriteLine("\n");
            }
        }
    }
}
