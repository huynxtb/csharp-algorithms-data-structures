using System;
using System.Collections.Generic;

public class RadixHeap<T>
{
    private class Node
    {
        public T Value;
        public int Priority;
        public Node Next;
        public Node Prev;
        public Node Child;
        public Node Parent;
        public int Degree;

        public Node(T value, int priority)
        {
            Value = value;
            Priority = priority;
            Next = null;
            Prev = null;
            Child = null;
            Parent = null;
            Degree = 0;
        }
    }

    private Node minNode;
    private int count;

    public RadixHeap()
    {
        minNode = null;
        count = 0;
    }

    public void Insert(T value, int priority)
    {
        if (priority < 0)
            throw new ArgumentException("Priority must be non-negative.");

        Node newNode = new Node(value, priority);
        if (minNode == null)
        {
            minNode = newNode;
        }
        else
        {
            if (priority < minNode.Priority)
                minNode = newNode;
            newNode.Next = minNode;
            newNode.Prev = minNode.Prev;
            minNode.Prev = newNode;
            if (newNode.Prev != null)
                newNode.Prev.Next = newNode;
        }
        count++;
    }

    public T ExtractMin()
    {
        if (minNode == null)
            throw new InvalidOperationException("Heap is empty.");

        Node min = minNode;
        if (minNode.Next != null)
        {
            minNode = minNode.Next;
            minNode.Prev = null;
        }
        else
        {
            minNode = null;
        }
        count--;
        return min.Value;
    }

    public bool IsEmpty()
    {
        return count == 0;
    }

    public void DecreaseKey(T value, int newPriority)
    {
        if (newPriority < 0)
            throw new ArgumentException("Priority must be non-negative.");

        Node current = minNode;
        while (current != null)
        {
            if (EqualityComparer<T>.Default.Equals(current.Value, value))
            {
                if (newPriority < current.Priority)
                {
                    current.Priority = newPriority;
                    if (newPriority < minNode.Priority)
                        minNode = current;
                }
                return;
            }
            current = current.Next;
        }
        throw new ArgumentException("Value not found in heap.");
    }
}