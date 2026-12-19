# Radial List

## Introduction
The Radial List is a circularly linked list that allows efficient addition and removal of elements from both ends. It is particularly useful when you need quick access to both the head and tail of the list, enabling operations such as insertion and deletion from both ends with O(1) time complexity.

## Usage
```csharp
RadialList<int> radialList = new RadialList<int>();
radialList.AddFirst(1);
radialList.AddLast(2);
int first = radialList.GetFirst(); // returns 1
int last = radialList.GetLast(); // returns 2
radialList.RemoveFirst(); // removes 1
radialList.RemoveLast(); // removes 2
```

## Detailed Explanation
The Radial List consists of nodes that hold a value and pointers to the next and previous nodes. The `AddFirst` and `AddLast` methods allow adding elements to the front and back of the list, respectively. The `RemoveFirst` and `RemoveLast` methods remove elements from the front and back. The `GetFirst` and `GetLast` methods retrieve the values at the head and tail without removing them. The `IsEmpty` method checks if the list contains any elements.

## Complexity Analysis
- **Time Complexity:**
  - `AddFirst`: O(1)
  - `AddLast`: O(1)
  - `RemoveFirst`: O(1)
  - `RemoveLast`: O(1)
  - `GetFirst`: O(1)
  - `GetLast`: O(1)
- **Space Complexity:** O(n), where n is the number of elements in the list.