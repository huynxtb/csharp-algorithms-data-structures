using System;
using System.Collections.Generic;

public class SortedList<T> where T : IComparable<T>
{
    private List<T> items;

    public SortedList()
    {
        items = new List<T>();
    }

    public void Insert(T item)
    {
        int index = items.BinarySearch(item);
        if (index < 0)
        {
            index = ~index; // Get the index where the item should be inserted
        }
        items.Insert(index, item);
    }

    public void Remove(T item)
    {
        int index = items.IndexOf(item);
        if (index >= 0)
        {
            items.RemoveAt(index);
        }
    }

    public T Access(int index)
    {
        if (index < 0 || index >= items.Count)
        {
            throw new ArgumentOutOfRangeException("Index is out of range.");
        }
        return items[index];
    }

    public int Search(T item)
    {
        int index = items.IndexOf(item);
        return index;
    }

    public int Count
    {
        get { return items.Count; }
    }
}