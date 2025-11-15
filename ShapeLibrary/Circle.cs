[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("ShapeLibraryTests")]
namespace ShapeLib;

internal class Circle : ICircle
{
    public readonly float X;
    public readonly float Y;
    public float Points { get; set; } = 200;
    public float Radius { get; }
    public Colour Colour { get; }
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
            if(_vertices == null)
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

    public Circle(float x, float y, float radius, Colour colour)
    {
        X = x;
        Y = y;
        _center = new Vector(X, Y);
        Radius = radius;
        Colour = colour;
    }
}