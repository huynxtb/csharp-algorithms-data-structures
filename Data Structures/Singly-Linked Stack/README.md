# Singly-Linked Stack

## 1. Introduction
The Singly-Linked Stack is a linear data structure that follows the Last-In-First-Out (LIFO) principle, implemented using a singly-linked list as the underlying storage mechanism. Unlike array-based stacks, a linked stack does not require resizing or capacity management, making it ideal for scenarios where the maximum size is unknown or dynamically changing.

## 2. Usage
```csharp
SinglyLinkedStack<int> stack = new SinglyLinkedStack<int>();

// Push items onto the stack
stack.Push(10);
stack.Push(20);
stack.Push(30);

// Peek at the top item
int topItem = stack.Peek(); // Returns 30

// Pop items from the stack
int poppedItem = stack.Pop(); // Returns 30

// Check if empty
bool empty = stack.IsEmpty; // Returns false
```

## 3. Detailed Explanation
The data structure relies on a private nested `Node` class that holds the data and a reference to the next node in the chain. The stack itself maintains a `_top` reference pointing to the head of the linked list, which represents the top of the stack.
- **Push:** Creates a new node, points its `Next` reference to the current `_top`, and then updates `_top` to point to the new node.
- **Pop:** Retrieves the data from the node at `_top`, advances `_top` to the next node in the chain, and decrements the count.
- **Peek:** Returns the data at `_top` without altering the structure.

## 4. Complexity Analysis
- **Time Complexity:** 
  - `Push`: $O(1)$
  - `Pop`: $O(1)$
  - `Peek`: $O(1)$
  - `IsEmpty`: $O(1)$
- **Space Complexity:** $O(N)$, where $N$ is the number of elements currently stored in the stack, requiring memory overhead for node pointers.