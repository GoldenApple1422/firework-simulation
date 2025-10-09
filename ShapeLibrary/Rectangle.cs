[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("ShapeLibraryTests")]
namespace ShapeLib;

internal class Rectangle : IRectangle
{
    public float X { get; }
    public float Y { get; }
    public float Width { get; }
    public float Height { get; }
    public Colour Colour { get; }
    private List<Vector> _vertices;
    public List<Vector> Vertices
    {
        get
        {
            if (_vertices != null)
            {
                return _vertices;
            }
            _vertices = new List<Vector>();
            Vector v1 = new Vector(X, Y);
            Vector v2 = new Vector(X + Width, Y);
            Vector v3 = new Vector(X + Width, Y + Height);
            Vector v4 = new Vector(X, Y + Height);
            _vertices.Add(v1);
            _vertices.Add(v2);
            _vertices.Add(v3);
            _vertices.Add(v4);
            return _vertices;
        }
    }
    public Rectangle(float x, float y, float width, float height, Colour colour)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        Colour = colour;
    }
}