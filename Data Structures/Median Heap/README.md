# Median Heap

## Introduction
The Median Heap is a data structure that efficiently maintains a dynamic collection of numbers, allowing for the median to be computed in constant time. It utilizes two heaps: a max-heap for the lower half of the numbers and a min-heap for the upper half. This structure is particularly useful in scenarios where the median needs to be frequently updated as new numbers are added, such as in streaming data applications.

## Usage
```csharp
MedianHeap medianHeap = new MedianHeap();
medianHeap.Insert(1);
medianHeap.Insert(5);
medianHeap.Insert(2);
Console.WriteLine(medianHeap.GetMedian()); // Output: 2
medianHeap.Insert(3);
Console.WriteLine(medianHeap.GetMedian()); // Output: 2.5
```

## Detailed Explanation
The `MedianHeap` class maintains two heaps:
- `maxHeap`: A max-heap that stores the lower half of the numbers. The largest number in this heap is at the root.
- `minHeap`: A min-heap that stores the upper half of the numbers. The smallest number in this heap is at the root.

When a new number is inserted, it is first added to the `maxHeap`. If the largest number in `maxHeap` exceeds the smallest number in `minHeap`, the two heaps are adjusted to maintain the invariant that all elements in `maxHeap` are less than or equal to all elements in `minHeap`. The sizes of the heaps are also balanced to ensure that the difference in their sizes is at most one.

The median is computed based on the sizes of the heaps:
- If `maxHeap` has more elements, the median is the root of `maxHeap`.
- If both heaps are of equal size, the median is the average of the roots of both heaps.

## Complexity Analysis
- **Insertion:** O(log n) - Each insertion involves adding an element to a heap and possibly rebalancing the heaps.
- **GetMedian:** O(1) - Retrieving the median is done in constant time by checking the roots of the heaps.
- **Space Complexity:** O(n) - The space used is proportional to the number of elements stored in the heaps.