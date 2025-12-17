using System;

namespace NeoSoft
{
    public class Node
    {
        public int Data { get; set; }
        public Node Next { get; set; }

        public Node(int data)
        {
            Data = data;
            Next = null;
        }
    }

    public class SinglyLinkedList
    {
        public Node Head { get; private set; }

        public void Insert(int value)
        {
            var newNode = new Node(value);
            if (Head == null)
            {
                Head = newNode;
                return;
            }

            var current = Head;
            while (current.Next != null)
            {
                current = current.Next;
            }

            current.Next = newNode;
        }

        public int GetNthFromEnd(int n)
        {
            if (n <= 0)
                throw new ArgumentException("N must be greater than zero.");

            var first = Head;
            var second = Head;

            for (int i = 0; i < n; i++)
            {
                if (first == null)
                    throw new ArgumentOutOfRangeException(nameof(n), "N is larger than the list length.");
                first = first.Next;
            }

            while (first != null)
            {
                first = first.Next;
                second = second.Next;
            }

            return second.Data;
        }
    }

    public class TaskThree
    {
        public static void Run()
        {
            var linkedList = new SinglyLinkedList();

            Console.Write("Enter the number of nodes: ");
            int nodeCount = int.Parse(Console.ReadLine());

            for (int i = 0; i < nodeCount; i++)
            {
                Console.Write($"Enter value for node {i + 1}: ");
                int value = int.Parse(Console.ReadLine());
                linkedList.Insert(value);
            }

            Console.Write("Enter N to find N-th node from end: ");
            int nFromEnd = int.Parse(Console.ReadLine());

            try
            {
                int result = linkedList.GetNthFromEnd(nFromEnd);
                Console.WriteLine($"{nFromEnd}-th node from the end is: {result}");
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Error: N is larger than the length of the list.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
