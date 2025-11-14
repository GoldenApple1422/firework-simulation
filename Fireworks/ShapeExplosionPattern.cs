namespace Fireworks;

using ShapeLib;
public class ShapeExplosionPattern : IExplosionPattern
{
    private static Random _rand = new Random();

    public IShape Shape { get; set; }
    public int currentVerticeIndex = -1;
    private List<Vector> Vertices { get; set; }
    public ShapeExplosionPattern(IShape shape)
    {
        Shape = shape;
        Vertices = Shape.Vertices;
    
    }
    public int NumberOfParticles
    {
        get
        {
            return Vertices.Count;
        }
    }
     public Vector ExplosionVelocity
    {
        get
        {
            currentVerticeIndex ++;
            if (currentVerticeIndex >= Vertices.Count) currentVerticeIndex = 0;
            Vector v = Vertices[currentVerticeIndex];
            float vX = v.X;
            float vY = v.Y;
            float magnitude = (float)Math.Sqrt(vX * vX + vY * vY);
            if (magnitude > 0)
            {
                vX /= magnitude ;
                vY /= magnitude;
            }
            return new Vector(vX , vY);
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