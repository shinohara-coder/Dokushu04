global using static System.Console;

namespace Pro14
{
    internal class DelegeteUseCounter
    {
        static void Main(string[] args)
        {
            //var bs = from b in AppTables.Books
            //         join r in AppTables.Reviews on b.Isbn equals r.Isbn
            //         select new
            //         {
            //             Title = b.Title,
            //             Isbn = b.Isbn,
            //             Reviewer = r.Name,
            //             Body = r.Body
            //         };

            var bs = AppTables.Books
                .Join(
                    AppTables.Reviews,
                    b => b.Isbn,
                    r => r.Isbn,
                    (b, r) => new
                    {
                        Title = b.Title,
                        Isbn = b.Isbn,
                        Reviewer = r.Name,
                        Body = r.Body
                    }
                );


            foreach (var b in bs)
            {
                WriteLine($"[{b.Title} {b.Isbn}] ({b.Reviewer})");
                WriteLine($"{b.Body}");
                WriteLine("----------");
            }
        }
    }
}
