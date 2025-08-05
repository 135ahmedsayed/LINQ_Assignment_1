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
            var result = ProductList.Where(p => p.UnitsInStock != 0 && p.UnitPrice > 3.00M);
            result.print();
            #endregion
            #endregion
            Console.ReadKey();
        }
    }
}
