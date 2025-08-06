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
            #region LINQ - Projection Operators
            var result = ProductList.Where(p => p.UnitsInStock == 0).First();
            Console.WriteLine(result);
            #endregion
            Console.ReadKey();
        }
    }
}
