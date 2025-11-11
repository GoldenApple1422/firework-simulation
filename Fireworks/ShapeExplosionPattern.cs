namespace Fireworks;

using ShapeLib;
public class ShapeExplosionPattern : IExplosionPattern
{
    private static Random _rand = new Random();

    public IShape Shape { get; set; }
    public ShapeExplosionPattern(IShape shape)
    {
        Shape = shape;
    }
    public int NumberOfParticles
    {
        get
        {
            return _rand.Next(10, 50);
        }
    }
     public Vector ExplosionVelocity
    {
        get
        {
            float randX = (float)_rand.NextDouble() * (5 - (-10)) + (-10);
            float randY = (float)_rand.NextDouble() * (5 - (-10)) + (-10);
            return new Vector(randX, randY);
        }
    }
    public List<Vector> ExplosionVectors
    {
        get
        {
            List<Vector> results = new List<Vector>();
            float randX = (float)_rand.NextDouble() * (5 - (-10)) + (-10);
            float randY = (float)_rand.NextDouble() * (5 - (-10)) + (-10);
            foreach (Vector v in Shape.Vertices)
            {
                results.Add(new Vector(v.X + randX, v.Y + randY));
            }
            return results;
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