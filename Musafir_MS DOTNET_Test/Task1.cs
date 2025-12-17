using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Musafir_MS_DOTNET_Test
{
    public class Task1
    {
        public static void Main(string[] args)
        {
            List<string> lst1 = new List<string>
        {
            "mango", "banana", "orange", "banana"
        };

            List<string> lst2 = new List<string>
        {
            "apple", "mango", "watermelon"
        };

            var combinedList = lst1.Concat(lst2).ToList();

            var groupedFruits = combinedList
                .GroupBy(fruit => fruit)
                .Select(group => new
                {
                    FruitName = group.Key,
                    Count = group.Count()
                });

            var res = groupedFruits
                .Where(g => g.Count == 1)
                .Select(p => p.FruitName)
                .ToList();

            Console.WriteLine(string.Join(", ", res));
        }
    }
}
