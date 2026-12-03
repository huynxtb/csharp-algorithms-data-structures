# Radix Tree

## Introduction
A Radix Tree, also known as a Patricia Trie, is a space-optimized trie data structure that is used to store a dynamic set of strings. It allows for efficient retrieval, insertion, and deletion of strings while minimizing memory usage by storing common prefixes only once. This makes it particularly useful in applications like autocomplete systems, IP routing, and dictionary implementations.

## Usage
```csharp
RadixTree tree = new RadixTree();
tree.Insert("hello");
tree.Insert("helium");
bool exists = tree.Search("hello"); // returns true
exists = tree.Search("helium"); // returns true
exists = tree.Search("hell"); // returns false
tree.Delete("hello");
exists = tree.Search("hello"); // returns false
```

## Detailed Explanation
The Radix Tree implementation consists of a `RadixTreeNode` class that represents each node in the tree, containing a dictionary of child nodes and a boolean to indicate if the node marks the end of a word. The `RadixTree` class provides methods for inserting, searching, and deleting strings. During insertion, the algorithm checks for common prefixes and splits nodes as necessary to maintain the structure. Searching traverses the tree based on the characters of the string, while deletion removes nodes if they are no longer needed.

## Complexity Analysis
- **Insertion:** O(m), where m is the length of the string being inserted.
- **Search:** O(m), where m is the length of the string being searched.
- **Deletion:** O(m), where m is the length of the string being deleted.
- **Space Complexity:** O(n * k), where n is the number of strings and k is the average length of the strings.