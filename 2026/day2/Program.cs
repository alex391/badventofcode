namespace day2;

public static class Program
{
    private const string Waypoints = "roygbv";
    
    // Source - https://stackoverflow.com/a/14997413
    // Posted by Martin B, modified by community. See post 'Timeline' for change history
    // Retrieved 2026-12-02, License - CC BY-SA 3.0

    public static int PositiveModulo(int i, int n) {
        return (i % n + n) % n;
    }

    
    public static long SmallestGreaterThanZero(long x, long y)
    {
        if (x <= 0)
        {
            return y;
        }

        if (y <= 0)
        {
            return x;
        }

        return long.Min(x, y);

    }

    public static List<char> Strategy(string text)
    {
        // Ok, this is officially overkill
        HashSet<char> charactersThatAppear = [.. text];

        var waypointOrder = charactersThatAppear.OrderBy(Waypoints.IndexOf).ToList();
        HashSet<char> used = [];
        List<char> strategy = [];
        var index = 0;
        while (true)
        {
            var c = waypointOrder[PositiveModulo(index--, waypointOrder.Count)];
            if (used.TryGetValue(c, out _))
            {
                continue;
            }
            strategy.Add(c);
            used.Add(c);
            if (strategy.Count == waypointOrder.Count)
            {
                break;
            }
        }

        return strategy;
    }
    
    public static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("usage: <program> input.txt");
            return 1;
        }
        using StreamReader reader = new(args[0]);
        var text = reader.ReadToEnd();
        
        var strategy = Strategy(text.Trim());

        var instructions = text.OrderBy(strategy.IndexOf);
        

        long distance = 0;
        foreach (var instruction in instructions)
        {
            var startIndex = distance % Waypoints.Length;
            var indexOfInstruction = Waypoints.IndexOf(instruction);

            var distanceA = indexOfInstruction - startIndex;
            var distanceB = (indexOfInstruction + Waypoints.Length) - startIndex;

            distance += SmallestGreaterThanZero(distanceA, distanceB);
        }
        

        Console.WriteLine(distance);
        return 0;
    }
}