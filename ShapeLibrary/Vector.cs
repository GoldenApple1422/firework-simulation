namespace ShapeLib;
public struct Vector
{
    public float X { get; set;}
    public float Y { get; set;}
    public Vector(float x, float y)
    {
        X = x;
        Y = y;
    }
    public Vector(Vector v)
    {
        X = v.X;
        Y = v.Y;
    }
    public static Vector operator +(Vector a, Vector b)
    {
        return new Vector(a.X + b.X, a.Y + b.Y);
    }
    public static Vector operator -(Vector a, Vector b)
    {
        return new Vector(a.X - b.X, a.Y - b.Y);
    }
    public static Vector operator *(Vector a, float n)
    {
        return new Vector(a.X * n, a.Y * n);
    }
    public static Vector operator /(Vector a, float n)
    {
        return new Vector(a.X / n, a.Y / n);
    }
    public static double Magnitude(Vector v)
    {
        return Math.Sqrt(Math.Pow(v.X, 2) + Math.Pow(v.Y, 2));
    }
    public static Vector Normalize(Vector v)
    {
        double magnitude = Magnitude(v);
        return v / (float)magnitude;
    }
    public override string ToString()
    {
        return $"({X} , {Y})";
    }
}