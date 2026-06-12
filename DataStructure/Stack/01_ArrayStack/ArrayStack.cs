namespace DataStructure.Stack._01_ArrayStack;

/// <summary>
/// Fixed array implementation of stack data structure
/// Copyright (c) 2026, Vikas Kumar. All rights reserved.
/// </summary>
/// <typeparam name="T"></typeparam>
public class ArrayStack<T>
{
    private int _top;
    private readonly T[] _stackArray;

    /// <summary>
    /// Time Complexity: O(1)
    /// </summary>
    public int Count => _top + 1;
    public ArrayStack(int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);

        _stackArray = new T[size];
        _top = -1;
    }

    /// <summary>
    /// Time Complexity: O(1)
    /// </summary>
    public bool IsEmpty()
    {
        return _top == -1;
    }

    /// <summary>
    /// Time Complexity: O(1)
    /// </summary>
    public bool IsFull()
    {
        return _top == _stackArray.Length - 1;
    }

    /// <summary>
    /// Time Complexity: O(1)
    /// </summary>
    public void Push(T item)
    {
        if (IsFull())
            throw new InvalidOperationException("Stack is full");

        // increasing the top index and adding the item to the stack array
        _stackArray[++_top] = item;
    }

    /// <summary>
    /// Time Complexity: O(1)
    /// </summary>
    public T Pop()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Stack is empty");
        }
        // returning the item at the top index and decreasing the top index
        T item = _stackArray[_top];
        _stackArray[_top] = default!; // clear the reference to the popped item
        _top--;

        return item;
    }

    /// <summary>
    /// Time Complexity: O(1)
    /// </summary>
    public T Peek()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Stack is empty");
        }
        return _stackArray[_top];
    }

    /// <summary>
    /// Time Complexity: O(n) as array will be iterated to clear the references
    /// </summary>
    public void Clear()
    {
        Array.Clear(_stackArray);
        _top = -1;
    }
}
