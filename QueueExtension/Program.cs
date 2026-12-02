using System;

namespace QueueExtension;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("WEEK 2 LAB — CIRCULAR INTEGER QUEUE");

        IntQueue queue = new IntQueue(5);
        queue.Enqueue(10);
        queue.Enqueue(20);
        queue.Enqueue(30);

        Console.WriteLine("Queue contents: " + queue.GetContents());
        Console.WriteLine("Count: " + queue.Count());
        Console.WriteLine("Peek (front item): " + queue.Peek());
        Console.WriteLine("Dequeue: " + queue.Dequeue());
        Console.WriteLine("Contents after dequeue: " + queue.GetContents());

        // Add more items to demonstrate the circular queue reusing freed spaces.
        queue.Enqueue(40);
        queue.Enqueue(50);
        queue.Enqueue(60);

        Console.WriteLine("Contents after adding more items: " + queue.GetContents());
        Console.WriteLine("Count: " + queue.Count());
        Console.WriteLine("Is full: " + queue.IsFull());

        Console.WriteLine("Dequeue all items:");
        while (!queue.IsEmpty())
        {
            Console.WriteLine(queue.Dequeue());
        }

        Console.WriteLine("Is empty: " + queue.IsEmpty());
        Console.WriteLine("Count: " + queue.Count());
    }
}
