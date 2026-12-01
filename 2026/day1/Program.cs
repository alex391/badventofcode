namespace day1;

public class Multiset<T>
    where T : notnull
{
    private Dictionary<T, int> Data { get; set; } = [];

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
        
        Console.WriteLine(text);

        return 0;
    }
}