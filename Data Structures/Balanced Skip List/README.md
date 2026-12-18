# Balanced Skip List

## Introduction
A Balanced Skip List is a probabilistic data structure that maintains a sorted collection of elements, allowing for efficient search, insertion, and deletion operations. It is particularly useful when you need a dynamic set with fast access times, similar to balanced trees but with simpler implementation and maintenance.

## Usage
```csharp
BalancedSkipList<int> skipList = new BalancedSkipList<int>(4);
skipList.Insert(3);
skipList.Insert(6);
skipList.Insert(7);
skipList.Insert(9);
skipList.Insert(12);
skipList.Insert(19);
skipList.Print(); // Output: 3 6 7 9 12 19 

skipList.Delete(6);
skipList.Print(); // Output: 3 7 9 12 19 

bool found = skipList.Search(9); // true
found = skipList.Search(6); // false
```

## Detailed Explanation
The `BalancedSkipList` class uses an array of nodes to represent multiple levels of linked lists. Each node contains a value and an array of forward pointers to nodes at the next level. The `Insert`, `Delete`, and `Search` methods navigate through these levels to perform their respective operations efficiently. The random level generation ensures that the skip list remains balanced, providing logarithmic time complexity for key operations.

## Complexity Analysis
- **Insertion:** O(log n) on average, O(n) in the worst case.
- **Deletion:** O(log n) on average, O(n) in the worst case.
- **Search:** O(log n) on average, O(n) in the worst case.
- **Space Complexity:** O(n) for storing n elements in the list.