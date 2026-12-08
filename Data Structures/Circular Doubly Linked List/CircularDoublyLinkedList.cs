using System;
using System.Collections;
using System.Collections.Generic;

public class CircularDoublyLinkedList<T> : IEnumerable<T>
{
    private class Node
    {
        public T Value;
        public Node Next;
        public Node Prev;

        public Node(T value)
        {
            Value = value;
        }
    }

    private Node head;
    private Node tail;
    private int count;

    public CircularDoublyLinkedList()
    {
        head = null;
        tail = null;
        count = 0;
    }

    public void AddFirst(T value)
    {
        Node newNode = new Node(value);
        if (count == 0)
        {
            head = newNode;
            tail = newNode;
            head.Next = head;
            head.Prev = head;
        }
        else
        {
            newNode.Next = head;
            newNode.Prev = tail;
            head.Prev = newNode;
            tail.Next = newNode;
            head = newNode;
        }
        count++;
    }

    public void AddLast(T value)
    {
        Node newNode = new Node(value);
        if (count == 0)
        {
            head = newNode;
            tail = newNode;
            head.Next = head;
            head.Prev = head;
        }
        else
        {
            newNode.Next = head;
            newNode.Prev = tail;
            tail.Next = newNode;
            head.Prev = newNode;
            tail = newNode;
        }
        count++;
    }

    public T RemoveFirst()
    {
        if (count == 0) throw new InvalidOperationException("List is empty.");
        T value = head.Value;
        if (count == 1)
        {
            head = null;
            tail = null;
        }
        else
        {
            head = head.Next;
            head.Prev = tail;
            tail.Next = head;
        }
        count--;
        return value;
    }

    public T RemoveLast()
    {
        if (count == 0) throw new InvalidOperationException("List is empty.");
        T value = tail.Value;
        if (count == 1)
        {
            head = null;
            tail = null;
        }
        else
        {
            tail = tail.Prev;
            tail.Next = head;
            head.Prev = tail;
        }
        count--;
        return value;
    }

    public void Clear()
    {
        head = null;
        tail = null;
        count = 0;
    }

    public bool Contains(T value)
    {
        Node current = head;
        for (int i = 0; i < count; i++)
        {
            if (current.Value.Equals(value)) return true;
            current = current.Next;
        }
        return false;
    }

    public int Count => count;

    public IEnumerator<T> GetEnumerator()
    {
        Node current = head;
        for (int i = 0; i < count; i++)
        {
            yield return current.Value;
            current = current.Next;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}