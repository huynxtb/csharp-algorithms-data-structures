using System;
using System.Collections.Generic;

/// <summary>
/// Represents a node in the Randomized Binary Search Tree.
/// </summary>
/// <typeparam name="T">The type of the value stored in the node. Must be comparable.</typeparam>
public class RandomizedBSTNode<T> where T : IComparable<T>
{
    /// <summary>
    /// The value stored in this node.
    /// </summary>
    public T Value { get; set; }

    /// <summary>
    /// The left child of this node.
    /// </summary>
    public RandomizedBSTNode<T> Left { get; set; }

    /// <summary>
    /// The right child of this node.
    /// </summary>
    public RandomizedBSTNode<T> Right { get; set; }

    /// <summary>
    /// The size of the subtree rooted at this node (including itself).
    /// </summary>
    public int Size { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RandomizedBSTNode{T}"/> class.
    /// </summary>
    /// <param name="value">The value to store in the node.</param>
    public RandomizedBSTNode(T value)
    {
        Value = value;
        Left = null;
        Right = null;
        Size = 1;
    }
}

/// <summary>
/// Implements a Randomized Binary Search Tree (RBST) for managing a dynamic set of numbers.
/// This data structure maintains balance probabilistically, ensuring O(log n) expected time complexity
/// for insertion, deletion, and search operations.
/// </summary>
/// <typeparam name="T">The type of the values stored in the tree. Must be comparable.</typeparam>
public class RandomizedBST<T> where T : IComparable<T>
{
    private RandomizedBSTNode<T> root;
    private Random random;

    /// <summary>
    /// Gets the number of elements in the tree.
    /// </summary>
    public int Count => root == null ? 0 : root.Size;

    /// <summary>
    /// Initializes a new instance of the <see cref="RandomizedBST{T}"/> class.
    /// </summary>
    public RandomizedBST()
    {
        root = null;
        random = new Random();
    }

    /// <summary>
    /// Inserts a new value into the tree.
    /// If the value already exists, it is not inserted again.
    /// </summary>
    /// <param name="value">The value to insert.</param>
    public void Insert(T value)
    {
        root = Insert(root, value);
    }

    /// <summary>
    /// Recursive helper method for insertion.
    /// </summary>
    /// <param name="node">The current node being considered.</param>
    /// <param name="value">The value to insert.</param>
    /// <returns>The new root of the subtree after insertion.</returns>
    private RandomizedBSTNode<T> Insert(RandomizedBSTNode<T> node, T value)
    {
        // If the current node is null, create a new node with the value.
        if (node == null)
        {
            return new RandomizedBSTNode<T>(value);
        }

        // Compare the value to be inserted with the current node's value.
        int cmp = value.CompareTo(node.Value);

        if (cmp < 0)
        {
            // If the value is smaller, insert into the left subtree.
            node.Left = Insert(node.Left, value);
            // After insertion, potentially rotate to maintain randomized property.
            if (random.Next(node.Size + 1) == 0) // Probability 1/(size+1)
            {
                node = RotateRight(node);
            }
        }
        else if (cmp > 0)
        {
            // If the value is larger, insert into the right subtree.
            node.Right = Insert(node.Right, value);
            // After insertion, potentially rotate to maintain randomized property.
            if (random.Next(node.Size + 1) == 0) // Probability 1/(size+1)
            {
                node = RotateLeft(node);
            }
        }
        // If cmp == 0, the value already exists, do nothing.

        // Update the size of the current node.
        node.Size = 1 + Size(node.Left) + Size(node.Right);
        return node;
    }

    /// <summary>
    /// Deletes a value from the tree.
    /// If the value is not found, the tree remains unchanged.
    /// </summary>
    /// <param name="value">The value to delete.</param>
    public void Delete(T value)
    {
        root = Delete(root, value);
    }

    /// <summary>
    /// Recursive helper method for deletion.
    /// </summary>
    /// <param name="node">The current node being considered.</param>
    /// <param name="value">The value to delete.</param>
    /// <returns>The new root of the subtree after deletion.</returns>
    private RandomizedBSTNode<T> Delete(RandomizedBSTNode<T> node, T value)
    {
        if (node == null)
        {
            return null; // Value not found.
        }

        int cmp = value.CompareTo(node.Value);

        if (cmp < 0)
        {
            // Value to delete is in the left subtree.
            node.Left = Delete(node.Left, value);
        }
        else if (cmp > 0)
        {
            // Value to delete is in the right subtree.
            node.Right = Delete(node.Right, value);
        }
        else
        {
            // Found the node to delete.
            // Case 1: Node has no children.
            if (node.Left == null && node.Right == null)
            {
                return null;
            }
            // Case 2: Node has only a left child.
            else if (node.Right == null)
            {
                return node.Left;
            }
            // Case 3: Node has only a right child.
            else if (node.Left == null)
            {
                return node.Right;
            }
            // Case 4: Node has both children.
            else
            {
                // To maintain the BST property, we need to replace the node with its successor
                // or predecessor. In RBST, we can use a randomized approach.
                // We randomly choose to split the node into its left and right subtrees.
                // This is achieved by rotating the node until it becomes the root of its subtree,
                // and then deciding whether to keep the left or right subtree based on a random choice.
                // A simpler and more common approach for deletion in RBST is to use treaps' merge/split logic,
                // or to rotate the node to be deleted down to a leaf using random rotations.
                // For simplicity and to adhere to the randomized balancing concept, we'll use a randomized split.
                // We can also use the standard BST deletion by finding successor/predecessor.
                // Let's use the standard BST deletion by finding the minimum in the right subtree.
                RandomizedBSTNode<T> successor = FindMin(node.Right);
                node.Value = successor.Value;
                node.Right = Delete(node.Right, successor.Value);
            }
        }

        // Update the size of the current node.
        node.Size = 1 + Size(node.Left) + Size(node.Right);
        return node;
    }

