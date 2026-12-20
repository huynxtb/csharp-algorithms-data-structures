using System;
using System.Collections.Generic;

public class BTreeNode
{
    public int[] Keys;
    public int T;
    public BTreeNode[] Children;
    public int N;
    public bool IsLeaf;

    public BTreeNode(int t, bool isLeaf)
    {
        T = t;
        IsLeaf = isLeaf;
        Keys = new int[2 * T - 1];
        Children = new BTreeNode[2 * T];
        N = 0;
    }
}

public class BTree
{
    private BTreeNode Root;
    private int T;

    public BTree(int t)
    {
        Root = null;
        T = t;
    }

    public void Insert(int key)
    {
        if (Root == null)
        {
            Root = new BTreeNode(T, true);
            Root.Keys[0] = key;
            Root.N = 1;
        }
        else
        {
            if (Root.N == 2 * T - 1)
            {
                BTreeNode newRoot = new BTreeNode(T, false);
                newRoot.Children[0] = Root;
                SplitChild(newRoot, 0);
                int i = 0;
                if (newRoot.Keys[0] < key)
                    i++;
                InsertNonFull(newRoot.Children[i], key);
                Root = newRoot;
            }
            else
            {
                InsertNonFull(Root, key);
            }
        }
    }

    private void InsertNonFull(BTreeNode node, int key)
    {
        int i = node.N - 1;
        if (node.IsLeaf)
        {
            while (i >= 0 && node.Keys[i] > key)
            {
                node.Keys[i + 1] = node.Keys[i];
                i--;
            }
            node.Keys[i + 1] = key;
            node.N++;
        }
        else
        {
            while (i >= 0 && node.Keys[i] > key)
                i--;
            i++;
            if (node.Children[i].N == 2 * T - 1)
            {
                SplitChild(node, i);
                if (node.Keys[i] < key)
                    i++;
            }
            InsertNonFull(node.Children[i], key);
        }
    }

    private void SplitChild(BTreeNode parent, int index)
    {
        BTreeNode fullChild = parent.Children[index];
        BTreeNode newChild = new BTreeNode(fullChild.T, fullChild.IsLeaf);
        parent.Children[index + 1] = newChild;
        parent.Keys[index] = fullChild.Keys[T - 1];
        parent.N++;
        newChild.N = T - 1;
        fullChild.N = T - 1;

        for (int j = 0; j < T - 1; j++)
            newChild.Keys[j] = fullChild.Keys[j + T];

        if (!fullChild.IsLeaf)
        {
            for (int j = 0; j < T; j++)
                newChild.Children[j] = fullChild.Children[j + T];
        }
    }

    public void Delete(int key)
    {
        if (Root == null)
            return;
        Delete(Root, key);
        if (Root.N == 0)
        {
            if (Root.IsLeaf)
                Root = null;
            else
                Root = Root.Children[0];
        }
    }

    private void Delete(BTreeNode node, int key)
    {
        int idx = FindKey(node, key);
        if (idx < node.N && node.Keys[idx] == key)
        {
            if (node.IsLeaf)
                RemoveFromLeaf(node, idx);
            else
                RemoveFromNonLeaf(node, idx);
        }
        else
        {
            if (node.IsLeaf)
                return;
            bool isLast = (idx == node.N);
            if (node.Children[idx].N < T)
                Fill(node, idx);
            if (isLast && idx > node.N)
                Delete(node.Children[idx - 1], key);
            else
                Delete(node.Children[idx], key);
        }
    }

    private void RemoveFromLeaf(BTreeNode node, int idx)
    {
        for (int i = idx + 1; i < node.N; i++)
            node.Keys[i - 1] = node.Keys[i];
        node.N--;
    }

    private void RemoveFromNonLeaf(BTreeNode node, int idx)
    {
        int key = node.Keys[idx];
        if (node.Children[idx].N >= T)
        {
            int pred = GetPredecessor(node.Children[idx]);
            node.Keys[idx] = pred;
            Delete(node.Children[idx], pred);
        }
        else if (node.Children[idx + 1].N >= T)
        {
            int succ = GetSuccessor(node.Children[idx + 1]);
            node.Keys[idx] = succ;
            Delete(node.Children[idx + 1], succ);
        }
        else
        {
            Merge(node, idx);
            Delete(node.Children[idx], key);
        }
    }

