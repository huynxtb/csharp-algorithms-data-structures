# Hash Map

## Introduction
A Hash Map (or Hash Table) is a data structure that stores key-value pairs and allows for efficient retrieval, insertion, and deletion operations. It is particularly useful when you need to quickly access data based on a unique key.

## Usage
```csharp
HashMap<string,int> map=new HashMap<string,int>();
map.Add("one",1);
map.Add("two",2);
int value=map.Get("one"); // value will be 1
bool exists=map.ContainsKey("two"); // exists will be true
map.Remove("one"); // removes the key "one"
```

## Detailed Explanation
The Hash Map implementation uses an underlying array to store linked lists of nodes, where each node contains a key-value pair. When adding a new key-value pair, the hash code of the key is computed to determine the appropriate index in the array. If a collision occurs (i.e., multiple keys hash to the same index), the new key-value pair is added to the linked list at that index. The implementation also includes a resizing mechanism that doubles the size of the underlying array when the load factor exceeds 0.75, ensuring efficient space usage.

## Complexity Analysis
- **Add:** Average O(1), Worst O(n) (due to collisions)
- **Get:** Average O(1), Worst O(n) (due to collisions)
- **Remove:** Average O(1), Worst O(n) (due to collisions)
- **Space:** O(n) where n is the number of key-value pairs stored.