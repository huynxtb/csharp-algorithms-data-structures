# Radix Heap

## Introduction
Radix Heap is a data structure that implements a priority queue with efficient insertion and extraction operations. It is particularly useful when dealing with dynamic sets of elements where priorities may change frequently. The Radix Heap allows for optimal performance in scenarios where both insertion and extraction of the minimum element are required.

## Usage
```csharp
RadixHeap<string> heap = new RadixHeap<string>();
heap.Insert("task1", 5);
heap.Insert("task2", 3);
string minTask = heap.ExtractMin(); // Returns "task2"
heap.DecreaseKey("task1", 2);
```

## Detailed Explanation
The Radix Heap consists of a collection of nodes, each containing a value and a priority. Nodes are organized in a circular doubly linked list. The `Insert` method adds a new node to the heap, while the `ExtractMin` method removes and returns the node with the lowest priority. The `DecreaseKey` method allows for updating the priority of an existing node, ensuring that the heap property is maintained. Error handling is included for operations on an empty heap and invalid priorities.

## Complexity Analysis
- **Insertion:** O(1) on average, as it involves adding a node to the list.
- **Extract Min:** O(1), since it only involves removing the head of the list.
- **Decrease Key:** O(n) in the worst case, as it may require searching through the list to find the node.
- **Space Complexity:** O(n), where n is the number of elements in the heap.