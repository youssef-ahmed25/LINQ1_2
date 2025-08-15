using ASSLINQ;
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

            //var inStockOver3 = products.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m);
            //3
            //string[] arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            ////foreach (var Product in result)
            ////{
            ////    Console.WriteLine(Product);
            ////}

            //foreach (var item in shortNameDigits)
            //{
            //    Console.WriteLine($"{item.Name} - {item.Value}");
            //}
            #endregion

            #region LINQ - Element Operators
            //var result = ProductList.First(p=>p.UnitsInStock==0);
            //Console.WriteLine(result);
            //var result = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(result);
            //int[] numbersArr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbersArr.Where(n => n > 5).Skip(1).First();
            //Console.WriteLine(result); 
            #endregion

            #region LINQ - Aggregate Operators
            //int [] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var odd = arr.Count(n => n % 2 == 1);
            //var t = arr.Sum();
            ////Console.WriteLine($"Odd numbers count: {odd}");
            //Console.WriteLine($"total: {t}");
            //// 5
            //string[] dictWords = File.ReadAllLines("dictionary_english.txt");

            //// 5. Get the total number of characters of all words
            //var totalChars = dictWords.Sum(w => w.Length);

            //Console.WriteLine($"Total characters in dictionary: {totalChars}");

            //// 6
            //var shortestWordLength = dictWords.Min(w => w.Length);

            //// 7
            //var longestWordLength = dictWords.Max(w => w.Length);

            //// 8
            //var averageWordLength = dictWords.Average(w => w.Length);
            #endregion
        }
    }
}
