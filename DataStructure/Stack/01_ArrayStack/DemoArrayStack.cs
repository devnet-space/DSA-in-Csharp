namespace DataStructure.Stack._01_ArrayStack;

public class DemoArrayStack
{
    public static void Main()
    {
        ArrayStack<int> stack = new(5);
        stack.Push(10);
        stack.Push(20);
        stack.Push(30);
        stack.Push(40);
        stack.Push(50);
        Console.WriteLine("Stack Size: " + stack.Count);
        Console.WriteLine("Popped item: " + stack.Pop());
        Console.WriteLine("Popped item: " + stack.Pop());
        stack.Push(60);
        stack.Push(70);
        while (!stack.IsEmpty())
        {
            Console.WriteLine("Popped item: " + stack.Pop());
        }

        stack.Clear();
    }
}

