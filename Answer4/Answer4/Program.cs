using System;

class Node
{
    public int data;
    public Node next;

    public Node(int data)
    {
        this.data = data;
        this.next = null;
    }
}

class Queue
{
    private Node front, rear;

    public Queue()
    {
        front = rear = null;
    }

    // Insert (Enqueue) operation
    public void Insert(int data)
    {
        Node newNode = new Node(data);

        // If queue is empty
        if (rear == null)
        {
            front = rear = newNode;
            return;
        }

        // Add at the end and update rear
        rear.next = newNode;
        rear = newNode;
    }

    // Delete (Dequeue) operation
    public void Delete()
    {
        if (front == null)
        {
            Console.WriteLine("Queue is empty, cannot delete");
            return;
        }

        // Move front to next node
        front = front.next;

        // If queue becomes empty
        if (front == null)
        {
            rear = null;
        }
    }

    // Display queue
    public void Display()
    {
        if (front == null)
        {
            Console.WriteLine("Queue is empty");
            return;
        }

        Node temp = front;
        Console.Write("Queue: ");
        while (temp != null)
        {
            Console.Write(temp.data + " ");
            temp = temp.next;
        }
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        Queue q = new Queue();

        q.Insert(10);
        q.Insert(20);
        q.Insert(30);
        q.Display();

        q.Delete();
        q.Display();

        q.Insert(40);
        q.Display();
    }
}

