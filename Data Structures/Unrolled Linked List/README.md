# Unrolled Linked List

## Introduction
An Unrolled Linked List is a data structure that enhances cache performance and reduces memory overhead by storing multiple elements in each node. It is particularly useful when dealing with large datasets where frequent insertions and deletions are required, as it minimizes the overhead associated with traditional linked lists.

## Usage
```csharp
var list = new UnrolledLinkedList<int>(4); // Create an Unrolled Linked List with a capacity of 4 elements per node
list.Insert(0, 10); // Insert 10 at index 0
list.Insert(1, 20); // Insert 20 at index 1
list.Insert(1, 15); // Insert 15 at index 1
list.Update(1, 18); // Update index 1 to 18
int value = list.Get(1); // Get value at index 1
list.Delete(0); // Delete element at index 0
var elements = list.Traverse(); // Get all elements in order
```

## Detailed Explanation
The Unrolled Linked List consists of nodes, where each node contains an array of elements and a count of how many elements are currently stored in that node. The list supports operations such as insertion, deletion, retrieval, and updating of elements at specific indices. When a node reaches its capacity, a new node is created to accommodate additional elements. The traversal method allows for easy access to all elements in the list.

## Complexity Analysis
- **Insertion:** O(n) in the worst case, where n is the number of elements in the list, due to potential shifting of elements.
- **Deletion:** O(n) in the worst case, similar to insertion.
- **Get:** O(n) in the worst case, as it may require traversing multiple nodes.
- **Update:** O(n) in the worst case, similar to Get.
- **Traverse:** O(n), as it visits each element once.
- **Space Complexity:** O(n), where n is the number of elements in the list.