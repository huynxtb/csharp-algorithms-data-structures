using System;
using System.Collections.Generic;

public class Interval : IComparable<Interval>
{
    public int Start { get; set; }
    public int End { get; set; }

    public Interval(int start, int end)
    {
        if (start > end)
        {
            throw new ArgumentException("Start cannot be greater than End.");
        }
        Start = start;
        End = end;
    }

    public int CompareTo(Interval other)
    {
        if (other == null) return 1;
        int result = Start.CompareTo(other.Start);
        return result != 0 ? result : End.CompareTo(other.End);
    }

    public override bool Equals(object obj)
    {
        if (obj is Interval other)
        {
            return Start == other.Start && End == other.End;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Start, End);
    }

    public override string ToString()
    {
        return $"[{Start}, {End}]";
    }
}

public class IntervalSet
{
    private readonly List<Interval> _intervals;

    public IntervalSet()
    {
        _intervals = new List<Interval>();
    }

    public void AddInterval(Interval interval)
    {
        if (interval == null) throw new ArgumentNullException(nameof(interval));

        int newStart = interval.Start;
        int newEnd = interval.End;

        var mergedList = new List<Interval>();
        int i = 0;

        // Add all intervals that end before the new interval starts
        while (i < _intervals.Count && _intervals[i].End < newStart)
        {
            mergedList.Add(_intervals[i]);
            i++;
        }

        // Merge all overlapping or touching intervals with the new interval
        while (i < _intervals.Count && _intervals[i].Start <= newEnd)
        {
            newStart = Math.Min(newStart, _intervals[i].Start);
            newEnd = Math.Max(newEnd, _intervals[i].End);
            i++;
        }

        mergedList.Add(new Interval(newStart, newEnd));

        // Add the remaining intervals
        while (i < _intervals.Count)
        {
            mergedList.Add(_intervals[i]);
            i++;
        }

        _intervals.Clear();
        _intervals.AddRange(mergedList);
    }

    public void RemoveInterval(Interval interval)
    {
        if (interval == null) throw new ArgumentNullException(nameof(interval));

        int remStart = interval.Start;
        int remEnd = interval.End;

        var updatedList = new List<Interval>();

        foreach (var existing in _intervals)
        {
            // If existing interval is completely before or completely after the removal interval, keep it as is
            if (existing.End < remStart || existing.Start > remEnd)
            {
                updatedList.Add(existing);
            }
            else
            {
                // There is an overlap. The removal might split the existing interval.
                if (existing.Start < remStart)
                {
                    updatedList.Add(new Interval(existing.Start, remStart - 1));
                }
                if (existing.End > remEnd)
                {
                    updatedList.Add(new Interval(remEnd + 1, existing.End));
                }
            }
        }

        _intervals.Clear();
        _intervals.AddRange(updatedList);
    }

    public List<Interval> QueryOverlapping(Interval interval)
    {
        if (interval == null) throw new ArgumentNullException(nameof(interval));

        var result = new List<Interval>();

        foreach (var existing in _intervals)
        {
            // Two intervals overlap if one starts before the other ends and ends after the other starts
            if (existing.Start <= interval.End && existing.End >= interval.Start)
            {
                result.Add(new Interval(existing.Start, existing.End));
            }
        }

        return result;
    }

    public List<Interval> GetAllIntervals()
    {
        var result = new List<Interval>(_intervals.Count);
        foreach (var interval in _intervals)
        {
            result.Add(new Interval(interval.Start, interval.End));
        }
        return result;
    }
}