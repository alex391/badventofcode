namespace day8;

public class UndirectedGraphNode<T>(T value)
{
    public T Value { get; set; } = value;
    public List<UndirectedGraphNode<T>> Neighbors { get; set; } = [];

    public override string ToString()
    {
        return $"UndirectedGraphNode {{ Value = {Value} }}";
    }
}