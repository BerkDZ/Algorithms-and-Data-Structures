using System;

namespace Week3LinkedList
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("WEEK 3 - INTEGER LINKED LIST");

            // Exercise 1: quick check for Node.
            Node first = new Node(5);
            Console.WriteLine("\nExercise 1 - Node quick check");
            Console.WriteLine("First node data: " + first.Data + " (expected 5)");
            Console.WriteLine("Next is null: " + (first.Next == null) + " (expected True)");

            // Exercises 2 and 3: add to head, display, count and search.
            LinkList testList = new LinkList();
            testList.AddToHead(2);
            testList.AddToHead(8);
            testList.AddToHead(5);

            Console.WriteLine("\nExercises 2 and 3 - LinkList");
            Console.WriteLine("Items: " + testList.DisplayItems() + " (expected 5 8 2)");
            Console.WriteLine("Number of items: " + testList.NumberOfItems() + " (expected 3)");
            Console.WriteLine("Is 2 present? " + testList.IsPresent(2) + " (expected True)");
            Console.WriteLine("Is 99 present? " + testList.IsPresent(99) + " (expected False)");

            // Advanced challenge: partition the list around the value 5.
            LinkList partitionList = new LinkList();
            int[] values = { 3, 5, 8, 5, 10, 2, 1 };
            for (int i = 0; i < values.Length; i++)
            {
                partitionList.AddToHead(values[values.Length - 1 - i]);
            }

            Console.WriteLine("\nAdvanced challenge - partition around 5");
            Console.WriteLine("Before: " + partitionList.DisplayItems());
            partitionList.PartitionAround(5);
            Console.WriteLine("After:  " + partitionList.DisplayItems());
            Console.WriteLine("All values below 5 appear before values 5 or above.");

            Console.WriteLine("\nEnd of Week 3 integer linked-list tests.");
        }
    }
}
