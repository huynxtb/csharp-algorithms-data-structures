# Circular Doubly Linked List

## Introduction
A Circular Doubly Linked List is a data structure that consists of nodes where each node contains a value and two pointers: one pointing to the next node and another pointing to the previous node. The list is circular, meaning the last node points back to the first node, and the first node points to the last node. This structure allows for efficient insertion and deletion of nodes from both ends.

## Usage
```csharp
var list = new CircularDoublyLinkedList<int>();
list.AddFirst(1);
list.AddLast(2);
list.AddFirst(0);
int first = list.RemoveFirst(); // Removes 0
int last = list.RemoveLast(); // Removes 2
bool containsOne = list.Contains(1); // true
list.Clear(); // Clears the list
```

## Detailed Explanation
The `CircularDoublyLinkedList` class contains a private nested `Node` class that represents each element in the list. The main class maintains references to the head and tail of the list and a count of the elements. The methods `AddFirst` and `AddLast` allow for adding elements to the front and back of the list, respectively, while `RemoveFirst` and `RemoveLast` remove elements from the front and back. The `Contains` method checks if a value exists in the list, and `Clear` resets the list.

## Complexity Analysis
- **AddFirst**: O(1)
- **AddLast**: O(1)
- **RemoveFirst**: O(1)
- **RemoveLast**: O(1)
- **Contains**: O(n)
- **Clear**: O(1)
- **Space Complexity**: O(n) for storing the nodes.