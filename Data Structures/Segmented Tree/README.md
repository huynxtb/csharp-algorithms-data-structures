# Segmented Tree

## Introduction
A Segmented Tree is a data structure that allows efficient querying and updating of elements in an array. It is particularly useful for range queries such as sum, minimum, or maximum over a specified interval. This structure is ideal when you need to perform multiple queries and updates on an array without having to rebuild the entire structure each time.

## Usage
```csharp
int[] input = { 1, 3, 5, 7, 9, 11 };
SegmentedTree st = new SegmentedTree(input);
int sum = st.Query(1, 3); // Returns the sum of elements from index 1 to 3
st.Update(1, 10); // Updates the element at index 1 to 10
int newSum = st.Query(1, 3); // Returns the updated sum
```

## Detailed Explanation
The Segmented Tree is built from the input array by recursively dividing the array into segments. Each node in the tree represents a segment of the array, storing the sum of that segment. The `Build` method initializes the tree, while the `Query` method allows for efficient range sum queries. The `Update` method modifies an element in the original array and updates the tree accordingly to reflect this change.

## Complexity Analysis
- **Construction Time:** O(n) where n is the number of elements in the input array.
- **Query Time:** O(log n) for range queries.
- **Update Time:** O(log n) for updating an element.
- **Space Complexity:** O(n) for storing the tree structure.