    private int GetPredecessor(BTreeNode node)
    {
        while (!node.IsLeaf)
            node = node.Children[node.N];
        return node.Keys[node.N - 1];
    }

    private int GetSuccessor(BTreeNode node)
    {
        while (!node.IsLeaf)
            node = node.Children[0];
        return node.Keys[0];
    }

    private void Merge(BTreeNode parent, int idx)
    {
        BTreeNode leftChild = parent.Children[idx];
        BTreeNode rightChild = parent.Children[idx + 1];
        leftChild.Keys[T - 1] = parent.Keys[idx];
        for (int i = 0; i < rightChild.N; i++)
            leftChild.Keys[i + T] = rightChild.Keys[i];
        if (!leftChild.IsLeaf)
        {
            for (int i = 0; i <= rightChild.N; i++)
                leftChild.Children[i + T] = rightChild.Children[i];
        }
        for (int i = idx + 1; i < parent.N; i++)
            parent.Keys[i - 1] = parent.Keys[i];
        for (int i = idx + 2; i <= parent.N; i++)
            parent.Children[i - 1] = parent.Children[i];
        leftChild.N += rightChild.N + 1;
        parent.N--;
    }

    private void Fill(BTreeNode parent, int idx)
    {
        if (idx != 0 && parent.Children[idx - 1].N >= T)
            BorrowFromPrev(parent, idx);
        else if (idx != parent.N && parent.Children[idx + 1].N >= T)
            BorrowFromNext(parent, idx);
        else
        {
            if (idx != parent.N)
                Merge(parent, idx);
            else
                Merge(parent, idx - 1);
        }
    }

    private void BorrowFromPrev(BTreeNode parent, int idx)
    {
        BTreeNode child = parent.Children[idx];
        BTreeNode sibling = parent.Children[idx - 1];
        for (int i = child.N - 1; i >= 0; i--)
            child.Keys[i + 1] = child.Keys[i];
        if (!child.IsLeaf)
        {
            for (int i = child.N; i >= 0; i--)
                child.Children[i + 1] = child.Children[i];
        }
        child.Keys[0] = parent.Keys[idx - 1];
        if (!child.IsLeaf)
            child.Children[0] = sibling.Children[sibling.N];
        parent.Keys[idx - 1] = sibling.Keys[sibling.N - 1];
        child.N++;
        sibling.N--;
    }

    private void BorrowFromNext(BTreeNode parent, int idx)
    {
        BTreeNode child = parent.Children[idx];
        BTreeNode sibling = parent.Children[idx + 1];
        child.Keys[child.N] = parent.Keys[idx];
        if (!child.IsLeaf)
            child.Children[child.N + 1] = sibling.Children[0];
        parent.Keys[idx] = sibling.Keys[0];
        for (int i = 1; i < sibling.N; i++)
            sibling.Keys[i - 1] = sibling.Keys[i];
        if (!sibling.IsLeaf)
        {
            for (int i = 1; i <= sibling.N; i++)
                sibling.Children[i - 1] = sibling.Children[i];
        }
        child.N++;
        sibling.N--;
    }

    private int FindKey(BTreeNode node, int key)
    {
        int idx = 0;
        while (idx < node.N && node.Keys[idx] < key)
            idx++;
        return idx;
    }

    public List<int> Traverse()
    {
        List<int> keys = new List<int>();
        Traverse(Root, keys);
        return keys;
    }

    private void Traverse(BTreeNode node, List<int> keys)
    {
        int i;
        for (i = 0; i < node.N; i++)
        {
            if (!node.IsLeaf)
                Traverse(node.Children[i], keys);
            keys.Add(node.Keys[i]);
        }
        if (!node.IsLeaf)
            Traverse(node.Children[i], keys);
    }
}