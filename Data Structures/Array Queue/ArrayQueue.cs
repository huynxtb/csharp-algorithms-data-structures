using System;

public class ArrayQueue<T>
{
    private T[] _array;
    private int _head;
    private int _tail;
    private int _count;

    public ArrayQueue(int capacity = 4)
    {
        if (capacity < 1) throw new ArgumentOutOfRangeException("capacity");
        _array = new T[capacity];
        _head = 0;
        _tail = 0;
        _count = 0;
    }

    public void Enqueue(T item)
    {
        if (_count == _array.Length)
        {
            Resize(_array.Length * 2);
        }
        _array[_tail] = item;
        _tail = (_tail + 1) % _array.Length;
        _count++;
    }

    public T Dequeue()
    {
        if (_count == 0) throw new InvalidOperationException("Queue is empty.");
        T item = _array[_head];
        _array[_head] = default(T); // Clear the reference
        _head = (_head + 1) % _array.Length;
        _count--;
        if (_count > 0 && _count == _array.Length / 4)
        {
            Resize(_array.Length / 2);
        }
        return item;
    }

    public T Peek()
    {
        if (_count == 0) throw new InvalidOperationException("Queue is empty.");
        return _array[_head];
    }

    public int Count => _count;

    public void Clear()
    {
        Array.Clear(_array, 0, _array.Length);
        _head = 0;
        _tail = 0;
        _count = 0;
    }

    private void Resize(int newSize)
    {
        T[] newArray = new T[newSize];
        for (int i = 0; i < _count; i++)
        {
            newArray[i] = _array[(_head + i) % _array.Length];
        }
        _array = newArray;
        _head = 0;
        _tail = _count;
    }
}