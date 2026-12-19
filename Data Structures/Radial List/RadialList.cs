public class RadialList<T> {
    private class Node {
        public T Value;
        public Node Next;
        public Node Prev;
        public Node(T value) {
            Value = value;
        }
    }

    private Node head;
    private Node tail;
    private int count;

    public RadialList() {
        head = null;
        tail = null;
        count = 0;
    }

    public void AddFirst(T item) {
        Node newNode = new Node(item);
        if (IsEmpty()) {
            head = newNode;
            tail = newNode;
            head.Next = head;
            head.Prev = head;
        } else {
            newNode.Next = head;
            newNode.Prev = tail;
            head.Prev = newNode;
            tail.Next = newNode;
            head = newNode;
        }
        count++;
    }

    public void AddLast(T item) {
        Node newNode = new Node(item);
        if (IsEmpty()) {
            head = newNode;
            tail = newNode;
            head.Next = head;
            head.Prev = head;
        } else {
            newNode.Next = head;
            newNode.Prev = tail;
            tail.Next = newNode;
            head.Prev = newNode;
            tail = newNode;
        }
        count++;
    }

    public T RemoveFirst() {
        if (IsEmpty()) throw new InvalidOperationException("List is empty.");
        T value = head.Value;
        if (head == tail) {
            head = null;
            tail = null;
        } else {
            head = head.Next;
            head.Prev = tail;
            tail.Next = head;
        }
        count--;
        return value;
    }

    public T RemoveLast() {
        if (IsEmpty()) throw new InvalidOperationException("List is empty.");
        T value = tail.Value;
        if (head == tail) {
            head = null;
            tail = null;
        } else {
            tail = tail.Prev;
            tail.Next = head;
            head.Prev = tail;
        }
        count--;
        return value;
    }

    public T GetFirst() {
        if (IsEmpty()) throw new InvalidOperationException("List is empty.");
        return head.Value;
    }

    public T GetLast() {
        if (IsEmpty()) throw new InvalidOperationException("List is empty.");
        return tail.Value;
    }

    public bool IsEmpty() {
        return count == 0;
    }
}