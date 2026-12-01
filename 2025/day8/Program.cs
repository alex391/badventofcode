using day8;

List<UndirectedGraphNode<Point3D>> nodes = [];
try
{
    // provide path to the input as first arg
    using StreamReader reader = new(args[0]);
    while (true)
    {
        var line = reader.ReadLine();
        if (line is null)
        {
            break;
        }

        Point3D junction = new(line);
        nodes.Add(new UndirectedGraphNode<Point3D>(junction));
    }
}
catch (IOException e)
{
    Console.Error.WriteLine("Could not read input.txt: " + e);
}

var combinations = Combinations(nodes, 2);
var distances = combinations.Select(x => (x[0], x[1], x[0].Value.Distance(x[1].Value)));
foreach (var graphNodePair in distances.OrderBy(x => x.Item3))
{
    Console.WriteLine(graphNodePair);
}

return;

// From https://docs.python.org/3/library/itertools.html#itertools.combinations
IEnumerable<List<UndirectedGraphNode<Point3D>>> Combinations(IEnumerable<UndirectedGraphNode<Point3D>> iterable, int r)
{
    var pool = iterable.ToList();
    var n = pool.Count;
    if (r > n)
    {
        yield break;
    }

    var indices = new List<int>();
    for (var i = 0; i < r; i++)
    {
        indices.Add(i);
    }

    yield return [.. indices.Select(i => pool[i])];

    while (true)
    {
        // incoming is a very awkward translation of python idioms to C#
        var i = r;
        while (i-- > 0)
        {
            if (indices[i] != i + n - r)
            {
                goto skipYieldBreak; // This is closest to python's for-else
            }
        }

        yield break;
        skipYieldBreak:

        indices[i] += 1;
        for (var j = i + 1; j < r; j++)
        {
            indices[j] = indices[j - 1] + 1;
        }

        yield return [.. indices.Select(j => pool[j])];
    }
}