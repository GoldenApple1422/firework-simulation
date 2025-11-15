[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("ShapeLibraryTests")]
namespace ShapeLib;

internal class Hexagone : ICircle
{
    public readonly float X;
    public readonly float Y;

    public float Points { get; set; } = 6;

    public Colour Colour { get; }

    public float Radius { get; }
    private Vector _center;
    public Vector Center
    {
        get => _center;
        set
        {
            if (_center.X != value.X || _center.Y != value.Y)
            {
                _center = value;
                _vertices = null;
            }
        }
    }
    private List<Vector> _vertices;
    public List<Vector> Vertices
    {
        get
        {
            if (_vertices == null)
            {
                _vertices = new List<Vector>();
                for (int i = 0; i < Points; i++)
                {
                    double x = Center.X + (Radius * Math.Cos(i * (2 * Math.PI) / Points));
                    double y = Center.Y + (Radius * Math.Sin(i * (2 * Math.PI) / Points));
                    _vertices.Add(new Vector((float)x, (float)y));
                }
            }

            return _vertices;
        }
    }

    public Hexagone(float x, float y, float radius, Colour color)
    {
        X = x;
        Y = y;
        Radius = radius;
        Colour = color;
        _center = new Vector(X, Y);

    }
}