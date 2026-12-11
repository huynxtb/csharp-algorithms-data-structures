# MaxQueue

## Introduction
MaxQueue is a specialized queue data structure that allows for efficient retrieval of the maximum element in constant time. It is particularly useful in scenarios where you need to maintain a sequence of elements and frequently query for the maximum value, such as in scheduling tasks or managing sliding windows in data streams.

## Usage
```csharp
MaxQueue maxQueue = new MaxQueue();
maxQueue.Enqueue(1);
maxQueue.Enqueue(3);
maxQueue.Enqueue(2);
Console.WriteLine(maxQueue.GetMax()); // Outputs: 3
Console.WriteLine(maxQueue.Dequeue()); // Outputs: 1
Console.WriteLine(maxQueue.GetMax()); // Outputs: 3
``` 

## Detailed Explanation
The MaxQueue class uses two main data structures: a standard queue to store the elements and a linked list to keep track of the maximum values. When an element is enqueued, it is added to the queue, and any elements in the maxList that are less than the new value are removed to maintain the order of maximum values. When dequeuing, if the dequeued value is the current maximum (the first element of maxList), it is also removed from maxList. This ensures that GetMax always retrieves the maximum value in constant time.

## Complexity Analysis
- **Enqueue:** O(1) on average, as we may need to remove elements from maxList, but this happens infrequently.
- **Dequeue:** O(1) since we only remove from the front of the queue and potentially from the front of maxList.
- **GetMax:** O(1) because we directly access the first element of maxList.
- **Space Complexity:** O(n) where n is the number of elements in the queue, as we store all elements in both the queue and maxList.