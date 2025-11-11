namespace Fireworks;

using ShapeLib;
public class ShapeExplosionPattern : IExplosionPattern
{
    private static Random _rand = new Random();

    public IShape Shape { get; set; }
    public static int currentVerticeIndex = -1;
    public ShapeExplosionPattern(IShape shape)
    {
        Shape = shape;
    }
    public int NumberOfParticles
    {
        get
        {
            return Shape.Vertices.Count;
        }
    }
     public Vector ExplosionVelocity
    {
        get
        {
            currentVerticeIndex ++;
            if (currentVerticeIndex > Shape.Vertices.Count) currentVerticeIndex = 0;
            float randX = (float)_rand.NextDouble() * (5 - (-10)) + (-10);
            float randY = (float)_rand.NextDouble() * (5 - (-10)) + (-10);
            return new Vector(Shape.Vertices[currentVerticeIndex].X + randX, Shape.Vertices[currentVerticeIndex].Y + randY);
        }
    }
    public Vector LaunchVelocity
    {
        get
        {
            float randY = (float)_rand.NextDouble() * (-10 - (-15)) + (-15);
            return new Vector(0, randY);
        }
    }
}