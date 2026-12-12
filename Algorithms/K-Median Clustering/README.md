# K-Median Clustering

## Introduction
The K-Median Clustering Algorithm is a method used to partition a set of data points into k clusters. The goal is to minimize the sum of distances from each point to its nearest cluster median. This algorithm is particularly useful in scenarios where the median is a more robust measure of central tendency than the mean, especially in the presence of outliers.

## Usage
To use the K-Median Clustering algorithm, instantiate the class with your data points and the desired number of clusters. Then, call the `Run` method with a distance metric function. Finally, retrieve the cluster assignments using `GetClusterAssignments`.

```csharp
List<PointF> dataPoints = new List<PointF> { new PointF(1, 2), new PointF(2, 3), new PointF(3, 4), new PointF(5, 6) };
KMedianClustering kMedian = new KMedianClustering(dataPoints, 2);
kMedian.Run((a, b) => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2)));
var assignments = kMedian.GetClusterAssignments();
```

## Detailed Explanation
The implementation initializes with a list of data points and the number of clusters. The `Run` method executes the K-Median algorithm by first selecting initial medians randomly from the data points. It then iteratively assigns each point to the nearest median and recalculates the medians until no changes occur in the assignments. The distance metric can be customized, allowing for flexibility in how distances are calculated.

## Complexity Analysis
- **Time Complexity:** The algorithm runs in O(n * k * m), where n is the number of data points, k is the number of clusters, and m is the number of iterations until convergence.
- **Space Complexity:** The space complexity is O(n + k) due to storing the data points and medians.