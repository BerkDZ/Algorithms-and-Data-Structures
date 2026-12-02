using System;

namespace QueueExtension;

public class IntQueue
{
    private readonly int maxsize;
    private readonly int[] store;
    private int head = 0;
    private int tail = 0;
    private int numItems = 0;

    public IntQueue() : this(10)
    {
    }

    public IntQueue(int size)
    {
        if (size <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(size), "Queue size must be greater than zero");
        }

        maxsize = size;
        store = new int[maxsize];
    }

    public void Enqueue(int value)
    {
        if (IsFull())
        {
            throw new InvalidOperationException("Queue is full");
        }

        store[tail] = value;
        tail = (tail + 1) % maxsize;
        numItems++;
    }

    public int Dequeue()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Queue is empty");
        }

        int value = store[head];
        head = (head + 1) % maxsize;
        numItems--;
        return value;
    }

    public int Peek()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Queue is empty");
        }

        return store[head];
    }

    public bool IsEmpty()
    {
        return numItems == 0;
    }

    public bool IsFull()
    {
        return numItems == maxsize;
    }

    public int Count()
    {
        return numItems;
    }

    public string GetContents()
    {
        string contents = "";
        int position = head;

        for (int i = 0; i < numItems; i++)
        {
            contents += store[position];
            if (i < numItems - 1)
            {
                contents += " ";
            }
            position = (position + 1) % maxsize;
        }

        return contents;
    }
}
