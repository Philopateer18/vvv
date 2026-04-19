using LINQ.DataSources;
using LINQ.Models;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.Numerics;
using System.Xml.Linq;
using static LINQ.DataSources.Source;
namespace LINQ
{
	internal class Program
	{
		static void Main(string[] args)
		{



			#region Session01

			#region Example 01
			//// 1. Get all products from the "Seafood" category. Print each product's name and price.
			//var result = ProductList.Where(p => p.Category == "Seafood")
			//						 .Select(p => new { p.ProductName, p.UnitPrice });
			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//} 
			#endregion

			#region EX 02
			////2.Get a list of only the product names from ProductList.Print each name.
			//var result = ProductList.Select(p => p.ProductName);
			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}

			#endregion

			#region EX03
			//// 3.Sort all products by UnitPrice(ascending). Print each product's name and price.
			//var result = ProductList.OrderBy(p => p.UnitPrice)
			//					   .Select(p => new { p.ProductName, p.UnitPrice });

			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}
			#endregion

			#region Ex04
			//// 4.Get all products where UnitPrice is between 10 and 30
			//var result = ProductList.Where(p => p.UnitPrice > 10 && p.UnitPrice < 30);

			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}
			#endregion

			#region EX05
			//// 5. Get all products that are in stock (UnitsInStock > 0) and belong to the "Condiments" category.
			//var result = ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}
			#endregion

			#region EX06
			//// 6. Create a new anonymous type with three properties:
			//// ● Name → the product name
			//// ● Price → the unit price
			//// ● StockStatus → a string: "Available" if UnitsInStock > 0,otherwise "Out of Stock"
			//// ● Print the result.

			//var result = ProductList.Select(p => new
			//{
			//	Name = p.ProductName,
			//	Price = p.UnitPrice,
			//	StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
			//});

			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}



			#endregion

			#region Ex07
			//////7. Print each product's name along with its position (1-based) in the list. Expected format: 1.Chai, 2.Chang, etc.
			////var result = ProductList.Select((P, I) => $"{I} : {P.ProductName}");
			////foreach (var item in result)
			////{
			////	Console.WriteLine(item);
			////}

			//var result = ProductList.Select((p, index) => $"{index + 1}. {p.ProductName}");

			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}

			#endregion

			#region Ex08
			//// 8. Sort ProductList by Category ascending, then within each category, sort by UnitPrice descending.
			//var result = ProductList.OrderBy(p => p.Category)
			//	                    .ThenByDescending(p => p.UnitPrice);

			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}
			#endregion

			#region EX09
			////9.Get all products from the "Beverages" category, sorted by UnitsInStock descending. Print name and stock.
			//var result = ProductList.Where(p => p.Category == "Beverages")
			//						.OrderByDescending(p => p.UnitsInStock)
			//						.Select(p => new { p.ProductName, p.UnitsInStock });

			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}
			//#endregion

			#endregion

			#region EX10
			////10. Using QUERY SYNTAX with a compound from clause, list all orders placed in 1997 or later showing CustomerID and OrderDate.
			//var result = from c in CustomerList
			//			 from o in c.Orders
			//			 where o.OrderDate.Year >= 1997
			//			 select new
			//			 {
			//				 c.CustomerID,
			//				 o.OrderDate
			//			 };

			//foreach (var item in result)
			//{
			//	Console.WriteLine($"{item.CustomerID} - {item.OrderDate}");
			//}

			#endregion

			#region EX11
			////11. Show position number alongside ProductName
			//var result = ProductList.Select((P,I) => $"{I+1} : {P.ProductName}");
			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}



			#endregion

			#region Ex12
			////12.Sort first by-word length and then by a case -insensitive sort of the words in an array.
			//string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

			//var result = Arr
			//	.OrderBy(w => w.Length)
			//	.ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}

			#endregion

			#region EX13
			//string[] Arr = { "bike", "nine", "piano", "milk", "pipe", "mind" };

			//var result = Arr
			//	.Where(w => w.Length > 1 && w[1] == 'i')
			//	.Reverse();

			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}
			#endregion

			#endregion

			#region Session02

			#region EX01
			//// 1. Get top 3 most expensive products
			//var result = ProductList.OrderByDescending(p => p.UnitPrice)
			//                           .Take(3);
			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}

			#endregion

			#region EX02
			//// 2. show page 2 of products, with page size = 5
			//var result = ProductList.Skip(5)
			//						.Take(5);

			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}
			#endregion

			#region EX03
			// 3. Take products from the list as long as Their UnitPrice is less than $25(list is ordered by price).
			//var result = ProductList.TakeWhile(p => p.UnitPrice < 25);

			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}
			#endregion

			#region EX04
			// 4. Check if ALL products in the "Seafood" category are in stock
			//var result = ProductList.Where(p => p.Category == "Seafood")
			//					.All(p => p.UnitsInStock > 0);

			//Console.WriteLine(result);
			#endregion

			#region EX05
			//// 5. Check if the ID list contains 9 int[] ids = { 3, 9, 13, 18 };
			//int[] ids = { 3, 9, 13, 18 };

			//var result = ids.Contains(9);

			//Console.WriteLine(result);
			#endregion

			#region EX06
			//// 6. Group all products by Category and print each group with itsproduct count.
			//var result = ProductList.GroupBy(p => p.Category);

			//foreach (var group in result)
			//{
			//	Console.WriteLine($"{group.Key} - Count: {group.Count()}");
			//}
			#endregion

			#region EX07
			//// 7. Group products by Category and project only product names per group
			//var result = ProductList.GroupBy(p => p.Category)
			//							  .Select(g => new
			//							  {
			//								  Category = g.Key,
			//								  Products = g.Select(p => p.ProductName)
			//							  });

			//foreach (var group in result)
			//{
			//	Console.WriteLine(group.Category);

			//	foreach (var name in group.Products)
			//		Console.WriteLine($"  {name}");
			//}

			#endregion

			#region EX08
			//// 8. Find all categories that have MORE THAN 3 products
			//var result = ProductList.GroupBy(p => p.Category)
			//							  .Where(g => g.Count() > 3)
			//							  .Select(g => g.Key);
			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}

			#endregion

			#region EX09
			//// 9. Using QUERY SYNTAX, group customers by Country, and for eachgroup select { Country, Count, TotalOrderValue }.
			//var result =from c in CustomerList
			//                     group c by c.Country into g
			//			select new
			//			{
			//				Country = g.Key,
			//				Count = g.Count(),
			//				TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
			//			};


			//foreach (var item in result)
			//{
			//	Console.WriteLine($"{item.Country} - {item.Count} - {item.TotalOrderValue}");
			//}
			#endregion

			#region EX10
			//// 10. Calculate the total number of units in stock across all produc/ts
			//var result = ProductList.Sum(p => p.UnitsInStock);

			//Console.WriteLine(result);
			#endregion

			#region EX11
			////11.Find the CHEAPEST and MOST EXPENSIVE product prices
			//var cheapest = ProductList.Min(p => p.UnitPrice);
			//var mostExpensive = ProductList.Max(p => p.UnitPrice);

			//Console.WriteLine($"Cheapest: {cheapest}");
			//Console.WriteLine($"Most Expensive: {mostExpensive}");
			#endregion

			#region EX12
			//// 12. Get a distinct list of all product categories
			var result = ProductList.Select(p => p.Category)
										  .Distinct();

			foreach (var item in result)
			{
				Console.WriteLine(item);
			}

			#endregion

			#region EX13
			//// 13. find product IDs that are in setA but NOT in setB
			//int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
			//int[] setB = { 3, 6, 9, 12, 15, 13 };

			//var result = setA.Except(setB);

			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}

			#endregion

			#region EX14
			//// 14. Find countries that appear in list1 but NOT in list2 (case -insensitive).
			//string[] list1 = { "Germany", "France", "UK", "Spain" };
			//string[] list2 = { "france", "SPAIN", "Italy" };

			//var result = list1
			//	.Except(list2, StringComparer.OrdinalIgnoreCase);

			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}
			#endregion

			#region EX15
			//// 15. Build a Dictionary<int, Product> keyed by ProductID. Then retrieve and print the product with ID = 18.
			//var dict = ProductList.ToDictionary(p => p.ProductID);

			//var product = dict[18];

			//Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
			#endregion

			#region EX16
			//// 16. Get the first product whose price is greater than $50.
			//var result = ProductList.First(p => p.UnitPrice > 50);

			//Console.WriteLine($"{result.ProductName} - {result.UnitPrice}");
			#endregion

			#region EX17
			//// 17. Try to get the first product with a price > $500. it returns null instead of throwing.
			//var result = ProductList.FirstOrDefault(p => p.UnitPrice > 500);

			//if (result != null)
			//	Console.WriteLine(result.ProductName);
			//else
			//	Console.WriteLine("No product found");
			#endregion

			#region EX18
			//		// 18. Generate a multiplication table row for 7
			//		var result = Enumerable.Range(1, 10)
			//.Select(n => $"7 x {n} = {7 * n}");

			//		foreach (var item in result)
			//		{
			//			Console.WriteLine(item);
			//		}
			#endregion

			#region EX19
			//		// 19. Generate even numbers between 1 and 30.
			//		var result = Enumerable.Range(1, 30)
			//.Where(n => n % 2 == 0);

			//		foreach (var item in result)
			//		{
			//			Console.WriteLine(item);
			//		}

			#endregion

			#region EX20
			//// 20. Concatenate the first 3 product names with the first 3 customer company names into a single sequence.
			//		var result = ProductList
			//.Select(p => p.ProductName)
			//.Take(3)
			//.Concat(
			//	CustomerList
			//	.Select(c => c.CompanyName)
			//	.Take(3)
			//);

			//		foreach (var item in result)
			//		{
			//			Console.WriteLine(item);
			//		}
			#endregion

			#region EX21
			//// 21. Pair each product with a customer (by position) and produce a string "ProductName sold to CompanyName".

			//		var result = ProductList
			//.Zip(CustomerList, (p, c) => $"{p.ProductName} sold to {c.CompanyName}");

			//		foreach (var item in result)
			//		{
			//			Console.WriteLine(item);
			//		}
			#endregion



			#endregion



		}
	}
}