namespace DataStructure.Queue._01_ArrayQueue;
/// <summary>
/// Fixed array implementation of standard queue data structure
/// </summary>
/// <typeparam name="T"></typeparam>
public class ArrayQueue<T>
{
    private int _front;
    private int _rear;
    private readonly T[] _queueArray;

    public ArrayQueue(int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        _queueArray = new T[size];
        _front = -1;
        _rear = -1;
    }

    /// <summary>
    /// Time Complexity: O(1)
    /// </summary>
    public int Count => IsEmpty() ? 0 : _rear - _front + 1;

    /// <summary>
    /// Time Complexity: O(1)
    /// </summary>
    public bool IsEmpty() => _front == -1;

    /// <summary>
    /// Time Complexity: O(1)
    /// </summary>
    public bool IsFull() => _rear == _queueArray.Length - 1;

    /// <summary>
    /// Time Complexity: O(1)
    /// </summary>
    public void Enqueue(T item)
    {
        if (IsFull())
            throw new InvalidOperationException("Queue is full");
        // if the queue is empty, set the front to 0 to read first element from the front of the queue
        if (IsEmpty())
            _front = 0;

        _rear++;
        _queueArray[_rear] = item;
    }

    /// <summary>
    /// Time Complexity: O(1)
    /// </summary>
    public T Dequeue()
    {
        if (IsEmpty()) throw new InvalidOperationException("Queue is empty.");

        var item = _queueArray[_front];
        _queueArray[_front] = default!; // Clear the reference for garbage collection

        // if the queue front reached to last element , it means after dequeue array will be empty so set the front and rear to default
        if (_rear == _front)
        {
            _front = -1;
            _rear = -1;
        }
        else
            _front++;

        return item;
    }

    /// <summary>
    /// Time Complexity: O(1)
    /// </summary>
    public T Peek()
    {
        if (IsEmpty()) throw new InvalidOperationException("Queue is empty.");
        return _queueArray[_front];
    }

    /// <summary>
    /// Time Complexity: O(n) as array will be iterated to clear the references
    /// </summary>
    public void Clear()
    {
        Array.Clear(_queueArray);
        _front = -1;
        _rear = -1;
    }
}