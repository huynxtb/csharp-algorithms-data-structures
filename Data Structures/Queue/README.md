# Queue

## Introduction
A Queue is a linear data structure that follows the First In First Out (FIFO) principle. It is used when you need to maintain the order of elements and process them in the same order they were added. Common use cases include task scheduling, breadth-first search algorithms, and managing requests in a server.

## Usage
Here is a simple example of how to use the Queue class:
```csharp
Queue<int> queue = new Queue<int>();
queue.Enqueue(1);
queue.Enqueue(2);
queue.Enqueue(3);
int first = queue.Dequeue(); // returns 1
int peek = queue.Peek(); // returns 2
int count = queue.Count; // returns 2
queue.Clear(); // clears the queue
```

## Detailed Explanation
The Queue class is implemented using a dynamically resizing array. It maintains two pointers, `_head` and `_tail`, to track the front and back of the queue, respectively. When an item is added using `Enqueue`, it checks if the array needs to be resized. If so, it creates a new array with double the capacity and copies the elements over. The `Dequeue` method removes the item from the front of the queue and updates the `_head` pointer. The `Peek` method allows you to view the front item without removing it. The `Count` property returns the number of items in the queue, and `Clear` resets the queue.

## Complexity Analysis
- **Enqueue:** Amortized O(1) time complexity due to occasional resizing.
- **Dequeue:** O(1) time complexity as it simply updates pointers.
- **Peek:** O(1) time complexity as it accesses the front element.
- **Clear:** O(n) time complexity as it resets the array.
- **Space Complexity:** O(n) where n is the number of elements in the queue.