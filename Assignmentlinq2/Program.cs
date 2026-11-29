namespace Assignmentlinq2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region q16
            //var firstProductAbove50 =Source.ProductList.First(product => product.UnitPrice > 50);
            //Console.WriteLine(firstProductAbove50.ProductName);
            #endregion

            #region q17
            //var firstProductAbove500 = Source.ProductList.FirstOrDefault(product => product.UnitPrice > 500);
            //Console.WriteLine(firstProductAbove500 == null ? "No product found" : firstProductAbove500.ProductName);
            #endregion

            #region q10
            //var totalUnitsInStock =Source.ProductList.Sum(product => product.UnitsInStock);
            //Console.WriteLine(totalUnitsInStock);

            #endregion

        }
    }
}
