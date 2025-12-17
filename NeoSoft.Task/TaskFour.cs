using System;

namespace NeoSoft
{
    public class TaskFour
    {
        public string CompareValues(int valueA, int valueB)
        {
            string[] messages = { "B is greater", "A is greater" };
            return messages[Convert.ToInt32(valueA > valueB)];
        }

        public static void Run()
        {
            var task = new TaskFour();

            Console.Write("Enter value for A: ");
            int valueA = int.Parse(Console.ReadLine());

            Console.Write("Enter value for B: ");
            int valueB = int.Parse(Console.ReadLine());

            string result = task.CompareValues(valueA, valueB);
            Console.WriteLine(result);
        }
    }
}
