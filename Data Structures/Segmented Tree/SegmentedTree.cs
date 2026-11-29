public class SegmentedTree
{
    private int[] data;
    private int[] tree;
    private int n;

    public SegmentedTree(int[] input)
    {
        data = input;
        n = data.Length;
        tree = new int[4 * n];
        Build(0, 0, n - 1);
    }

    private void Build(int node, int start, int end)
    {
        if (start == end)
        {
            tree[node] = data[start];
        }
        else
        {
            int mid = (start + end) / 2;
            Build(2 * node + 1, start, mid);
            Build(2 * node + 2, mid + 1, end);
            tree[node] = tree[2 * node + 1] + tree[2 * node + 2];
        }
    }

    public int Query(int left, int right)
    {
        return Query(0, 0, n - 1, left, right);
    }

    private int Query(int node, int start, int end, int left, int right)
    {
        if (right < start || end < left)
        {
            return 0;
        }
        if (left <= start && end <= right)
        {
            return tree[node];
        }
        int mid = (start + end) / 2;
        int sumLeft = Query(2 * node + 1, start, mid, left, right);
        int sumRight = Query(2 * node + 2, mid + 1, end, left, right);
        return sumLeft + sumRight;
    }

    public void Update(int index, int value)
    {
        Update(0, 0, n - 1, index, value);
    }

    private void Update(int node, int start, int end, int index, int value)
    {
        if (start == end)
        {
            data[index] = value;
            tree[node] = value;
        }
        else
        {
            int mid = (start + end) / 2;
            if (start <= index && index <= mid)
            {
                Update(2 * node + 1, start, mid, index, value);
            }
            else
            {
                Update(2 * node + 2, mid + 1, end, index, value);
            }
            tree[node] = tree[2 * node + 1] + tree[2 * node + 2];
        }
    }
}