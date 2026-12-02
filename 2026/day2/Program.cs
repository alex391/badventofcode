namespace day2;

public static class Program
{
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
    public static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("usage: <program> input.txt");
            return 1;
        }
        using StreamReader reader = new(args[0]);

        var text = reader.ReadToEnd();
        
        const string waypoints = "roygbv";
        long distance = 0;
        foreach (var instruction in text)
        {
            var startIndex = distance % waypoints.Length;
            var indexOfInstruction = waypoints.IndexOf(instruction);

            var distanceA = indexOfInstruction - startIndex;
            var distanceB = (indexOfInstruction + waypoints.Length) - startIndex;

            distance += SmallestGreaterThanZero(distanceA, distanceB);
        }

        Console.WriteLine(distance);
        return 0;
    }
}