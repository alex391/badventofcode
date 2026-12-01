namespace day1;

public class Multiset<T>
    where T : notnull
{
    public Dictionary<T, int> Data { get; set; } = [];

    public void Add(T value)
    {
        if (Data.TryGetValue(value, out var count))
        {
            Data[value] = count + 1;
        }
        else
        {
            Data[value] = 1;
        }
    }

    public int Get(T value)
    {
        return Data.GetValueOrDefault(value, 0);
    }
}

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("usage: <program> input.txt");
            return 1;
        }
        using StreamReader reader = new(args[0]);

        var text = reader.ReadToEnd();
        var split = text.Split('\n');

        Multiset<int> multiset = new();
        foreach (var item in split)
        {
            if (item.Trim() == string.Empty)
            {
                continue;
            }
            var parsed = int.Parse(item);
            multiset.Add(parsed);
        }
        
        // https://stackoverflow.com/a/1332

        var sorted =
            (from entry in multiset.Data orderby entry.Value descending select entry)
            .ToList();

        var product = 1;
        for (var i = 0; i < 3; i++)
        {
            product *= sorted[i].Key;
        }

        Console.WriteLine(product);
        
        return 0;
    }
}