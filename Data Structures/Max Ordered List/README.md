# Max Ordered List

## Introduction
The Max Ordered List is a data structure designed to maintain a dynamically ordered collection of elements in descending order. It is particularly useful when you need to frequently insert elements while ensuring that the collection remains sorted, as well as when you need to check for the existence of elements or convert the collection into an array.

## Usage
Here is an example of how to use the Max Ordered List:
```csharp
MaxOrderedList<int> orderedList = new MaxOrderedList<int>();
orderedList.Insert(5);
orderedList.Insert(10);
orderedList.Insert(3);

Console.WriteLine(orderedList.Contains(10)); // True
Console.WriteLine(orderedList.Contains(1)); // False

orderedList.Remove(5);

int[] array = orderedList.ToArray(); // { 10, 3 }
```

## Detailed Explanation
The Max Ordered List uses a generic list to store elements. The `Insert` method uses binary search to find the correct index for the new element, ensuring that the list remains sorted in descending order. The `Remove` method allows for the deletion of specific elements, while `Contains` checks for the presence of an element. The `ToArray` method converts the internal list to an array for easier manipulation or access.

## Complexity Analysis
- **Insert:** O(n) in the worst case due to the need to shift elements, but O(log n) for finding the index using binary search.
- **Remove:** O(n) in the worst case due to the need to shift elements.
- **Contains:** O(n) in the worst case, as it may require a linear search.
- **ToArray:** O(n) as it creates a new array and copies elements over.
