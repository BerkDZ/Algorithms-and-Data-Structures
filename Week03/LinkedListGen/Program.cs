using System;

namespace LinkedListGen
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("WEEK 3 - GENERIC LINKED LIST");

            // Exercise 4 checkpoint: use the generic list with integers.
            LinkListGen<int> numbers = new LinkListGen<int>();
            numbers.AddToHead(2);
            numbers.AddToHead(8);
            numbers.AddToHead(5);

            Console.WriteLine("\nExercise 4 - LinkListGen<int>");
            Console.WriteLine("Items: " + numbers.DisplayList() + " (expected 5 8 2)");
            Console.WriteLine("Number of items: " + numbers.NumberOfItems() + " (expected 3)");
            Console.WriteLine("Is 8 present? " + numbers.IsPresentItem(8) + " (expected True)");
            Console.WriteLine("Is 99 present? " + numbers.IsPresentItem(99) + " (expected False)");

            // Exercise 4 checkpoint: use the same generic class with strings.
            LinkListGen<string> words = new LinkListGen<string>();
            words.AddToHead("Pear");
            words.AddToHead("Apple");
            words.AddToHead("Mango");

            Console.WriteLine("\nExercise 4 - LinkListGen<string>");
            Console.WriteLine("Items: " + words.DisplayItems() + " (expected Mango Apple Pear)");
            Console.WriteLine("Number of items: " + words.NumberOfItems() + " (expected 3)");
            Console.WriteLine("Is Apple present? " + words.IsPresentItem("Apple") + " (expected True)");

            // Exercise 5 Part A: append to an empty list and a non-empty list.
            LinkListGen<int> appended = new LinkListGen<int>();
            appended.AppendItem(10);
            appended.AppendItem(20);
            appended.AppendItem(30);
            Console.WriteLine("\nExercise 5A - AppendItem");
            Console.WriteLine("After appending 10, 20, 30: " + appended.DisplayList());

            // Exercise 5 Part B: remove matching values, including repeated values.
            LinkListGen<int> removable = new LinkListGen<int>();
            removable.AddToHead(4);
            removable.AddToHead(2);
            removable.AddToHead(4);
            removable.AddToHead(1);
            removable.AddToHead(4);
            Console.WriteLine("\nExercise 5B - RemoveItem");
            Console.WriteLine("Before removal: " + removable.DisplayList());
            Console.WriteLine("Removed 4? " + removable.RemoveItem(4) + " (expected True)");
            Console.WriteLine("After removal: " + removable.DisplayList() + " (expected 1 2)");
            Console.WriteLine("Removed 99? " + removable.RemoveItem(99) + " (expected False)");

            // Exercise 5 Part C: insert into an ascending list.
            LinkListGen<int> ordered = new LinkListGen<int>();
            ordered.InsertInOrder(5);
            ordered.InsertInOrder(2);
            ordered.InsertInOrder(8);
            ordered.InsertInOrder(5);
            ordered.InsertInOrder(1);
            Console.WriteLine("\nExercise 5C - InsertInOrder");
            Console.WriteLine("Ordered values: " + ordered.DisplayList() + " (expected 1 2 5 5 8)");

            Console.WriteLine("\nEnd of Week 3 generic linked-list tests.");
        }
    }
}
