# Introduction
A Self-Balancing Red-Black Tree is a type of binary search tree that maintains balance through specific properties, ensuring that the tree remains approximately balanced during insertions and deletions. This guarantees O(log n) time complexity for search, insert, and delete operations, making it efficient for dynamic data sets.

# Usage
```csharp
RedBlackTree rbt = new RedBlackTree();
rbt.Insert(10);
rbt.Insert(20);
rbt.Insert(30);
rbt.Delete(20);
bool exists = rbt.Search(10);
var sortedValues = rbt.InOrder();
rbt.PrintTree();
```

# Detailed Explanation
The implementation consists of a Node class representing each node in the tree, which contains the value, color, and pointers to its left, right, and parent nodes. The RedBlackTree class manages the root and a sentinel node (TNULL) for easier handling of leaf nodes. The insertion and deletion methods maintain the red-black properties through rotations and recoloring. The tree can be traversed in order to retrieve sorted values, and the structure can be printed for visualization.

# Complexity Analysis
- **Insertion:** O(log n)
- **Deletion:** O(log n)
- **Search:** O(log n)
- **Space Complexity:** O(n) for storing nodes in the tree.