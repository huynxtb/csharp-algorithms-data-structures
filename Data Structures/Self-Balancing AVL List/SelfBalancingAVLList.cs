using System;
using System.Collections.Generic;

public class AVLNode<T> where T : IComparable<T>
{
    public T Value;
    public AVLNode<T> Left;
    public AVLNode<T> Right;
    public int Height;

    public AVLNode(T value)
    {
        Value = value;
        Height = 1;
    }
}

public class SelfBalancingAVLList<T> where T : IComparable<T>
{
    private AVLNode<T> root;

    public void Insert(T value)
    {
        root = Insert(root, value);
    }

    private AVLNode<T> Insert(AVLNode<T> node, T value)
    {
        if (node == null)
            return new AVLNode<T>(value);

        if (value.CompareTo(node.Value) < 0)
            node.Left = Insert(node.Left, value);
        else if (value.CompareTo(node.Value) > 0)
            node.Right = Insert(node.Right, value);
        else
            return node; // Duplicate values are not allowed

        node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
        return Balance(node);
    }

    public void Delete(T value)
    {
        root = Delete(root, value);
    }

    private AVLNode<T> Delete(AVLNode<T> node, T value)
    {
        if (node == null)
            return node;

        if (value.CompareTo(node.Value) < 0)
            node.Left = Delete(node.Left, value);
        else if (value.CompareTo(node.Value) > 0)
            node.Right = Delete(node.Right, value);
        else
        {
            if (node.Left == null || node.Right == null)
            {
                node = (node.Left != null) ? node.Left : node.Right;
            }
            else
            {
                AVLNode<T> temp = GetMinValueNode(node.Right);
                node.Value = temp.Value;
                node.Right = Delete(node.Right, temp.Value);
            }
        }

        if (node == null)
            return node;

        node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
        return Balance(node);
    }

    public bool Search(T value)
    {
        return Search(root, value);
    }

    private bool Search(AVLNode<T> node, T value)
    {
        if (node == null)
            return false;

        if (value.CompareTo(node.Value) < 0)
            return Search(node.Left, value);
        else if (value.CompareTo(node.Value) > 0)
            return Search(node.Right, value);
        else
            return true;
    }

    public List<T> InOrderTraversal()
    {
        List<T> result = new List<T>();
        InOrderTraversal(root, result);
        return result;
    }

    private void InOrderTraversal(AVLNode<T> node, List<T> result)
    {
        if (node != null)
        {
            InOrderTraversal(node.Left, result);
            result.Add(node.Value);
            InOrderTraversal(node.Right, result);
        }
    }

    private int GetHeight(AVLNode<T> node)
    {
        return node == null ? 0 : node.Height;
    }

    private int GetBalance(AVLNode<T> node)
    {
        return node == null ? 0 : GetHeight(node.Left) - GetHeight(node.Right);
    }

    private AVLNode<T> Balance(AVLNode<T> node)
    {
        int balance = GetBalance(node);

        if (balance > 1)
        {
            if (GetBalance(node.Left) < 0)
                node.Left = RotateLeft(node.Left);
            return RotateRight(node);
        }

        if (balance < -1)
        {
            if (GetBalance(node.Right) > 0)
                node.Right = RotateRight(node.Right);
            return RotateLeft(node);
        }

        return node;
    }

    private AVLNode<T> RotateRight(AVLNode<T> y)
    {
        AVLNode<T> x = y.Left;
        AVLNode<T> T2 = x.Right;

        x.Right = y;
        y.Left = T2;

        y.Height = 1 + Math.Max(GetHeight(y.Left), GetHeight(y.Right));
        x.Height = 1 + Math.Max(GetHeight(x.Left), GetHeight(x.Right));

        return x;
    }

    private AVLNode<T> RotateLeft(AVLNode<T> x)
    {
        AVLNode<T> y = x.Right;
        AVLNode<T> T2 = y.Left;

        y.Left = x;
        x.Right = T2;

        x.Height = 1 + Math.Max(GetHeight(x.Left), GetHeight(x.Right));
        y.Height = 1 + Math.Max(GetHeight(y.Left), GetHeight(y.Right));

        return y;
    }

    private AVLNode<T> GetMinValueNode(AVLNode<T> node)
    {
        AVLNode<T> current = node;
        while (current.Left != null)
            current = current.Left;
        return current;
    }
}