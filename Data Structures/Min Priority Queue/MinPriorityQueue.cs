using System;
using System.Collections.Generic;

public class MinPriorityQueue<T> where T : IComparable<T>
{
    private List<T> heap;
    private IComparer<T> comparer;

    public MinPriorityQueue() : this(Comparer<T>.Default) {}

    public MinPriorityQueue(IComparer<T> comparer)
    {
        this.comparer = comparer;
        heap = new List<T>();
    }

    public void Enqueue(T item)
    {
        heap.Add(item);
        HeapifyUp(heap.Count - 1);
    }

    public T Dequeue()
    {
        if (IsEmpty()) throw new InvalidOperationException("The priority queue is empty.");
        T root = heap[0];
        heap[0] = heap[heap.Count - 1];
        heap.RemoveAt(heap.Count - 1);
        HeapifyDown(0);
        return root;
    }

    public T Peek()
    {
        if (IsEmpty()) throw new InvalidOperationException("The priority queue is empty.");
        return heap[0];
    }

    public int Count()
    {
        return heap.Count;
    }

    public bool IsEmpty()
    {
        return heap.Count == 0;
    }

    private void HeapifyUp(int index)
    {
        while (index > 0)
        {
            int parentIndex = (index - 1) / 2;
            if (comparer.Compare(heap[index], heap[parentIndex]) >= 0) break;
            Swap(index, parentIndex);
            index = parentIndex;
        }
    }

    private void HeapifyDown(int index)
    {
        int lastIndex = heap.Count - 1;
        while (index <= lastIndex)
        {
            int leftChildIndex = 2 * index + 1;
            int rightChildIndex = 2 * index + 2;
            int smallestIndex = index;

            if (leftChildIndex <= lastIndex && comparer.Compare(heap[leftChildIndex], heap[smallestIndex]) < 0)
                smallestIndex = leftChildIndex;

            if (rightChildIndex <= lastIndex && comparer.Compare(heap[rightChildIndex], heap[smallestIndex]) < 0)
                smallestIndex = rightChildIndex;

            if (smallestIndex == index) break;
            Swap(index, smallestIndex);
            index = smallestIndex;
        }
    }

    private void Swap(int indexA, int indexB)
    {
        T temp = heap[indexA];
        heap[indexA] = heap[indexB];
        heap[indexB] = temp;
    }
}