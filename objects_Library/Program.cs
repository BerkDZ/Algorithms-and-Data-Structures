using System;

namespace Week2Lab;

internal class Program
{
    private static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("WEEK 2 LAB — CLASSES AND STACKS");
            Console.WriteLine("1. Test Person, Book, Horror and polymorphism");
            Console.WriteLine("2. Test IntStack");
            Console.WriteLine("3. Test BookStack");
            Console.WriteLine("4. Check a palindrome");
            Console.WriteLine("5. Run the RPN calculator");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    TestClasses();
                    break;
                case "2":
                    TestIntStack();
                    break;
                case "3":
                    TestBookStack();
                    break;
                case "4":
                    TestPalindrome();
                    break;
                case "5":
                    RpnCalculator.Run();
                    break;
                case "0":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Please choose one of the displayed options.");
                    break;
            }
        }
    }

    private static void TestClasses()
    {
        Console.WriteLine();
        Console.WriteLine("PART A — CLASSES");

        Person firstPerson = new Person("Alex");
        Person secondPerson = new Person("Jordan");
        secondPerson.Age = 25;

        Console.WriteLine(firstPerson.Name + " is " + firstPerson.Age);
        Console.WriteLine(secondPerson.Name + " is " + secondPerson.Age);
        Console.WriteLine("Person comparison (Alex compared with Jordan): " + firstPerson.CompareTo(secondPerson));
        Console.WriteLine("A negative result means the first name sorts before the second.");
        Console.WriteLine("A zero result means the names are equal.");
        Console.WriteLine("A positive result means the first name sorts after the second.");

        Book[] books = new Book[3];
        books[0] = new Book(new Person("Herman Melville"), "Moby Dick");
        books[1] = new Horror("The Shining");
        books[2] = new Book(new Person("James Joyce"), "Ulysses");

        Console.WriteLine();
        Console.WriteLine("Books in the array:");
        foreach (Book book in books)
        {
            Console.WriteLine(book.Author.Name + " — " + book.Title);
        }

        Console.WriteLine();
        Console.WriteLine("Book summary:");
        books[1].GetSummary();

        Console.WriteLine("Book comparison (Moby Dick compared with The Shining): " + books[0].CompareTo(books[1]));
    }

    private static void TestIntStack()
    {
        Console.WriteLine();
        Console.WriteLine("PART B — INTEGER STACK");
        IntStack test = new IntStack();

        test.Push(10);
        test.Push(20);
        test.Push(30);
        Console.WriteLine("Count after three pushes: " + test.Count());
        Console.WriteLine("Pop returns: " + test.Pop());
        Console.WriteLine("Peek returns: " + test.Peek());
        Console.WriteLine("Count after pop: " + test.Count());

        test.Push(40);
        Console.WriteLine("Top before exchange: " + test.Peek());
        test.Exchange();
        Console.WriteLine("Top after exchange: " + test.Peek());
    }

    private static void TestBookStack()
    {
        Console.WriteLine();
        Console.WriteLine("PART B — BOOK STACK");

        Book[] books = new Book[3];
        books[0] = new Book(new Person("Herman Melville"), "Moby Dick");
        books[1] = new Horror("The Shining");
        books[2] = new Book(new Person("James Joyce"), "Ulysses");

        BookStack reading = new BookStack();
        reading.Push(books[0]);
        reading.Push(books[1]);
        reading.Push(books[2]);

        Console.WriteLine("Count: " + reading.Count());
        Console.WriteLine("Removed: " + reading.Pop().Title);
        Console.WriteLine("Next: " + reading.Peek().Title);
        Console.WriteLine("Count: " + reading.Count());
    }

    private static void TestPalindrome()
    {
        Console.WriteLine();
        Console.Write("Enter a word or phrase: ");
        string input = Console.ReadLine();

        if (PalindromeChecker.IsPalindrome(input))
        {
            Console.WriteLine("It is a palindrome.");
        }
        else
        {
            Console.WriteLine("It is not a palindrome.");
        }
    }
}
