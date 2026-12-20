# Self-Balancing B-Tree

## Introduction
A B-Tree is a self-balancing tree data structure that maintains sorted data and allows searches, sequential access, insertions, and deletions in logarithmic time. It is particularly useful in databases and filesystems where large blocks of data are stored on disk.

## Usage
```csharp
BTree bTree = new BTree(3); // Create a B-Tree with minimum degree 3
bTree.Insert(10);
bTree.Insert(20);
bTree.Insert(5);
bTree.Delete(10);
List<int> sortedKeys = bTree.Traverse(); // Returns sorted list of keys
```

## Detailed Explanation
The B-Tree implementation consists of two classes: `BTreeNode` and `BTree`. The `BTreeNode` class represents each node in the B-Tree, containing keys, children, and a count of keys. The `BTree` class manages the overall structure, handling insertion, deletion, and traversal. Insertion and deletion operations ensure that the tree remains balanced by splitting or merging nodes as necessary.

## Complexity Analysis
- **Insertion:** O(log n)
- **Deletion:** O(log n)
- **Search:** O(log n)
- **Traversal:** O(n)
- **Space Complexity:** O(n)