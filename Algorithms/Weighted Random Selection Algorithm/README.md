# Weighted Random Selection Algorithm

## Introduction
The Weighted Random Selection Algorithm is used to select an item from a list where each item has a different probability of being chosen based on its weight. This is particularly useful in scenarios like gaming, resource allocation, or any situation where certain options should be favored over others.

## Usage
To use the Weighted Random Selector, create an instance by passing a dictionary of items and their associated weights. Then, call the `Select` method to get a randomly selected item based on the weights.

```csharp
var weights = new Dictionary<string, int> {
    { "Item1", 1 },
    { "Item2", 3 },
    { "Item3", 2 }
};
var selector = new WeightedRandomSelector<string>(weights);
string selectedItem = selector.Select();
```

## Detailed Explanation
The implementation initializes with a dictionary of items and their weights. It calculates cumulative weights to facilitate efficient selection. The `Select` method generates a random number and uses binary search to find the corresponding item based on the cumulative weights. This ensures that the selection process is efficient and scales well with the number of items.

## Complexity Analysis
- **Initialization Time Complexity:** O(n), where n is the number of items, due to the cumulative weights calculation.
- **Selection Time Complexity:** O(log n) due to the binary search on cumulative weights.
- **Space Complexity:** O(n) for storing items and cumulative weights.