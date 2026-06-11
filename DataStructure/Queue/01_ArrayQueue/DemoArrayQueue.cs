namespace DataStructure.Queue._01_ArrayQueue;

public class DemoArrayQueue
{
    public static void Main()
    {
        ArrayQueue<int> queue = new(5);

        queue.Enqueue(10);
        queue.Enqueue(20);
        queue.Enqueue(30);
        queue.Enqueue(40);
        queue.Enqueue(50);
        Console.WriteLine("Queue Size: " + queue.Count);
        Console.WriteLine("Dequeue item: " + queue.Dequeue());
        Console.WriteLine("Dequeue item: " + queue.Dequeue());
        queue.Enqueue(60);
        queue.Enqueue(70);

        while (!queue.IsEmpty())
        {
            Console.WriteLine("Dequeue item: " + queue.Dequeue());
        }

        queue.Clear();
    }
}
