namespace Fireworks;

using ShapeLib;

public class ExplosionPattern : IExplosionPattern
{
    private static Random _rand = new Random();
    public int NumberOfParticles
    {
        get
        {
            return _rand.Next(10, 15);
        }
    }
    public Vector ExplosionVelocity
    {
        get
        {
            float randX = (float)_rand.NextDouble() * (10 - (-10)) + (-10);
            float randY = (float)_rand.NextDouble() * (10 - (-10)) + (-10);
            return new Vector(randX, randY);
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