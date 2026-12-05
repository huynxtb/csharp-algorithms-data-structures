# Sorted List

## Introduction
A Sorted List is a data structure that maintains its elements in a sorted order at all times. It is useful when you need to frequently insert and remove elements while keeping them sorted, and when you need to access elements by index or search for specific elements efficiently.

## Usage
```csharp
SortedList<int> sortedList = new SortedList<int>();
sortedList.Insert(5);
sortedList.Insert(3);
sortedList.Insert(8);
Console.WriteLine(sortedList.Access(1)); // Outputs: 5
sortedList.Remove(3);
int index = sortedList.Search(8); // index will be 1
```

## Detailed Explanation
The `SortedList` class uses a dynamic array (List<T>) to store elements. The `Insert` method uses binary search to find the correct index for the new element, ensuring that the list remains sorted after insertion. The `Remove` method finds the index of the element to be removed and deletes it. The `Access` method retrieves an element by its index, and the `Search` method finds the index of a specific element. The implementation ensures that insertion and removal operations take O(n) time, while access is O(1) and search is O(log n).

## Complexity Analysis
- **Insertion:** O(n) in the worst case due to shifting elements.
- **Removal:** O(n) in the worst case due to shifting elements.
- **Access:** O(1) as it directly accesses the index.
- **Search:** O(log n) due to binary search for finding the index.