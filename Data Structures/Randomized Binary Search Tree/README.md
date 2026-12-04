# Randomized Binary Search Tree (RBST)

## Introduction

The Randomized Binary Search Tree (RBST) is a dynamic data structure that manages a set of ordered elements. It is a variant of a standard Binary Search Tree (BST) that uses randomization to maintain a balanced structure. Unlike deterministic balanced BSTs (like AVL trees or Red-Black trees) which perform rotations based on specific height or color rules, RBSTs use random choices during insertion and deletion to probabilistically ensure that the tree remains balanced. This probabilistic balancing guarantees that operations such as insertion, deletion, and search have an expected time complexity of O(log n), where n is the number of elements in the tree.

RBSTs are particularly useful when you need a balanced BST but want a simpler implementation than those requiring complex balancing rules. The randomization ensures good average-case performance without the overhead of strict balancing checks at every step.

## Usage

Here's a C# code example demonstrating how to use the `RandomizedBST` class:

```csharp
using System;
using System.Collections.Generic;

public class Example
{
    public static void Main(string[] args)
    {
        // Create a new Randomized Binary Search Tree for integers.
        RandomizedBST<int> rbst = new RandomizedBST<int>();

        // Insert elements into the tree.
        Console.WriteLine("Inserting elements: 50, 30, 70, 20, 40, 60, 80");
        rbst.Insert(50);
        rbst.Insert(30);
        rbst.Insert(70);
        rbst.Insert(20);
        rbst.Insert(40);
        rbst.Insert(60);
        rbst.Insert(80);

        // Perform an in-order traversal to see the sorted elements.
        Console.WriteLine("In-order traversal:");
        List<int> sortedElements = rbst.InOrderTraversal();
        foreach (int element in sortedElements)
        {
            Console.Write(element + " ");
        }
        Console.WriteLine(); // Output: 20 30 40 50 60 70 80 

        // Search for elements.
        Console.WriteLine("Searching for 40: " + rbst.Search(40)); // Output: True
        Console.WriteLine("Searching for 90: " + rbst.Search(90)); // Output: False

        // Delete an element.
        Console.WriteLine("Deleting 30.");
        rbst.Delete(30);

        // Perform in-order traversal again to see the effect of deletion.
        Console.WriteLine("In-order traversal after deleting 30:");
        sortedElements = rbst.InOrderTraversal();
        foreach (int element in sortedElements)
        {
            Console.Write(element + " ");
        }
        Console.WriteLine(); // Output: 20 40 50 60 70 80 

        // Check the count of elements.
        Console.WriteLine("Current number of elements: " + rbst.Count);
    }
}
```

## Detailed Explanation

The `RandomizedBST<T>` class is implemented using a `RandomizedBSTNode<T>` structure. Each node stores a value, references to its left and right children, and the size of the subtree rooted at that node.

### Node Structure (`RandomizedBSTNode<T>`)

*   **`Value`**: The data stored in the node. It must implement `IComparable<T>` to allow for ordering.
*   **`Left`**: A reference to the left child node.
*   **`Right`**: A reference to the right child node.
*   **`Size`**: An integer representing the total number of nodes in the subtree rooted at this node (including itself). This is crucial for efficient size calculation and some balancing strategies.

### Core Operations:

1.  **Insertion (`Insert(T value)`):**
    *   The `Insert` method recursively traverses the tree to find the correct position for the new value, similar to a standard BST.
    *   If the value already exists, it's ignored.
    *   After inserting a new node, the method performs a probabilistic check. With a probability of `1 / (size + 1)` (where `size` is the size of the current subtree), it performs a random rotation (either left or right) to bring the newly inserted node closer to the root. This randomization helps to keep the tree balanced on average.
    *   The `Size` property of affected nodes is updated after insertion and rotations.

2.  **Deletion (`Delete(T value)`):**
    *   The `Delete` method first finds the node to be deleted.
    *   If the node is a leaf, it's simply removed.
    *   If the node has one child, it's replaced by its child.
    *   If the node has two children, its value is replaced by the value of its in-order successor (the smallest value in its right subtree). Then, the successor node (which has at most one child) is deleted from the right subtree.
    *   The `Size` property of affected nodes is updated.
    *   *Note*: While the core idea of RBST is randomized balancing, the deletion logic here uses a standard BST deletion approach (finding successor). More advanced RBST deletion strategies might involve randomized rotations to push the deleted node down or use treap-like merge/split operations, but the provided implementation prioritizes clarity and correctness for typical BST deletion.

3.  **Search (`Search(T value)`):**
    *   This method works exactly like a standard BST search. It traverses the tree, comparing the target value with the current node's value, and moves left or right accordingly.
    *   It returns `true` if the value is found and `false` otherwise.

4.  **In-Order Traversal (`InOrderTraversal()`):**
    *   This method performs a standard in-order traversal of the tree. It recursively visits the left subtree, then the current node, and then the right subtree.
    *   This process naturally retrieves all elements in ascending sorted order.

### Balancing Mechanism:

The key to the "randomized balancing" lies in the `Insert` method's probabilistic rotations. When a node is inserted, there's a chance it will be rotated upwards. The probability of rotation decreases as the subtree size increases. This ensures that taller subtrees are less likely to be further unbalanced by new insertions, leading to an expected logarithmic height.

### Edge Cases:

*   **Empty Tree**: The `Count` property correctly returns 0 for an empty tree. `Insert`, `Delete`, and `Search` methods handle `null` roots gracefully.
*   **Duplicate Values**: The `Insert` method does not insert duplicate values. If `value.CompareTo(node.Value)` is 0, the insertion is effectively skipped.
*   **Node Size**: The `Size` property is meticulously updated after insertions and deletions to reflect the current subtree size, which is important for the probabilistic balancing logic.

## Complexity Analysis

Let `n` be the number of nodes in the tree.

*   **Insertion (`Insert`)**: 
    *   **Time Complexity**: Expected O(log n). The search for the insertion point is O(log n). The probabilistic rotations ensure that the tree height remains logarithmic on average. In the worst case (extremely unlucky random choices), it could degrade to O(n), but this is highly improbable.
    *   **Space Complexity**: O(log n) expected for the recursion stack. O(n) in the worst case.

*   **Deletion (`Delete`)**: 
    *   **Time Complexity**: Expected O(log n). Finding the node and its successor takes O(log n). The update of sizes and potential rotations (if implemented more robustly for RBST deletion) also contribute to this expected complexity.
    *   **Space Complexity**: O(log n) expected for the recursion stack. O(n) in the worst case.

*   **Search (`Search`)**: 
    *   **Time Complexity**: Expected O(log n). This is because the tree is expected to be balanced.
    *   **Space Complexity**: O(log n) expected for the recursion stack. O(n) in the worst case.

*   **In-Order Traversal (`InOrderTraversal`)**: 
    *   **Time Complexity**: O(n). Every node must be visited exactly once.
    *   **Space Complexity**: O(n) to store the resulting list. O(log n) expected for the recursion stack (O(n) worst case).

*   **Space Complexity (Overall)**:
    *   O(n) to store the `n` nodes in the tree.
