# Fisher-Yates Shuffle

## Introduction
The Fisher-Yates Shuffle, also known as the Knuth Shuffle, is an efficient algorithm for generating a random permutation of a finite sequence. It is widely used in applications where randomization is required, such as shuffling cards or randomizing the order of items in a list.

## Usage
To use the Fisher-Yates Shuffle, simply call the `Shuffle` method, passing in a list or array of any type. The elements will be shuffled in place.

```csharp
var numbers = new List<int> { 1, 2, 3, 4, 5 };
FisherYatesShuffle.Shuffle(numbers);
```

## Detailed Explanation
The algorithm works by iterating over the list from the last element to the second element. For each element, it generates a random index from the unshuffled portion of the list (including the current element). It then swaps the current element with the element at the random index. This process ensures that each permutation of the list is equally likely.

## Complexity Analysis
- **Time Complexity:** O(n), where n is the number of elements in the list. Each element is processed once.
- **Space Complexity:** O(1), as the shuffling is done in place and no additional data structures are used.