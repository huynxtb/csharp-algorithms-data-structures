# Eulerian Path Algorithm

## Introduction
The Eulerian Path Algorithm is used to find a path in a graph that visits every edge exactly once. It is applicable in scenarios such as routing, network design, and solving puzzles like the Seven Bridges of Königsberg. The algorithm can handle both directed and undirected graphs and is based on Hierholzer's algorithm.

## Usage
Here is a simple example of how to use the `EulerianPath` class:
```csharp
var graph = new Dictionary<int, List<int>>
{
    { 0, new List<int> { 1, 2 } },
    { 1, new List<int> { 0, 2 } },
    { 2, new List<int> { 0, 1, 3 } },
    { 3, new List<int> { 2 } }
};
var eulerianPath = new EulerianPath();
var path = eulerianPath.FindEulerianPath(graph);
// path will contain the Eulerian path as a list of vertices.
```

## Detailed Explanation
The algorithm starts by checking the degree of each vertex to determine if an Eulerian path or circuit exists. It counts vertices with odd degrees and identifies a starting vertex. Using a stack, it traverses the graph, removing edges as they are visited, and constructs the path in reverse order. Finally, it reverses the path to return the correct order.

## Complexity Analysis
- **Time Complexity:** O(E), where E is the number of edges in the graph, since each edge is visited once.
- **Space Complexity:** O(V + E), where V is the number of vertices, due to the storage of the graph and the path.