using System.Globalization;
using System.Text.RegularExpressions;
using static System.Console;

namespace Pro06
{
    internal class DelegateMulti
    {
        static void Main(string[] args)
        {
            //var str = "20261218075648";
            //var formats = new[] { "yyyyMMddHHmmss", "yyyy/MM/dd HHmmss" };
            //DateTime dt = DateTime.ParseExact(str, formats, new CultureInfo("ja-JP"), DateTimeStyles.AdjustToUniversal);

            //WriteLine(dt);

            //var dt = DateTime.Now;
            //WriteLine($"{dt.Year}年{dt.Month}月{dt.Day}日({dt.DayOfWeek}) {dt.Hour}時{dt.Minute}分{dt.Second}秒{dt.Millisecond}ミリ秒");
            //WriteLine($"経過時間：{dt.Ticks} 年初から{dt.DayOfYear}日目");

            //var culture = new CultureInfo("en-US");
            //WriteLine(dt.ToString("F", culture));
            //WriteLine(dt.ToString("ggyy/MM/dd (ddd) tt hh:mm:ss",culture));
            //WriteLine(dt.ToLongDateString());
            //WriteLine(dt.ToLongTimeString());

            var dt = DateTime.Now;
            var cal = new CultureInfo("ja-JP");
            cal.DateTimeFormat.Calendar = new JapaneseCalendar();
            WriteLine(dt.ToString("ggyy年MM月dd日 (dddd) HH:mm:ss", cal));
        }
    }
}
