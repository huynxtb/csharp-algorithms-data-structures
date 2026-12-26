# Introduction
Depth-First Search (DFS) is a fundamental algorithm used for traversing or searching through tree or graph data structures. In the context of a binary tree, DFS explores as far down a branch as possible before backtracking. This implementation specifically tracks all paths from the root to each leaf node, which can be useful in various applications such as pathfinding and decision trees.

# Usage
```csharp
TreeNode root = new TreeNode(1);
root.Left = new TreeNode(2);
root.Right = new TreeNode(3);
root.Left.Left = new TreeNode(4);
root.Left.Right = new TreeNode(5);

BinaryTree tree = new BinaryTree();
List<List<int>> paths = tree.DepthFirstSearch(root);
foreach(var path in paths){
    Console.WriteLine(string.Join(" -> ", path));
}
```

# Detailed Explanation
The `BinaryTree` class contains the method `DepthFirstSearch`, which initializes the path collection process. The private method `DFSHelper` performs the actual depth-first traversal. It takes the current node, the current path being explored, and the list of paths found so far. If a leaf node is reached, the current path is added to the list of paths. The method uses backtracking to ensure all paths are explored by removing the last node from the current path before returning to the previous node.

# Complexity Analysis
- **Time Complexity:** O(N), where N is the number of nodes in the binary tree. Each node is visited once.
- **Space Complexity:** O(H), where H is the height of the tree. This is due to the recursion stack used during the DFS traversal.