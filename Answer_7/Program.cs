using System;

public class Stack
{
    // Node class for linked list
    private class Node
    {
        public int data;
        public Node next;

        public Node(int data)
        {
            this.data = data;
            this.next = null;
        }
    }

    private Node top; // top variable

    public Stack()
    {
        top = null;
    }

    // Push operation
    public void Push(int data)
    {
        Node newNode = new Node(data);
        newNode.next = top;
        top = newNode;
        Console.WriteLine($"{data} pushed to stack.");
    }

    // Pop operation
    public void Pop()
    {
        if (top == null)
        {
            Console.WriteLine("Stack Underflow. Cannot pop from an empty stack.");
            return;
        }

        Console.WriteLine($"{top.data} popped from stack.");
        top = top.next;
    }

    // Peek / Top operation
    public void Peek()
    {
        if (top == null)
        {
            Console.WriteLine("Stack is empty.");
        }
        else
        {
            Console.WriteLine($"Top element is: {top.data}");
        }
    }

    // Display stack elements
    public void Display()
    {
        if (top == null)
        {
            Console.WriteLine("Stack is empty.");
            return;
        }

        Node temp = top;
        Console.Write("Stack elements: ");
        while (temp != null)
        {
            Console.Write(temp.data + " ");
            temp = temp.next;
        }
        Console.WriteLine();
    }
}

// Test the Stack
class Program
{
    static void Main()
    {
        Stack stack = new Stack();

        stack.Push(10);
        stack.Push(20);
        stack.Push(30);

        stack.Display();  // 30 20 10

        stack.Peek();     // Top: 30
        stack.Pop();      // Pop 30
        stack.Display();  // 20 10
        stack.Peek();     // Top: 20
    }
}

