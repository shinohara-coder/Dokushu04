global using static System.Console;

namespace Pro13
{
    internal class NameOfNull
    {
        internal void Hoge(string? str)
        {
            throw new ArgumentNullException(nameof(str));
        }

        static void Main(string[] args)
        {
            //var nc = new NameOfNull();
            //nc.Hoge("hoge");

            //string? str = "ABC";
            //string? str = null;
            //str ??= "nullです";
            //WriteLine(str);

            string? str = ".zip";
            if (str != null && str.EndsWith(".zip"))
            {
                WriteLine("拡張子は.zipです。");
            }
        }
    }
}