    /// <summary>
    /// Searches for a value in the tree.
    /// </summary>
    /// <param name="value">The value to search for.</param>
    /// <returns>True if the value is found, false otherwise.</returns>
    public bool Search(T value)
    {
        return Search(root, value);
    }

    /// <summary>
    /// Recursive helper method for searching.
    /// </summary>
    /// <param name="node">The current node being considered.</param>
    /// <param name="value">The value to search for.</param>
    /// <returns>True if the value is found in the subtree, false otherwise.</returns>
    private bool Search(RandomizedBSTNode<T> node, T value)
    {
        if (node == null)
        {
            return false; // Value not found.
        }

        int cmp = value.CompareTo(node.Value);

        if (cmp < 0)
        {
            // Value might be in the left subtree.
            return Search(node.Left, value);
        }
        else if (cmp > 0)
        {
            // Value might be in the right subtree.
            return Search(node.Right, value);
        }
        else
        {
            // Value found.
            return true;
        }
    }

    /// <summary>
    /// Performs an in-order traversal of the tree, returning values in sorted order.
    /// </summary>
    /// <returns>A list of values in sorted order.</returns>
    public List<T> InOrderTraversal()
    {
        var result = new List<T>();
        InOrderTraversal(root, result);
        return result;
    }

    /// <summary>
    /// Recursive helper method for in-order traversal.
    /// </summary>
    /// <param name="node">The current node being considered.</param>
    /// <param name="result">The list to append values to.</param>
    private void InOrderTraversal(RandomizedBSTNode<T> node, List<T> result)
    {
        if (node == null)
        {
            return;
        }

        // Traverse left subtree.
        InOrderTraversal(node.Left, result);
        // Visit current node.
        result.Add(node.Value);
        // Traverse right subtree.
        InOrderTraversal(node.Right, result);
    }

    /// <summary>
    /// Gets the size of the subtree rooted at the given node.
    /// </summary>
    /// <param name="node">The root of the subtree.</param>
    /// <returns>The size of the subtree, or 0 if the node is null.</returns>
    private int Size(RandomizedBSTNode<T> node)
    {
        return node == null ? 0 : node.Size;
    }

    /// <summary>
    /// Performs a right rotation on the given node.
    /// This is used to maintain the randomized property of the tree.
    /// </summary>
    /// <param name="y">The node to rotate.</param>
    /// <returns>The new root of the rotated subtree.</returns>
    private RandomizedBSTNode<T> RotateRight(RandomizedBSTNode<T> y)
    {
        RandomizedBSTNode<T> x = y.Left;
        RandomizedBSTNode<T> T2 = x.Right;

        // Perform rotation
        x.Right = y;
        y.Left = T2;

        // Update sizes
        y.Size = 1 + Size(y.Left) + Size(y.Right);
        x.Size = 1 + Size(x.Left) + Size(x.Right);

        // Return new root
        return x;
    }

    /// <summary>
    /// Performs a left rotation on the given node.
    /// This is used to maintain the randomized property of the tree.
    /// </summary>
    /// <param name="x">The node to rotate.</param>
    /// <returns>The new root of the rotated subtree.</returns>
    private RandomizedBSTNode<T> RotateLeft(RandomizedBSTNode<T> x)
    {
        RandomizedBSTNode<T> y = x.Right;
        RandomizedBSTNode<T> T2 = y.Left;

        // Perform rotation
        y.Left = x;
        x.Right = T2;

        // Update sizes
        x.Size = 1 + Size(x.Left) + Size(x.Right);
        y.Size = 1 + Size(y.Left) + Size(y.Right);

        // Return new root
        return y;
    }

    /// <summary>
    /// Finds the node with the minimum value in the subtree rooted at the given node.
    /// </summary>
    /// <param name="node">The root of the subtree.</param>
    /// <returns>The node with the minimum value.</returns>
    private RandomizedBSTNode<T> FindMin(RandomizedBSTNode<T> node)
    {
        if (node == null)
        {
            return null;
        }
        while (node.Left != null)
        {
            node = node.Left;
        }
        return node;
    }
}