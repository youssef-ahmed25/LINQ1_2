using ASSLINQ;
using System.Linq;
using System.Security.Cryptography;
using static ASSLINQ.ListGenerators;
namespace LINQ1_2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region  LINQ - Restriction Operators
            //1
            //var result = ProductList.Where(p => p.UnitsInStock == 0);
            //2
            //var result = ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m);

            //3
            //string[] arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var shortN = arr.Where((n, i) => n.Length < i);
            //foreach (var name in shortN)
            //    Console.WriteLine(name);

            #endregion

            #region LINQ - Element Operators
            //1
            //var result = ProductList.First(p => p.UnitsInStock == 0);
            //Console.WriteLine(result);

            //2
            //var result = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(result);

            //3
            //int[] numbersArr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbersArr.Where(n => n > 5).Skip(1).First();
            //Console.WriteLine(result);
            #endregion

            #region LINQ - Aggregate Operators
            //1
            //int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var odd = arr.Count(n => n % 2 == 1);
            //Console.WriteLine($"odd count: {odd}");

            //2
            //var result = CustomerList
            //   .SelectMany(c => c.Orders.Select(o => c.CustomerName))
            //   .CountBy(c => c);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}


            //3
            //var result = ProductList.Where(p => p.UnitsInStock >= 0).
            //                                        GroupBy(p => p.Category)
            //                                       .Select(g => new
            //                                       {
            //                                           Category = g.Key,
            //                                           count = g.Count()
            //                                       });
            //foreach (var item in result)
            //    Console.WriteLine($"{item.Category}: {item.count}");

            //4
            //int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var t = arr.Sum();
            //Console.WriteLine($"total: {t}");

            //// 5
            string[] dictionary = File.ReadAllLines("dictionary_english.txt");
            //var c = dictionary.Sum(l => l.Length);
            //Console.WriteLine(c);

            //// 6
            //var x = dictionary.Min(l => l.Length);
            //Console.WriteLine(x);

            //// 7
            //var x = dictionary.Max(l => l.Length);
            //Console.WriteLine(x);

            //// 8
            //var avg = dictionary.Average(l => l.Length);
            //Console.WriteLine(avg);

            // 9
            //var result = ProductList.Where(p => p.UnitsInStock > 0).
            //                                        GroupBy(p => p.Category)
            //                                       .Select(g => new
            //                                       {
            //                                           Category = g.Key,
            //                                           count = g.Count()
            //                                       });
            //foreach (var item in result)
            //    Console.WriteLine($"{item.Category}: {item.count}");

            // 10
            //var result = ProductList.Where(p => p.UnitsInStock > 0).
            //                                        GroupBy(p => p.Category)
            //                                       .Select(g => new
            //                                       {
            //                                           Category = g.Key,
            //                                           min = g.Min(p => p.UnitPrice)
            //                                       });
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Category}: {item.min}");
            // }

            // 11
            //معرفتش


            //12
            //var result = ProductList.Where(p => p.UnitsInStock > 0).
            //                                        GroupBy(p => p.Category)
            //                                       .Select(g => new
            //                                       {
            //                                           Category = g.Key,
            //                                           max = g.Max(p => p.UnitPrice)
            //                                       });
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Category}: {item.max}");
            //}

            // 13
            //معرفتش



            // 14
            //var result = ProductList.Where(p => p.UnitsInStock > 0).
            //                                        GroupBy(p => p.Category)
            //                                       .Select(g => new
            //                                       {
            //                                           Category = g.Key,
            //                                           avg = g.Average(p => p.UnitPrice)
            //                                       });
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Category}: {item.avg}");
            //}

            #endregion

            #region LINQ - Set Operators

            //1
            //var result = ProductList.Select(p => p.Category).Distinct();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //2
            var result_product = ProductList.Select(p => p.ProductName[0]);
            var result_customer = CustomerList.Select(c => c.CustomerName[0]);
            //var result = result_product.Union(result_customer);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //3
            //var result = result_product.Intersect(result_customer);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //4
            //var result = result_product.Except(result_customer);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //5
            //معرفتش




            #endregion

            #region Partitioning Operators

            //1
            //var result = CustomerList.Where(c => c.Region == "WA")
            //                .Select(c => c.CustomerName).Take(3);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //2
            //var result = CustomerList.Where(c => c.Region == "WA")
            //                .SelectMany(c => c.Orders).Skip(2);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //3
            int[] num = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = num.TakeWhile((n, i) => n > i);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //4
            //var result2 = num.SkipWhile(n => n % 3 != 0);
            //foreach (var item in result2)
            //{
            //    Console.WriteLine(item);
            //}

            //5
            //var result3 = num.SkipWhile((n, i) => n >= i);
            //foreach (var item in result3)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Quantifiers

            //1
            //var result = dictionary.Any(w => w.Contains("ei"));
            //Console.WriteLine(result);

            //2
            //var po = ProductList.Any(p => p.UnitsInStock > 0);
            //Console.WriteLine(po);
            //Console.WriteLine("--------");
            //var result = ProductList.GroupBy(p => p.Category)
            //                       .Where(g => g.Any(p => p.UnitsInStock == 0));
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Key);
            //}

            //3    
            //var result = ProductList.GroupBy(p => p.Category)
            //                       .Where(g => g.All(p => p.UnitsInStock > 0));
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Key);
            //}
            #endregion

            #region Grouping Operators

            //1
            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            //var result = numbers.GroupBy(n => n % 5);
            //foreach (var x in result)
            //{
            //    Console.WriteLine($"remainder of {x.Key} div by 5:");
            //    foreach (var i in x)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}

            //2
            //var result = dictionary.GroupBy(w => w[0]).Take(3);
            //foreach (var group in result)
            //{
            //    Console.WriteLine($"letter:{group.Key}: {group.Count()} ");
            //}

            //3
            //string[] arr = { "from", "salt", "earn", "last", "near", "form" };
            //معرفتش

            #endregion

            #region Transformation Operators

            //1
            //var result = ProductList.Select(p => p.ProductName);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //2
            //string[] word = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var result = word.Select(w => new { up = w.ToUpper(), low = w.ToLower() });
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.up} : {item.low}");
            //}

            //3
            //var result = ProductList.Select(p => new { p.ProductName, p.Category, Price = p.UnitPrice });
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.ProductName} - {item.Category} - {item.Price} ");
            //}

            //4
            //int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = arr.Select((v, i) => new { value = v, match = (v == i) });
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.value} - {item.match}");
            //}

            #endregion
        }
    }
}
