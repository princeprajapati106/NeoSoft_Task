using System;
using System.Collections.Generic;

namespace NeoSoft
{
    public class TaskOne
    {
        public static void Run()
        {
            List<string> firstFruitList = new List<string> { "mango", "banana", "orange", "banana" };
            List<string> secondFruitList = new List<string> { "apple", "mango", "watermelon" };

            var fruitCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var fruit in firstFruitList)
            {
                fruitCounts[fruit] = fruitCounts.TryGetValue(fruit, out var count) ? count + 1 : 1;
            }

            foreach (var fruit in secondFruitList)
            {
                fruitCounts[fruit] = fruitCounts.TryGetValue(fruit, out var count) ? count + 1 : 1;
            }

            var uniqueFruits = new List<string>();
            foreach (var entry in fruitCounts)
            {
                if (entry.Value == 1)
                    uniqueFruits.Add(entry.Key);
            }

            Console.WriteLine(string.Join(", ", uniqueFruits));
        }
    }
}
