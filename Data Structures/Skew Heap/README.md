# Skew Heap

## Introduction

The Skew Heap is a self-adjusting form of a leftist heap. It is a binary tree-based data structure that supports efficient merging of two heaps, insertion of new elements, and deletion of the minimum element. Skew heaps are particularly useful when merge operations are frequent, as they achieve amortized logarithmic time complexity for these operations without requiring explicit rank or null path length maintenance, unlike leftist heaps.

When to use a Skew Heap:
*   When you need a priority queue that supports efficient merging of two heaps.
*   When the number of merge operations is significant compared to other operations.
*   When simplicity of implementation is desired, as it avoids the complexity of maintaining explicit structural properties like in leftist heaps.

## Usage

Here's a C# example demonstrating how to use the `SkewHeap` class:

```csharp
using System;

public class SkewHeapExample
{
    public static void Main(string[] args)
    {
        // Create a new skew heap for integers
        var heap = new SkewHeap<int>();

        // Insert elements
        heap.Insert(10);
        heap.Insert(5);
        heap.Insert(15);
        heap.Insert(3);
        heap.Insert(8);

        Console.WriteLine("Heap after insertions:");
        // Note: SkewHeap doesn't expose an easy way to iterate or print all elements directly.
        // We can only access the minimum.
        Console.WriteLine($"Minimum element: {heap.PeekMin()}"); // Output: Minimum element: 3

        // Delete minimum element
        int min1 = heap.DeleteMin();
        Console.WriteLine($"Deleted minimum: {min1}"); // Output: Deleted minimum: 3
        Console.WriteLine($"New minimum element: {heap.PeekMin()}"); // Output: New minimum element: 5

        // Create another heap and merge
        var anotherHeap = new SkewHeap<int>();
        anotherHeap.Insert(1);
        anotherHeap.Insert(7);
        anotherHeap.Insert(2);

        Console.WriteLine("\nMerging heaps...");
        var mergedHeap = SkewHeap<int>.Merge(heap, anotherHeap);

        Console.WriteLine("Merged heap operations:");
        Console.WriteLine($"Minimum element in merged heap: {mergedHeap.PeekMin()}"); // Output: Minimum element in merged heap: 1

        while (!mergedHeap.IsEmpty)
        {
            Console.WriteLine($"Deleted: {mergedHeap.DeleteMin()}");
        }
        // Expected output for deletions:
        // Deleted: 1
        // Deleted: 2
        // Deleted: 5
        // Deleted: 7
        // Deleted: 8
        // Deleted: 10
        // Deleted: 15

        // Example of error handling
        try
        {
            var emptyHeap = new SkewHeap<double>();
            emptyHeap.DeleteMin();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"\nCaught expected exception: {ex.Message}");
        }
    }
}
