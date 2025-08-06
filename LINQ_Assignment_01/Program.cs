using static LINQ_Assignment_01.ListGenerators;
namespace LINQ_Assignment_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Restriction Operators
            #region Q1
            //var result = ProductList.Where(p=>p.UnitsInStock==0);
            //result.print();
            #endregion
            #region Q2
            //var result = ProductList.Where(p => p.UnitsInStock != 0 && p.UnitPrice > 3.00M);
            //result.print();
            #endregion
            #region Q3
            //String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var result = Arr.Select((Word, Index) => new
            //{
            //    Word = Word,
            //    Index = Index
            //}).Where(r => r.Index > r.Word.Length);
            //result.print();
            #endregion
            #endregion
            #region LINQ - Element Operators
            #region Q1
            //var result = ProductList.Where(p => p.UnitsInStock == 0).First();
            //Console.WriteLine(result);
            #endregion
            #region Q2
            //Product result = ProductList.FirstOrDefault(p => p.UnitPrice > 1000)!;
            //if (result != null)
            //    Console.WriteLine(result);
            //else
            //    Console.WriteLine("No product found with price > 1000.00");
            #endregion
            #region Q3
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var result = Arr.Where(a => a > 5 ).Skip(1).First(); // 9 8 6 7
            Console.WriteLine($"Second number greater than 5: {result}"); // 8
            #endregion
            #endregion
            Console.ReadKey();
        }
    }
}
