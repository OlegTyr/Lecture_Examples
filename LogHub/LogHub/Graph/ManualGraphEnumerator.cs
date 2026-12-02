using System;
using System.Collections;
using System.Collections.Generic;

namespace LogHub.Graph;

public class ManualGraphEnumerator : IEnumerator<Node>
{
    private readonly Node _start;
    private readonly Stack<Node> _stack = new();
    private readonly HashSet<Node> _visited = new();

    private Node? _current;
    private bool _hasCurrent;

    public ManualGraphEnumerator(Node start)
    {
        _start = start;
        Reset();
    }

    public Node Current =>
        _hasCurrent
            ? _current!
            : throw new InvalidOperationException();

    object IEnumerator.Current => Current;

    public bool MoveNext()
    {
        while (_stack.Count > 0)
        {
            var node = _stack.Pop();

            if (!_visited.Add(node))
                continue;

            for (int i = node.Neighbors.Count - 1; i >= 0; i--)
            {
                var neighbor = node.Neighbors[i];

                if (!_visited.Contains(neighbor))
                    _stack.Push(neighbor);
            }

            _current = node;
            _hasCurrent = true;
            return true;
        }

        _current = null;
        _hasCurrent = false;
        return false;
    }

    public void Reset()
    {
        _stack.Clear();
        _visited.Clear();

        _stack.Push(_start);

        _current = null;
        _hasCurrent = false;
    }

    public void Dispose()
    {
        _stack.Clear();
        _visited.Clear();

        _current = null;
        _hasCurrent = false;
    }
}