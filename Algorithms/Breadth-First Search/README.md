# Introduction
Breadth-First Search (BFS) is an algorithm for traversing or searching tree or graph data structures. It starts at a selected node (the 'root' in trees) and explores all of its neighbors at the present depth prior to moving on to nodes at the next depth level. BFS is particularly useful for finding the shortest path in unweighted graphs.

# Usage
Here is an example of how to use the Graph class to perform a BFS traversal:
```csharp
Graph graph = new Graph();
graph.AddVertex(1);
graph.AddVertex(2);
graph.AddVertex(3);
graph.AddEdge(1, 2);
graph.AddEdge(1, 3);
graph.AddEdge(2, 3);

List<int> bfsResult = graph.BFS(1);
// bfsResult will contain the vertices in the order they were visited.
```

# Detailed Explanation
The Graph class maintains an adjacency list using a dictionary where each key is a vertex and the value is a list of adjacent vertices. The `AddVertex` method adds a vertex to the graph, while the `AddEdge` method creates a directed edge from one vertex to another. The `BFS` method implements the BFS algorithm using a queue to keep track of the vertices to visit next and a hash set to track visited vertices. It returns a list of vertices in the order they were visited.

# Complexity Analysis
- **Time Complexity:** O(V + E), where V is the number of vertices and E is the number of edges. Each vertex and edge is processed once.
- **Space Complexity:** O(V), as we need to store the visited vertices and the queue for BFS.