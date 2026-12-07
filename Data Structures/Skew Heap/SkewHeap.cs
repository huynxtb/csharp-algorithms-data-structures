using System;

/// <summary>
/// Represents a node in the Skew Heap.
/// </summary>
/// <typeparam name="T">The type of elements stored in the heap. Must be comparable.</typeparam>
internal class SkewHeapNode<T> where T : IComparable<T>
{
    public T Value { get; set; }
    public SkewHeapNode<T> Left { get; set; }
    public SkewHeapNode<T> Right { get; set; }

    public SkewHeapNode(T value)
    {
        Value = value;
        Left = null;
        Right = null;
    }
}

/// <summary>
/// Implements a Skew Heap, a self-adjusting form of a leftist heap.
/// It provides efficient merge, insert, and delete-min operations.
/// </summary>
/// <typeparam name="T">The type of elements stored in the heap. Must be comparable.</typeparam>
public class SkewHeap<T> where T : IComparable<T>
{
    private SkewHeapNode<T> root;

    /// <summary>
    /// Initializes a new instance of the <see cref="SkewHeap{T}"/> class.
    /// </summary>
    public SkewHeap()
    {
        root = null;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SkewHeap{T}"/> class with an initial element.
    /// </summary>
    /// <param name="initialValue">The initial value to insert into the heap.</param>
    public SkewHeap(T initialValue)
    {
        root = new SkewHeapNode<T>(initialValue);
    }

    /// <summary>
    /// Gets a value indicating whether the heap is empty.
    /// </summary>
    public bool IsEmpty => root == null;

    /// <summary>
    /// Inserts a new element into the skew heap.
    /// </summary>
    /// <param name="value">The value to insert.</param>
    public void Insert(T value)
    {
        var newNode = new SkewHeapNode<T>(value);
        root = Merge(root, newNode);
    }

    /// <summary>
    /// Removes and returns the minimum element from the skew heap.
    /// </summary>
    /// <returns>The minimum element in the heap.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the heap is empty.</exception>
    public T DeleteMin()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Cannot delete from an empty heap.");
        }

        T minValue = root.Value;
        root = Merge(root.Left, root.Right);
        return minValue;
    }

    /// <summary>
    /// Returns the minimum element in the skew heap without removing it.
    /// </summary>
    /// <returns>The minimum element in the heap.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the heap is empty.</exception>
    public T PeekMin()
    {
        if (IsEmpty)
        {
            throw new InvalidOperationException("Cannot peek at an empty heap.");
        }
        return root.Value;
    }

    /// <summary>
    /// Merges two skew heaps into a single skew heap.
    /// </summary>
    /// <param name="heap1">The first skew heap.</param>
    /// <param name="heap2">The second skew heap.</param>
    /// <returns>A new skew heap containing all elements from both input heaps.</returns>
    public static SkewHeap<T> Merge(SkewHeap<T> heap1, SkewHeap<T> heap2)
    {
        var mergedHeap = new SkewHeap<T>();
        mergedHeap.root = Merge(heap1.root, heap2.root);
        return mergedHeap;
    }

    /// <summary>
    /// Merges two skew heaps represented by their root nodes.
    /// This is the core recursive merge operation.
    /// </summary>
    /// <param name="node1">The root node of the first heap.</param>
    /// <param name="node2">The root node of the second heap.</param>
    /// <returns>The root node of the merged heap.</returns>
    private static SkewHeapNode<T> Merge(SkewHeapNode<T> node1, SkewHeapNode<T> node2)
    {
        if (node1 == null)
        {
            return node2;
        }
        if (node2 == null)
        {
            return node1;
        }

        // Ensure node1 has the smaller root value
        if (node1.Value.CompareTo(node2.Value) > 0)
        {
            // Swap node1 and node2
            var temp = node1;
            node1 = node2;
            node2 = temp;
        }

        // Recursively merge node2 with the right child of node1
        // and then swap the children of node1
        node1.Right = Merge(node1.Right, node2);
        SwapChildren(node1);

        return node1;
    }

    /// <summary>
    /// Swaps the left and right children of a given node.
    /// </summary>
    /// <param name="node">The node whose children are to be swapped.</param>
    private static void SwapChildren<TNode>(SkewHeapNode<TNode> node) where TNode : IComparable<TNode>
    {
        var temp = node.Left;
        node.Left = node.Right;
        node.Right = temp;
    }
}