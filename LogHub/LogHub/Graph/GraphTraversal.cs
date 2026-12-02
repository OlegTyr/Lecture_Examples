using System.Collections.Generic;
using System.Linq;
namespace LogHub.Graph;
public class GraphTraversal
{
    public IEnumerable<Node> DFS(Node start)
    {
        var visited = new HashSet<Node>();
        var stack = new Stack<Node>();

        stack.Push(start);

        while (stack.Count > 0)
        {
            var current = stack.Pop();
            if (!visited.Add(current))
                continue;
            yield return current;
            foreach (var neighbor in current.Neighbors.AsEnumerable().Reverse())
            {
                if (!visited.Contains(neighbor))
                    stack.Push(neighbor);
            }
        }
    }
    public IEnumerable<Node> BFS(Node start)
    {
        var visited = new HashSet<Node>();
        var queue = new Queue<Node>();
        visited.Add(start);
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            yield return current;

            foreach (var neighbor in current.Neighbors)
            {
                if (visited.Add(neighbor))
                    queue.Enqueue(neighbor);
            }
        }
    }
    public IReadOnlyList<Node>? FindCycle(Node start)
    {
        var visited = new HashSet<Node>();
        var path = new List<Node>();
        var inPath = new HashSet<Node>();

        IReadOnlyList<Node>? Search(Node current)
        {
            visited.Add(current);
            path.Add(current);
            inPath.Add(current);

            foreach (var neighbor in current.Neighbors)
            {
                if (inPath.Contains(neighbor))
                {
                    var cycleStart = path.IndexOf(neighbor);
                    return path.Skip(cycleStart)
                        .Append(neighbor)
                        .ToList();
                }

                if (!visited.Contains(neighbor))
                {
                    var cycle = Search(neighbor);

                    if (cycle != null)
                        return cycle;
                }
            }

            path.RemoveAt(path.Count - 1);
            inPath.Remove(current);

            return null;
        }

        return Search(start);
    }
    public IEnumerator<Node> GetManualEnumerator(Node start)
    {
        return new ManualGraphEnumerator(start);
    }
    public IEnumerable<Node> GetYieldTraversal(Node start)
    {
        foreach (var node in DFS(start))
            yield return node;
    }
}