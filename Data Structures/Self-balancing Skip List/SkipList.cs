using System;

public class SkipList<T> where T : IComparable<T>
{
    private class Node
    {
        public T Value;
        public Node[] Forward;

        public Node(T value, int level)
        {
            Value = value;
            Forward = new Node[level];
        }
    }

    private readonly double _probability;
    private readonly int _maxLevel;
    private int _level;
    private readonly Node _header;
    private readonly Random _random;
    private int _count;

    public int Count => _count;

    public SkipList(int maxLevel = 32, double probability = 0.5)
    {
        _maxLevel = maxLevel;
        _probability = probability;
        _level = 1;
        _header = new Node(default(T), _maxLevel);
        _random = new Random();
        _count = 0;
    }

    private int RandomLevel()
    {
        int lvl = 1;
        while (_random.NextDouble() < _probability && lvl < _maxLevel)
        {
            lvl++;
        }
        return lvl;
    }

    public bool Search(T value)
    {
        Node current = _header;
        for (int i = _level - 1; i >= 0; i--)
        {
            while (current.Forward[i] != null && current.Forward[i].Value.CompareTo(value) < 0)
            {
                current = current.Forward[i];
            }
        }

        current = current.Forward[0];
        return current != null && current.Value.CompareTo(value) == 0;
    }

    public void Insert(T value)
    {
        Node[] update = new Node[_maxLevel];
        Node current = _header;

        for (int i = _level - 1; i >= 0; i--)
        {
            while (current.Forward[i] != null && current.Forward[i].Value.CompareTo(value) < 0)
            {
                current = current.Forward[i];
            }
            update[i] = current;
        }

        current = current.Forward[0];

        if (current != null && current.Value.CompareTo(value) == 0)
        {
            current.Value = value;
            return;
        }

        int newLevel = RandomLevel();

        if (newLevel > _level)
        {
            for (int i = _level; i < newLevel; i++)
            {
                update[i] = _header;
            }
            _level = newLevel;
        }

        Node newNode = new Node(value, newLevel);
        for (int i = 0; i < newLevel; i++)
        {
            newNode.Forward[i] = update[i].Forward[i];
            update[i].Forward[i] = newNode;
        }

        _count++;
    }

    public bool Delete(T value)
    {
        Node[] update = new Node[_maxLevel];
        Node current = _header;

        for (int i = _level - 1; i >= 0; i--)
        {
            while (current.Forward[i] != null && current.Forward[i].Value.CompareTo(value) < 0)
            {
                current = current.Forward[i];
            }
            update[i] = current;
        }

        current = current.Forward[0];

        if (current == null || current.Value.CompareTo(value) != 0)
        {
            return false;
        }

        for (int i = 0; i < _level; i++)
        {
            if (update[i].Forward[i] != current)
            {
                break;
            }
            update[i].Forward[i] = current.Forward[i];
        }

        while (_level > 1 && _header.Forward[_level - 1] == null)
        {
            _level--;
        }

        _count--;
        return true;
    }
}