using System;

namespace Week2Lab;

public class IntStack
{
    private readonly int maxsize;
    private int top = 0;
    private readonly int[] array;

    public IntStack() : this(10)
    {
    }

    // The default stack has 10 spaces, as in the worksheet.
    // A different size can be supplied for extensions such as palindrome checking.
    public IntStack(int size)
    {
        if (size <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(size), "Stack size must be greater than zero");
        }

        maxsize = size;
        array = new int[maxsize];
    }

    public void Push(int value)
    {
        if (IsFull())
        {
            throw new InvalidOperationException("Stack is full");
        }

        array[top++] = value;
    }

    public int Pop()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Stack is empty");
        }

        return array[--top];
    }

    public int Peek()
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

    // Exchanges the two values at the top of the stack.
    public void Exchange()
    {
        if (Count() < 2)
        {
            throw new InvalidOperationException("At least two values are needed to exchange");
        }

        int first = Pop();
        int second = Pop();
        Push(first);
        Push(second);
    }
}
