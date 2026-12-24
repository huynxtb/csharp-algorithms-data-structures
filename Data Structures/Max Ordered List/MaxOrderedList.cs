using System;
using System.Collections.Generic;

public class MaxOrderedList<T> where T : IComparable<T>
{
    private List<T> elements;

    public MaxOrderedList()
    {
        elements = new List<T>();
    }

    public void Insert(T item)
    {
        int index = elements.BinarySearch(item);
        if (index < 0)
            index = ~index;
        elements.Insert(index, item);
    }

    public bool Remove(T item)
    {
        return elements.Remove(item);
    }

    public bool Contains(T item)
    {
        return elements.Contains(item);
    }

    public T[] ToArray()
    {
        return elements.ToArray();
    }
}