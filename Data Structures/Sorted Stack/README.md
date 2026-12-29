# Sorted Stack

## Introduction
A Sorted Stack is a data structure that maintains its elements in sorted order, with the least element at the top. It is useful when you need to access the smallest element quickly while still utilizing stack operations. This implementation supports standard stack operations: push, pop, and peek, while ensuring that the stack remains sorted after each push operation.

## Usage
```csharp
SortedStack sortedStack = new SortedStack();
sortedStack.Push(5);
sortedStack.Push(1);
sortedStack.Push(3);
Console.WriteLine(sortedStack.Peek()); // Outputs: 1
Console.WriteLine(sortedStack.Pop());  // Outputs: 1
Console.WriteLine(sortedStack.Pop());  // Outputs: 3
```

## Detailed Explanation
The `SortedStack` class uses two stacks: `mainStack` to hold the sorted elements and `tempStack` to temporarily hold elements during the push operation. When a new element is pushed, the algorithm pops elements from `mainStack` to `tempStack` until it finds the correct position for the new element. After inserting the new element, it pushes all elements back from `tempStack` to `mainStack`, maintaining the sorted order.

## Complexity Analysis
- **Push Operation:** O(n) in the worst case, where n is the number of elements in the stack, as it may require moving all elements to maintain order.
- **Pop Operation:** O(1), as it simply removes the top element from the stack.
- **Peek Operation:** O(1), as it retrieves the top element without removing it.
- **Space Complexity:** O(n) for the auxiliary stack used during the push operation.