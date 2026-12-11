# Bounded Stack

## Introduction
A Bounded Stack is a stack data structure that has a maximum capacity. It is useful in scenarios where you want to limit the number of items stored, such as in memory-constrained environments or when implementing certain algorithms that require a fixed-size stack. This implementation ensures thread safety, allowing multiple threads to push and pop items without corrupting the stack's state.

## Usage
```csharp
var stack = new BoundedStack<int>(5);
stack.Push(1);
stack.Push(2);
int topItem = stack.Peek(); // Returns 2
int poppedItem = stack.Pop(); // Returns 2
bool isEmpty = stack.IsEmpty(); // Returns false
bool isFull = stack.IsFull(); // Returns false
```

## Detailed Explanation
The `BoundedStack` class uses an array to store the stack items and an integer to track the index of the top item. The `Push` method adds an item to the top of the stack, while the `Pop` method removes and returns the top item. The `Peek` method allows you to view the top item without removing it. The `IsEmpty` and `IsFull` methods check the current state of the stack. All methods are synchronized using a lock to ensure thread safety.

## Complexity Analysis
- **Push:** O(1) - Adding an item to the stack takes constant time.
- **Pop:** O(1) - Removing the top item also takes constant time.
- **Peek:** O(1) - Viewing the top item takes constant time.
- **IsEmpty:** O(1) - Checking if the stack is empty takes constant time.
- **IsFull:** O(1) - Checking if the stack is full takes constant time.

The space complexity is O(n), where n is the capacity of the stack.