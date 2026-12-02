using System;

namespace Week2Lab;

public class BookStack
{
    private const int maxsize = 10;
    private int top = 0;
    private readonly Book[] array = new Book[maxsize];

    public void Push(Book value)
    {
        if (IsFull())
        {
            throw new InvalidOperationException("Stack is full");
        }

        if (value == null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        array[top++] = value;
    }

    public Book Pop()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Stack is empty");
        }

        top--;
        Book removedBook = array[top];
        array[top] = null;
        return removedBook;
    }

    public Book Peek()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Stack is empty");
        }

        return array[top - 1];
    }

    public bool IsEmpty()
    {
        return top == 0;
    }

    public bool IsFull()
    {
        return top == maxsize;
    }

    public int Count()
    {
        return top;
    }
}
