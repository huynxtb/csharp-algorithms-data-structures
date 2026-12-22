using System;

public class PriorityQueue<T>
{
    private class QueueItem<TItem>
    {
        public TItem Item { get; set; }
        public int Priority { get; set; }
        public int InsertionOrder { get; set; } // To maintain FIFO for same priorities

        public QueueItem(TItem item, int priority, int insertionOrder)
        {
            Item = item;
            Priority = priority;
            InsertionOrder = insertionOrder;
        }
    }

    private QueueItem<T>[] _items;
    private int _count;
    private int _insertionCounter;
    private const int DefaultCapacity = 4;

    public PriorityQueue()
    {
        _items = new QueueItem<T>[DefaultCapacity];
        _count = 0;
        _insertionCounter = 0;
    }

    public void Enqueue(T item, int priority)
    {
        if (_count == _items.Length)
        {
            Resize(_items.Length * 2);
        }

        var newItem = new QueueItem<T>(item, priority, _insertionCounter++);

        int i = _count - 1;
        // Find the correct position to insert the new item based on priority and insertion order
        while (i >= 0 && (_items[i].Priority > newItem.Priority || (_items[i].Priority == newItem.Priority && _items[i].InsertionOrder > newItem.InsertionOrder)))
        {
            _items[i + 1] = _items[i];
            i--;
        }

        _items[i + 1] = newItem;
        _count++;
    }

    public T Dequeue()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Queue is empty.");
        }

        var itemToDequeue = _items[0].Item;
        // Shift elements to the left to fill the gap
        for (int i = 0; i < _count - 1; i++)
        {
            _items[i] = _items[i + 1];
        }
        _count--;
        _items[_count] = null; // Help GC

        if (_count > 0 && _count == _items.Length / 4)
        {
            Resize(_items.Length / 2);
        }

        return itemToDequeue;
    }

    public T Peek()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Queue is empty.");
        }
        return _items[0].Item;
    }

    public bool IsEmpty()
    {
        return _count == 0;
    }

    public int Count()
    {
        return _count;
    }

    private void Resize(int newCapacity)
    {
        var newArray = new QueueItem<T>[newCapacity];
        Array.Copy(_items, newArray, _count);
        _items = newArray;
    }
}