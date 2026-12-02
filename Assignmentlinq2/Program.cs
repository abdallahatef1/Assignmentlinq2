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

            #region q11
            //var cheapestPrice =Source.ProductList.Min(product => product.UnitPrice);
            //var mostExpensivePrice =Source.ProductList.Max(product => product.UnitPrice);
            //Console.WriteLine($"Cheapest: {cheapestPrice}, Most expensive: {mostExpensivePrice}");
            #endregion
            //===============================================================//

            #region q1
            //var top3ExpensiveProducts =Source.ProductList
            // .OrderByDescending(product => product.UnitPrice)
            // .Take(3);
            //foreach (var product in top3ExpensiveProducts)
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            #endregion

            #region q2
            //int pageNumber = 2;
            //int pageSize = 5;
            //var secondPageProducts =Source.ProductList
            //    .Skip((pageNumber - 1) * pageSize)
            //    .Take(pageSize);
            //foreach (var product in secondPageProducts)
            //    Console.WriteLine($"{product.ProductID} - {product.ProductName}");

            #endregion

            #region q3
            //var productsBelow25 =Source.ProductList
            //    .OrderBy(product => product.UnitPrice)
            //    .TakeWhile(product => product.UnitPrice < 25);
            //foreach (var product in productsBelow25)
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");

            #endregion

            #region q4
            //  bool areAllSeafoodInStock =Source.ProductList
            //.Where(product => product.Category == "Seafood")
            // .All(product => product.UnitsInStock > 0);
            //  Console.WriteLine($"\n4. All Seafood products in stock: {areAllSeafoodInStock}");

            #endregion

            #region q5
            //int[] ids = { 3, 9, 13, 18 };
            //bool containsNine = ids.Contains(9);
            //Console.WriteLine($"\n5. IDs contain 9: {containsNine}");

            #endregion

            #region q6
            //var productsByCategory =Source.ProductList.GroupBy(product => product.Category);
            //foreach (var categoryGroup in productsByCategory)
            //    Console.WriteLine($"{categoryGroup.Key} : {categoryGroup.Count()}");

            #endregion

            #region q7

            //var productNamesByCategory =Source.ProductList
            //    .GroupBy(product => product.Category)
            //    .Select(categoryGroup => new
            //    {
            //        Category = categoryGroup.Key,
            //        ProductNames = categoryGroup.Select(product => product.ProductName)
            //    });
            //foreach (var item in productNamesByCategory)
            //{
            //    Console.WriteLine(item.Category);
            //    foreach (var productName in item.ProductNames)
            //        Console.WriteLine($"   {productName}");
            //}
            #endregion

            #region q8
            //var categoriesWithMoreThan3Products =Source.ProductList 
            //    .GroupBy(product => product.Category)
            //    .Where(categoryGroup => categoryGroup.Count() > 3)
            //    .Select(categoryGroup => categoryGroup.Key);
            //foreach (var category in categoriesWithMoreThan3Products)
            //    Console.WriteLine(category);
            #endregion

            #region q9
            //var customersByCountry =
            //from customer in Source.CustomerList
            // group customer by customer.Country into countryGroup
            //select new
            //{
            //  Country = countryGroup.Key,
            //  Count = countryGroup.Count(),
            //  TotalOrderValue = countryGroup.Sum(customer => customer.Orders.Sum(order => order.Total))
            //};
            //foreach (var item in customersByCountry)
            //    Console.WriteLine($"{item.Country} | Count: {item.Count} | TotalOrderValue: {item.TotalOrderValue}");
            #endregion

            #region q12
            //var distinctCategories =Source.ProductList
            // .Select(product => product.Category)
            // .Distinct();
            //foreach (var category in distinctCategories)
            //    Console.WriteLine(category);
            #endregion

            #region q13
            //int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            //int[] setB = { 3, 6, 9, 12, 15, 13 };
            //var idsOnlyInSetA = setA.Except(setB);
            //Console.WriteLine($"In setA but not in setB: {string.Join(", ", idsOnlyInSetA)}");
            #endregion

            #region q14
            //string[] list1 = { "Germany", "France", "UK", "Spain" };
            //string[] list2 = { "france", "SPAIN", "Italy" };
            //var countriesOnlyInList1 = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
            //Console.WriteLine($"\n14. In list1 but not in list2: {string.Join(", ", countriesOnlyInList1)}");
            #endregion

            #region q15
            //Dictionary<int, Product> productsById =Source.ProductList
            // .ToDictionary(product => product.ProductID);
            //Console.WriteLine($"Product with ID 18: {productsById[18].ProductName}");
            #endregion

            #region q18
            //var multiplicationTableOf7 = Enumerable.Range(1, 10).Select(number => 7 * number);
            //Console.WriteLine($" Multiplication table of 7: {string.Join(", ", multiplicationTableOf7)}");
            #endregion

            #region q19
            //var evenNumbers = Enumerable.Range(1, 30).Where(number => number % 2 == 0);
            //Console.WriteLine($" Even numbers 1-30: {string.Join(", ", evenNumbers)}");
            #endregion

            #region q20
            //var productAndCustomerNames =Source.ProductList
            //  .Take(3)
            //  .Select(product => product.ProductName)
            //  .Concat(Source.CustomerList.Take(3).Select(customer => customer.CustomerName));
            //foreach (var name in productAndCustomerNames)
            //    Console.WriteLine(name);

            #endregion

            #region q21
            //var productSoldToCustomer =Source.ProductList.Zip(
            //Source.CustomerList,
            //  (product, customer) => $"{product.ProductName} sold to {customer.CustomerName}");

            //Console.WriteLine(" Products sold to customers:");
            //foreach (var sentence in productSoldToCustomer)
            //    Console.WriteLine(sentence);

            #endregion











        }

    }
}
