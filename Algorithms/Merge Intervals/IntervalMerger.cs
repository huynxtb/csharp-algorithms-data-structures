using System;
using System.Collections.Generic;
using System.Linq;

public static class IntervalMerger
{
    public static List<int[]> Merge(int[][] intervals)
    {
        if (intervals.Length == 0) return new List<int[]>();

        // Sort the intervals by the start time
        Array.Sort(intervals, (a, b) => a[0].CompareTo(b[0]));

        List<int[]> merged = new List<int[]>();
        int[] currentInterval = intervals[0];
        merged.Add(currentInterval);

        foreach (var interval in intervals)
        {
            // If the current interval overlaps with the next one, merge them
            if (interval[0] <= currentInterval[1])
            {
                currentInterval[1] = Math.Max(currentInterval[1], interval[1]);
            }
            else
            {
                // If not, add the interval to the list
                currentInterval = interval;
                merged.Add(currentInterval);
            }
        }

        return merged;
    }
}