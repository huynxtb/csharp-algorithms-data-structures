# MaxOrderedList

## Introduction
`MaxOrderedList` is a data structure designed to maintain a list of integers in sorted order. It allows for efficient retrieval of the maximum element, as well as the ability to add and remove elements while preserving the order. This structure is particularly useful when you need to frequently access the maximum value in a dynamic list of integers.

## Usage
```csharp
MaxOrderedList maxList = new MaxOrderedList();
maxList.Add(5);
maxList.Add(3);
maxList.Add(8);
Console.WriteLine(maxList.GetMax()); // Outputs: 8
maxList.Remove(3);
Console.WriteLine(maxList.Contains(3)); // Outputs: False
```  

## Detailed Explanation
The `MaxOrderedList` class uses a `List<int>` to store integers in sorted order. The `Add` method uses binary search to find the correct index for insertion, ensuring that the list remains sorted. The `Remove` method finds the first occurrence of the specified integer and removes it. The `GetMax` method retrieves the last element of the list, which is the maximum value due to the sorted nature of the list. The `Contains` method checks for the presence of a value in the list.

## Complexity Analysis
- **Add(int value)**: O(n) in the worst case due to the insertion operation, but O(log n) for finding the index using binary search.
- **Remove(int value)**: O(n) in the worst case due to the removal operation.
- **GetMax()**: O(1) since it retrieves the last element.
- **Contains(int value)**: O(n) in the worst case due to the linear search in the list.