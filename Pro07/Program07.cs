global using static System.Console;
using System.Reflection;

namespace Pro07
{
   
    internal class DelegateMultiResult
    {
        static void Main(string[] args)
        {
            //WriteLine(Int32.Parse("A00", System.Globalization.NumberStyles.HexNumber));
            //WriteLine(Convert.ToInt32("11111111", 2));
            //System.Int32 i = 456;
            //WriteLine(Convert.ToString(i, 16));
            //WriteLine(Convert.ToString(i, 2));
            //SortedDictionary<string, FieldInfo> Map = new();

            //int? num = null;
            Nullable<int> num = 123;
            if (!num.HasValue)
            {
                WriteLine("nullです。");
            }
            else
            {
                WriteLine($"{nameof(num)}の値：{num.Value}");
            }
        }
    }
}
