using LINQ.Models;
using static LINQ.DataSources.Source;

namespace LINQ
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Console.OutputEncoding = System.Text.Encoding.UTF8;

			// 1. Get top 3 most expensive products
			Console.WriteLine("--- Q1: Top 3 Most Expensive Products ---");
			var q1 = ProductList
				.OrderByDescending(p => p.UnitPrice)
				.Take(3);
			foreach (var p in q1)
				Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

			// 2. Show page 2 of products, with page size = 5
			Console.WriteLine("\n--- Q2: Page 2 (PageSize = 5) ---");
			int pageNumber = 2;
			int pageSize = 5;
			var q2 = ProductList
				.Skip((pageNumber - 1) * pageSize)
				.Take(pageSize);
			foreach (var p in q2)
				Console.WriteLine($"{p.ProductID} | {p.ProductName} | {p.UnitPrice}");

			// 3. Take products as long as UnitPrice < 25 (list ordered by price)
			Console.WriteLine("\n--- Q3: TakeWhile UnitPrice < 25 (Ordered by Price) ---");
			var q3 = ProductList
				.OrderBy(p => p.UnitPrice)
				.TakeWhile(p => p.UnitPrice < 25);
			foreach (var p in q3)
				Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

			// 4. Check if ALL products in "Seafood" are in stock
			Console.WriteLine("\n--- Q4: All Seafood in Stock ---");
			bool allSeafoodInStock = ProductList
				.Where(p => p.Category == "Seafood")
				.All(p => p.UnitsInStock > 0);
			Console.WriteLine(allSeafoodInStock);

			// 5. Check if the ID list contains 9
			Console.WriteLine("\n--- Q5: IDs contain 9 ---");
			int[] ids = { 3, 9, 13, 18 };
			bool contains9 = ids.Contains(9);
			Console.WriteLine(contains9);

			// 6. Group all products by Category and print each group with its product count
			Console.WriteLine("\n--- Q6: Group by Category + Count ---");
			var q6 = ProductList.GroupBy(p => p.Category);
			foreach (var group in q6)
				Console.WriteLine($"{group.Key}: {group.Count()}");

			// 7. Group products by Category and project only product names per group
			Console.WriteLine("\n--- Q7: Group by Category -> Product Names ---");
			var q7 = ProductList.GroupBy(
				p => p.Category,
				p => p.ProductName
			);
			foreach (var group in q7)
			{
				Console.WriteLine($"[{group.Key}]");
				foreach (var name in group)
					Console.WriteLine($"  - {name}");
			}

			// 8. Find all categories that have MORE THAN 3 products
			Console.WriteLine("\n--- Q8: Categories with > 3 Products ---");
			var q8 = ProductList
				.GroupBy(p => p.Category)
				.Where(g => g.Count() > 3)
				.Select(g => new { Category = g.Key, Count = g.Count() });
			foreach (var item in q8)
				Console.WriteLine($"{item.Category} ({item.Count})");

			// 9. Query syntax: group customers by Country -> { Country, Count, TotalOrderValue }
			// ملاحظة: غيّر o.Total لاسم خاصية قيمة الأوردر في كلاس Order عندك لو مختلف (مثلاً Total أو Amount)
			Console.WriteLine("\n--- Q9: Customers Grouped by Country (Query Syntax) ---");
			var q9 = from c in CustomerList
					 group c by c.Country into g
					 select new
					 {
						 Country = g.Key,
						 Count = g.Count(),
						 TotalOrderValue = g.Sum(cust => cust.Orders?.Sum(o => o.Total) ?? 0m)
					 };
			foreach (var item in q9)
				Console.WriteLine($"{item.Country} | Customers: {item.Count} | TotalOrderValue: {item.TotalOrderValue}");

			// 10. Total number of units in stock across all products
			Console.WriteLine("\n--- Q10: Total Units in Stock ---");
			int totalUnitsInStock = ProductList.Sum(p => p.UnitsInStock);
			Console.WriteLine(totalUnitsInStock);

			// 11. Find CHEAPEST and MOST EXPENSIVE product prices
			Console.WriteLine("\n--- Q11: Min & Max UnitPrice ---");
			decimal minPrice = ProductList.Min(p => p.UnitPrice);
			decimal maxPrice = ProductList.Max(p => p.UnitPrice);
			Console.WriteLine($"Cheapest: {minPrice} | Most Expensive: {maxPrice}");

			// 12. Distinct list of all product categories
			Console.WriteLine("\n--- Q12: Distinct Categories ---");
			var q12 = ProductList.Select(p => p.Category).Distinct();
			foreach (var cat in q12)
				Console.WriteLine(cat);

			// 13. Product IDs in setA but NOT in setB
			Console.WriteLine("\n--- Q13: setA Except setB ---");
			int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
			int[] setB = { 3, 6, 9, 12, 15, 13 };
			var q13 = setA.Except(setB);
			foreach (var id in q13)
				Console.WriteLine(id);

			// 14. Countries in list1 but NOT in list2 (case-insensitive)
			Console.WriteLine("\n--- Q14: list1 Except list2 (Case-Insensitive) ---");
			string[] list1 = { "Germany", "France", "UK", "Spain" };
			string[] list2 = { "france", "SPAIN", "Italy" };
			var q14 = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
			foreach (var country in q14)
				Console.WriteLine(country);

			// 15. Build Dictionary<int, Product> keyed by ProductID, retrieve & print ID = 18
			Console.WriteLine("\n--- Q15: Dictionary<int, Product> & ID = 18 ---");
			Dictionary<int, Product> productDict = ProductList.ToDictionary(p => p.ProductID);
			if (productDict.TryGetValue(18, out var prod18))
				Console.WriteLine($"{prod18.ProductID} - {prod18.ProductName} - {prod18.UnitPrice}");

			// 16. First product whose price > 50
			Console.WriteLine("\n--- Q16: First Product with Price > 50 ---");
			var q16 = ProductList.First(p => p.UnitPrice > 50);
			Console.WriteLine($"{q16.ProductName} - {q16.UnitPrice}");

			// 17. FirstOrDefault product with price > 500 (returns null instead of throwing)
			Console.WriteLine("\n--- Q17: FirstOrDefault Product with Price > 500 ---");
			var q17 = ProductList.FirstOrDefault(p => p.UnitPrice > 500);
			Console.WriteLine(q17 is null ? "null (No product > 500)" : $"{q17.ProductName} - {q17.UnitPrice}");

			// 18. Generate a multiplication table row for 7 (1 to 10 / 1 to 12)
			Console.WriteLine("\n--- Q18: Multiplication Table Row for 7 ---");
			var q18 = Enumerable.Range(1, 12).Select(i => 7 * i);
			Console.WriteLine(string.Join(", ", q18));

			// 19. Generate even numbers between 1 and 30
			Console.WriteLine("\n--- Q19: Even Numbers Between 1 and 30 ---");
			var q19 = Enumerable.Range(1, 30).Where(n => n % 2 == 0);
			Console.WriteLine(string.Join(", ", q19));

			// 20. Concatenate first 3 product names with first 3 customer company names
			Console.WriteLine("\n--- Q20: Concat First 3 Products & First 3 Companies ---");
			var q20 = ProductList
				.Take(3)
				.Select(p => p.ProductName)
				.Concat(CustomerList.Take(3).Select(c => c.CompanyName));
			foreach (var item in q20)
				Console.WriteLine(item);

			// 21. Zip each product with a customer (by position) -> "ProductName sold to CompanyName"
			Console.WriteLine("\n--- Q21: Zip Product & Customer ---");
			var q21 = ProductList.Zip(
				CustomerList,
				(p, c) => $"{p.ProductName} sold to {c.CompanyName}"
			);
			foreach (var line in q21)
				Console.WriteLine(line);
		}
	}
}