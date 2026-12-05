# Interval Set

## 1. Introduction
The **Interval Set** is a specialized data structure designed to efficiently manage a collection of numeric intervals. It automatically maintains intervals in a non-overlapping, sorted state by merging overlapping ranges during insertion and splitting them during deletion. It is ideal for scheduling applications, resource allocation, calendar management, and range-based queries.

## 2. Usage
Here is a complete, syntactically correct C# example demonstrating how to use the `IntervalSet` data structure:

```csharp
using System;

public class Program
{
    public static void Main()
    {
        IntervalSet intervalSet = new IntervalSet();

        // Adding intervals
        intervalSet.AddInterval(new Interval(1, 5));
        intervalSet.AddInterval(new Interval(10, 15));

        // Adding an overlapping interval which triggers a merge
        intervalSet.AddInterval(new Interval(4, 8));
        // Resulting set: [1, 8], [10, 15]

        // Querying overlapping intervals
        var overlaps = intervalSet.QueryOverlapping(new Interval(7, 11));
        Console.WriteLine("Overlapping intervals:");
        foreach (var interval in overlaps)
        {
            Console.WriteLine(interval);
        }

        // Removing an interval (splits existing ranges)
        intervalSet.RemoveInterval(new Interval(6, 12));
        // Resulting set: [1, 5], [13, 15]

        Console.WriteLine("All intervals after removal:");
        foreach (var interval in intervalSet.GetAllIntervals())
        {
            Console.WriteLine(interval);
        }
    }
}
```

## 3. Detailed Explanation
- **Interval Class**: Represents a range with `Start` and `End` properties. It implements `IComparable<Interval>` to allow ordering based on start values.
- **AddInterval**: Scans through the underlying sorted list, collects any intervals that overlap or touch the new interval, combines them into a single comprehensive range, and rebuilds the list while maintaining sort order.
- **RemoveInterval**: Iterates through the current intervals. If a target removal interval intersects an existing one, the existing interval is either truncated or split into two separate valid intervals (left and right remainders).
- **QueryOverlapping**: Iterates through the collection and checks for standard interval intersection criteria (`existing.Start <= query.End && existing.End >= query.Start`).
- **GetAllIntervals**: Returns a defensive copy of all managed intervals to preserve encapsulation.

## 4. Complexity Analysis
- **Time Complexity**:
  - `AddInterval(Interval)`: $O(N)$ where $N$ is the number of disjoint intervals in the set, due to linear traversal and rebuilding of the list.
  - `RemoveInterval(Interval)`: $O(N)$ as it potentially examines and splits existing intervals linearly.
  - `QueryOverlapping(Interval)`: $O(N)$ to scan all stored intervals for intersections.
  - `GetAllIntervals()`: $O(N)$ to clone the collection.
- **Space Complexity**: $O(N)$ to store the disjoint intervals in memory.