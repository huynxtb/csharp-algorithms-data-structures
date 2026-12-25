using System;

public class SinglyLinkedStack<T>
{
    private class Node
    {
        public T Data;
        public Node Next;

        public Node(T data, Node next = null)
        {
            Data = data;
            Next = next;
        }
    }

    private Node _top;
    private int _count;

    public bool IsEmpty => _top == null;

    public int Count => _count;

    public void Push(T item)
    {
        _top = new Node(item, _top);
        _count++;
    }

    public T Pop()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("The stack is empty.");
        }

        T item = _top.Data;
        _top = _top.Next;
        _count--;
        return item;
    }

    public T Peek()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("The stack is empty.");
        }

        return _top.Data;
    }
}