public class Queue<T> {
    private T[] _array;
    private int _head;
    private int _tail;
    private int _size;

    public Queue() {
        _array = new T[4];
        _head = 0;
        _tail = 0;
        _size = 0;
    }

    public void Enqueue(T item) {
        if (_size == _array.Length) {
            Resize();
        }
        _array[_tail] = item;
        _tail = (_tail + 1) % _array.Length;
        _size++;
    }

    public T Dequeue() {
        if (_size == 0) {
            throw new InvalidOperationException("Queue is empty.");
        }
        T item = _array[_head];
        _array[_head] = default(T);
        _head = (_head + 1) % _array.Length;
        _size--;
        return item;
    }

    public T Peek() {
        if (_size == 0) {
            throw new InvalidOperationException("Queue is empty.");
        }
        return _array[_head];
    }

    public int Count {
        get { return _size; }
    }

    public void Clear() {
        _array = new T[4];
        _head = 0;
        _tail = 0;
        _size = 0;
    }

    private void Resize() {
        int newCapacity = _array.Length * 2;
        T[] newArray = new T[newCapacity];
        for (int i = 0; i < _size; i++) {
            newArray[i] = _array[(_head + i) % _array.Length];
        }
        _array = newArray;
        _head = 0;
        _tail = _size;
    }
}