# Sparse Matrix Representation using Dictionary

## Introduction
The Sparse Matrix Representation using Dictionary is a data structure designed to efficiently store and manipulate large matrices that primarily contain zeros. It is particularly useful in scenarios where memory efficiency is crucial, such as in scientific computing and machine learning applications where matrices can be very large but mostly sparse.

## Usage
Here is a simple example of how to use the SparseMatrix class:
```csharp
SparseMatrix sparseMatrix = new SparseMatrix();
sparseMatrix.Insert(1, 2, 5);
sparseMatrix.Insert(3, 4, 10);
int value = sparseMatrix.Retrieve(1, 2); // returns 5
sparseMatrix.Delete(1, 2);
int count = sparseMatrix.NonZeroCount(); // returns 1
```

## Detailed Explanation
The SparseMatrix class uses a Dictionary to store non-zero elements of the matrix. The keys of the dictionary are tuples representing the (row, column) indices, and the values are the corresponding non-zero elements. The class provides methods to insert elements, retrieve elements, delete elements, and count the number of non-zero elements. When inserting an element, if the value is zero, it is not added to the dictionary. The retrieval method returns zero if the specified element is not present in the matrix. The delete method removes the element from the dictionary if it exists.

## Complexity Analysis
- **Insert:** O(1) on average, as dictionary operations are generally O(1).
- **Retrieve:** O(1) on average, as dictionary lookups are O(1).
- **Delete:** O(1) on average, as dictionary removals are O(1).
- **NonZeroCount:** O(1), since it simply returns the count of the dictionary entries.