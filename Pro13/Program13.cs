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
            var nc = new NameOfNull();
            nc.Hoge(null);
        }
    }
}
