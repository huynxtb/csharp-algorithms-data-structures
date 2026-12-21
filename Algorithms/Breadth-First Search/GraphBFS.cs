using System;
using System.Collections.Generic;

public class Graph
{
    private Dictionary<int, List<int>> adjacencyList;

    public Graph()
    {
        adjacencyList = new Dictionary<int, List<int>>();
    }

    public void AddVertex(int vertex)
    {
        if (!adjacencyList.ContainsKey(vertex))
        {
            adjacencyList[vertex] = new List<int>();
        }
    }

    public void AddEdge(int fromVertex, int toVertex)
    {
        if (!adjacencyList.ContainsKey(fromVertex))
        {
            AddVertex(fromVertex);
        }
        if (!adjacencyList.ContainsKey(toVertex))
        {
            AddVertex(toVertex);
        }
        adjacencyList[fromVertex].Add(toVertex);
    }

    public List<int> BFS(int startVertex)
    {
        List<int> visitedOrder = new List<int>();
        Queue<int> queue = new Queue<int>();
        HashSet<int> visited = new HashSet<int>();

        queue.Enqueue(startVertex);
        visited.Add(startVertex);

        while (queue.Count > 0)
        {
            int currentVertex = queue.Dequeue();
            visitedOrder.Add(currentVertex);

            foreach (int neighbor in adjacencyList[currentVertex])
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    queue.Enqueue(neighbor);
                }
            }
        }

        return visitedOrder;
    }
}