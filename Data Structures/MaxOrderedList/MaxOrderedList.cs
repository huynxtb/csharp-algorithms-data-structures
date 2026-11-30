using System;
using System.Collections.Generic;

public class MaxOrderedList {
    private List<int> list;

    public MaxOrderedList() {
        list = new List<int>();
    }

    public void Add(int value) {
        int index = list.BinarySearch(value);
        if (index < 0) {
            index = ~index; // Get the index where the value should be inserted
        }
        list.Insert(index, value);
    }

    public bool Remove(int value) {
        int index = list.IndexOf(value);
        if (index >= 0) {
            list.RemoveAt(index);
            return true;
        }
        return false;
    }

    public int GetMax() {
        if (list.Count == 0) {
            throw new InvalidOperationException("The list is empty.");
        }
        return list[list.Count - 1]; // The last element is the maximum in a sorted list
    }

    public bool Contains(int value) {
        return list.Contains(value);
    }
}