using System;
using System.Collections.Generic;

// Node class for the skip list
class Node<T>
{
    public T Value;
    public Node<T>[] Forward;

    public Node(int level, T value)
    {
        Forward = new Node<T>[level + 1];
        Value = value;
    }
}

// Balanced Skip List class
class BalancedSkipList<T> where T : IComparable<T>
{
    private Node<T> header;
    private int maxLevel;
    private int currentLevel;
    private Random random;
    private const double Probability = 0.5;

    public BalancedSkipList(int maxLevel)
    {
        this.maxLevel = maxLevel;
        this.currentLevel = 0;
        this.header = new Node<T>(maxLevel, default(T));
        this.random = new Random();
    }

    // Insert a new value into the skip list
    public void Insert(T value)
    {
        Node<T>[] update = new Node<T>[maxLevel + 1];
        Node<T> current = header;

        // Find the position to insert the new value
        for (int i = currentLevel; i >= 0; i--)
        {
            while (current.Forward[i] != null && current.Forward[i].Value.CompareTo(value) < 0)
            {
                current = current.Forward[i];
            }
            update[i] = current;
        }

        current = current.Forward[0];

        // If the value already exists, do nothing
        if (current != null && current.Value.CompareTo(value) == 0)
            return;

        // Generate a random level for the new node
        int newLevel = RandomLevel();

        // If the new level is greater than the current level, update the header
        if (newLevel > currentLevel)
        {
            for (int i = currentLevel + 1; i <= newLevel; i++)
            {
                update[i] = header;
            }
            currentLevel = newLevel;
        }

        // Create the new node
        Node<T> newNode = new Node<T>(newLevel, value);

        // Insert the new node
        for (int i = 0; i <= newLevel; i++)
        {
            newNode.Forward[i] = update[i].Forward[i];
            update[i].Forward[i] = newNode;
        }
    }

    // Delete a value from the skip list
    public void Delete(T value)
    {
        Node<T>[] update = new Node<T>[maxLevel + 1];
        Node<T> current = header;

        // Find the node to delete
        for (int i = currentLevel; i >= 0; i--)
        {
            while (current.Forward[i] != null && current.Forward[i].Value.CompareTo(value) < 0)
            {
                current = current.Forward[i];
            }
            update[i] = current;
        }

        current = current.Forward[0];

        // If the value is found, delete it
        if (current != null && current.Value.CompareTo(value) == 0)
        {
            for (int i = 0; i <= currentLevel; i++)
            {
                if (update[i].Forward[i] != current)
                    break;
                update[i].Forward[i] = current.Forward[i];
            }

            // Remove levels if necessary
            while (currentLevel > 0 && header.Forward[currentLevel] == null)
            {
                currentLevel--;
            }
        }
    }

    // Search for a value in the skip list
    public bool Search(T value)
    {
        Node<T> current = header;

        // Traverse the list to find the value
        for (int i = currentLevel; i >= 0; i--)
        {
            while (current.Forward[i] != null && current.Forward[i].Value.CompareTo(value) < 0)
            {
                current = current.Forward[i];
            }
        }

        current = current.Forward[0];

        return current != null && current.Value.CompareTo(value) == 0;
    }

    // Print the skip list in sorted order
    public void Print()
    {
        Node<T> current = header.Forward[0];
        while (current != null)
        {
            Console.Write(current.Value + " ");
            current = current.Forward[0];
        }
        Console.WriteLine();
    }

    // Generate a random level for the new node
    private int RandomLevel()
    {
        int level = 0;
        while (random.NextDouble() < Probability && level < maxLevel)
        {
            level++;
        }
        return level;
    }
}