using System;
using System.Collections.Generic;

public class UnrolledLinkedList<T>
{
    private class Node
    {
        public T[] Elements;
        public int Count;
        public Node Next;

        public Node(int capacity)
        {
            Elements = new T[capacity];
            Count = 0;
            Next = null;
        }
    }

    private Node head;
    private int nodeCapacity;
    private int size;

    public UnrolledLinkedList(int capacity)
    {
        head = null;
        nodeCapacity = capacity;
        size = 0;
    }

    public void Insert(int index, T value)
    {
        if (index < 0 || index > size) throw new ArgumentOutOfRangeException();
        if (head == null || head.Count == nodeCapacity)
        {
            Node newNode = new Node(nodeCapacity);
            newNode.Elements[0] = value;
            newNode.Count = 1;
            newNode.Next = head;
            head = newNode;
        }
        else
        {
            Node current = head;
            int currentIndex = 0;
            while (current != null && currentIndex + current.Count <= index)
            {
                currentIndex += current.Count;
                current = current.Next;
            }
            if (current != null)
            {
                for (int i = current.Count; i > index - currentIndex; i--)
                {
                    current.Elements[i] = current.Elements[i - 1];
                }
                current.Elements[index - currentIndex] = value;
                current.Count++;
            }
        }
        size++;
    }

    public void Delete(int index)
    {
        if (index < 0 || index >= size) throw new ArgumentOutOfRangeException();
        Node current = head;
        int currentIndex = 0;
        while (current != null)
        {
            if (currentIndex + current.Count > index)
            {
                for (int i = index - currentIndex; i < current.Count - 1; i++)
                {
                    current.Elements[i] = current.Elements[i + 1];
                }
                current.Count--;
                if (current.Count == 0)
                {
                    // Remove empty node
                    if (current == head)
                    {
                        head = current.Next;
                    }
                    else
                    {
                        Node prev = head;
                        while (prev.Next != current) prev = prev.Next;
                        prev.Next = current.Next;
                    }
                }
                break;
            }
            currentIndex += current.Count;
            current = current.Next;
        }
        size--;
    }

    public T Get(int index)
    {
        if (index < 0 || index >= size) throw new ArgumentOutOfRangeException();
        Node current = head;
        int currentIndex = 0;
        while (current != null)
        {
            if (currentIndex + current.Count > index)
            {
                return current.Elements[index - currentIndex];
            }
            currentIndex += current.Count;
            current = current.Next;
        }
        throw new InvalidOperationException();
    }

    public void Update(int index, T value)
    {
        if (index < 0 || index >= size) throw new ArgumentOutOfRangeException();
        Node current = head;
        int currentIndex = 0;
        while (current != null)
        {
            if (currentIndex + current.Count > index)
            {
                current.Elements[index - currentIndex] = value;
                return;
            }
            currentIndex += current.Count;
            current = current.Next;
        }
        throw new InvalidOperationException();
    }

    public List<T> Traverse()
    {
        List<T> result = new List<T>();
        Node current = head;
        while (current != null)
        {
            for (int i = 0; i < current.Count; i++)
            {
                result.Add(current.Elements[i]);
            }
            current = current.Next;
        }
        return result;
    }
}