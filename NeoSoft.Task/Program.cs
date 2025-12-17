using NeoSoft;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Select a task to run:");
            Console.WriteLine("1. TaskOne - Process Fruits");
            Console.WriteLine("2. TaskThree - Find N-th Node from End");
            Console.WriteLine("3. TaskFour - Compare A and B");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    TaskOne.Run();
                    break;
                case "2":
                    TaskThree.Run();
                    break;
                case "3":
                    TaskFour.Run();
                    break;
                case "0":
                    Console.WriteLine("Exit");
                    return;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            Console.WriteLine("**************************************************************************");
        }
    }
}