# Self-balancing Skip List

## 1. Introduction
A Skip List is a probabilistic data structure that allows for fast search, insertion, and deletion operations within a sorted collection of elements. It achieves logarithmic performance similar to balanced binary search trees (like AVL or Red-Black trees) by maintaining multiple layers of linked lists with increasingly sparse pointers. It is ideal when you need an ordered collection with concurrent or straightforward implementation characteristics without complex tree rotations.

## 2. Usage
```csharp
using System;

class Program
{
    static void Main()
    {
        SkipList<int> skipList = new SkipList<int>();

        skipList.Insert(10);
        skipList.Insert(20);
        skipList.Insert(5);

        bool found = skipList.Search(20); // returns true
        Console.WriteLine($"Found 20: {found}");

        bool deleted = skipList.Delete(10); // returns true
        Console.WriteLine($"Deleted 10: {deleted}");
        
        Console.WriteLine($"Count: {skipList.Count}"); // outputs 2
    }
}
```

## 3. Detailed Explanation
The Skip List consists of nodes that contain a value and an array of forward pointers. The height of each node's pointer array is determined probabilistically upon insertion using a coin-flip mechanism (controlled by a probability factor, typically 0.5). 

- **Search**: Traverses forward and downward across the levels, skipping large blocks of elements until the target value is found or determined to be absent.
- **Insertion**: Finds the appropriate insertion point at all levels via an update array, generates a random height for the new node, and splices it into the relevant forward pointers.
- **Deletion**: Locates the node, adjusts the forward pointers of the preceding nodes across all levels it participates in, and dynamically lowers the maximum active level if the top levels become empty.

## 4. Complexity Analysis
- **Time Complexity**:
  - Search: Average $O(\log n)$, Worst-case $O(n)$
  - Insertion: Average $O(\log n)$, Worst-case $O(n)$
  - Deletion: Average $O(\log n)$, Worst-case $O(n)$
- **Space Complexity**: $O(n)$ on average to store the nodes and their multi-level forward pointers.