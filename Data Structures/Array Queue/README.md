# Array Queue

## Introduction
The `ArrayQueue<T>` class implements a queue data structure using a dynamically-resizing array. It is useful when you need a first-in, first-out (FIFO) collection that can grow as needed. This implementation allows for efficient enqueue and dequeue operations while maintaining a low memory footprint.

## Usage
```csharp
ArrayQueue<int> queue = new ArrayQueue<int>();
queue.Enqueue(1);
queue.Enqueue(2);
int first = queue.Dequeue(); // first is 1
int next = queue.Peek(); // next is 2
int count = queue.Count; // count is 1
queue.Clear(); // clears the queue
```

## Detailed Explanation
The `ArrayQueue<T>` uses an array to store elements, with two pointers: `_head` for the front of the queue and `_tail` for the end. When an item is added, it is placed at the `_tail` index, and the `_tail` pointer is incremented. When an item is removed, it is taken from the `_head` index, and the `_head` pointer is incremented. The array resizes when it becomes full (doubling its size) or when it is one-quarter full (halving its size) to maintain efficiency.

## Complexity Analysis
- **Enqueue:** O(1) amortized time complexity (O(n) when resizing)
- **Dequeue:** O(1) time complexity
- **Peek:** O(1) time complexity
- **Clear:** O(n) time complexity
- **Space Complexity:** O(n) where n is the number of elements in the queue.