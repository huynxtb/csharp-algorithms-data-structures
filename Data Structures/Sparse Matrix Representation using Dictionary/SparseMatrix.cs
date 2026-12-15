using System;
using System.Collections.Generic;

public class SparseMatrix
{
    private Dictionary<(int, int), int> matrix;

    public SparseMatrix()
    {
        matrix = new Dictionary<(int, int), int>();
    }

    public void Insert(int row, int col, int value)
    {
        if (value != 0)
        {
            matrix[(row, col)] = value;
        }
    }

    public int Retrieve(int row, int col)
    {
        return matrix.TryGetValue((row, col), out int value) ? value : 0;
    }

    public void Delete(int row, int col)
    {
        matrix.Remove((row, col));
    }

    public int NonZeroCount()
    {
        return matrix.Count;
    }
}