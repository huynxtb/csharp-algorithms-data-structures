# Circular Buffer

## Introduction
A Circular Buffer (or Ring Buffer) is a data structure that uses a single, fixed-size buffer as if it were connected end-to-end. It is particularly useful in scenarios where the data is produced and consumed at different rates, such as in streaming applications or producer-consumer problems.

## Usage
```csharp
var buffer = new CircularBuffer<int>(5);
buffer.Enqueue(1);
buffer.Enqueue(2);
buffer.Enqueue(3);
int item = buffer.Dequeue(); // item will be 1
int peekedItem = buffer.Peek(); // peekedItem will be 2
```

## Detailed Explanation
The CircularBuffer class maintains an array to store the elements and two pointers (head and tail) to track the start and end of the buffer. The `Enqueue` method adds an item to the buffer, and if the buffer is full, it throws an exception. The `Dequeue` method removes an item from the buffer, and if the buffer is empty, it also throws an exception. The `Peek` method allows you to view the next item to be dequeued without removing it. The buffer can be cleared, and it supports iteration over its elements in the order they were added.

## Complexity Analysis
- **Enqueue:** O(1) - Adding an item takes constant time.
- **Dequeue:** O(1) - Removing an item takes constant time.
- **Peek:** O(1) - Viewing the next item takes constant time.
- **Space Complexity:** O(n) - The space used is proportional to the capacity of the buffer.