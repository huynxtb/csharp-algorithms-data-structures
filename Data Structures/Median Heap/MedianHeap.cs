using System;
using System.Collections.Generic;

public class MedianHeap {
    private readonly PriorityQueue<int, int> maxHeap; // Max-heap for the lower half
    private readonly PriorityQueue<int, int> minHeap; // Min-heap for the upper half

    public MedianHeap() {
        maxHeap = new PriorityQueue<int, int>();
        minHeap = new PriorityQueue<int, int>();
    }

    public void Insert(int number) {
        // Add to maxHeap (lower half)
        maxHeap.Enqueue(number, -number);

        // Ensure maxHeap's largest is <= minHeap's smallest
        if (maxHeap.Count > 0 && minHeap.Count > 0 && -maxHeap.Peek() > minHeap.Peek()) {
            int maxFromLower = -maxHeap.Dequeue();
            int minFromUpper = minHeap.Dequeue();
            maxHeap.Enqueue(-minFromUpper, minFromUpper);
            minHeap.Enqueue(maxFromLower, maxFromLower);
        }

        // Balance the sizes of the heaps
        if (maxHeap.Count > minHeap.Count + 1) {
            minHeap.Enqueue(-maxHeap.Dequeue(), -maxHeap.Peek());
        } else if (minHeap.Count > maxHeap.Count) {
            maxHeap.Enqueue(-minHeap.Dequeue(), minHeap.Peek());
        }
    }

    public double GetMedian() {
        if (maxHeap.Count > minHeap.Count) {
            return -maxHeap.Peek();
        } else {
            return (-maxHeap.Peek() + minHeap.Peek()) / 2.0;
        }
    }
}