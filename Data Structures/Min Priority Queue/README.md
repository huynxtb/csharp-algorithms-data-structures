# Min Priority Queue

## Introduction
A Min Priority Queue is an abstract data type that operates like a regular queue but assigns a priority to each element. In this implementation, lower numerical values have higher priority, meaning they are served before higher values. This data structure is useful in scenarios such as scheduling tasks, managing events, or implementing Dijkstra's algorithm for shortest paths.

## Usage
```csharp
var priorityQueue = new MinPriorityQueue<int>();
priorityQueue.Enqueue(5);
priorityQueue.Enqueue(3);
priorityQueue.Enqueue(8);

int highestPriority = priorityQueue.Dequeue(); // Returns 3
int nextHighest = priorityQueue.Peek(); // Returns 5
int count = priorityQueue.Count(); // Returns 2
bool isEmpty = priorityQueue.IsEmpty(); // Returns false
```

## Detailed Explanation
The `MinPriorityQueue<T>` class uses a list to maintain a Min-Heap structure. The `Enqueue` method adds an item to the end of the list and then calls `HeapifyUp` to maintain the heap property. The `Dequeue` method removes the root of the heap (the item with the highest priority), replaces it with the last item in the list, and calls `HeapifyDown` to restore the heap property. The `Peek` method allows you to view the highest priority item without removing it. The `Count` and `IsEmpty` methods provide information about the number of elements in the queue.

## Complexity Analysis
- **Enqueue:** O(log n) - In the worst case, the new element may need to be bubbled up through the height of the heap.
- **Dequeue:** O(log n) - The root element is removed and the last element is moved to the root, requiring a bubble down operation.
- **Peek:** O(1) - Returns the root element without modifying the heap.
- **Count:** O(1) - Simply returns the size of the underlying list.
- **IsEmpty:** O(1) - Checks if the list is empty.