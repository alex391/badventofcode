namespace day8;

public record struct Point3D
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Z { get; set; }

    /// <summary>
    /// Take in comma separated "X,Y,Z" and set X, Y and Z accordingly
    /// </summary>
    /// <param name="commaSeparated">The comma separated string</param>
    public Point3D(string commaSeparated)
    {
        var split = commaSeparated.Split(',');
        X = int.Parse(split[0]);
        Y = int.Parse(split[1]);
        Z = int.Parse(split[2]);
    }

    /// <summary>
    /// Get the Euclidean distance between this and other
    /// </summary>
    /// <param name="other">The other point to compare to</param>
    /// <returns>The distance</returns>
    public double Distance(Point3D other)
    {
        return Math.Sqrt(Math.Pow(X - other.X, 2) + Math.Pow(Y - other.Y, 2) + Math.Pow(Z - other.Z, 2));
    }
}