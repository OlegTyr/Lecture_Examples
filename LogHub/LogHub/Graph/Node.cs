namespace LogHub.Graph;

public class Node
{
    public string Name { get; }
    public List<Node> Neighbors { get; } = new();

    public Node(string name)
    {
        Name = name;
    }

    public void AddNeighbor(Node node)
    {
        Neighbors.Add(node);
    }
}