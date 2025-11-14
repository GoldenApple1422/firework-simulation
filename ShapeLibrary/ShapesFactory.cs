namespace ShapeLib;

public class ShapesFactory
{
    public ICircle CreateCircle(float x, float y, float radius, Colour colour)
    {
        ICircle circle = new Circle(x, y, radius, colour);
        return circle;
    }
    public IRectangle CreateRectangle(float x, float y, float width, float height, Colour colour)
    {
        IRectangle rectangle = new Rectangle(x, y, width, height, colour);
        return rectangle;
    }
    
    public ICircle CreateHexagone(float x, float y, float radius, Colour colour)
    {
        Hexagone hexagone = new Hexagone(x, y, radius, colour);
        return hexagone;
    }
}