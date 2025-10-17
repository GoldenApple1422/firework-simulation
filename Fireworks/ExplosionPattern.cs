namespace Fireworks;

using ShapeLib;

public class ExplosionPattern : IExplosionPattern
{
    public int NumberOfParticles
    {
        get
        {
            Random rand = new Random();
            return (int)rand.NextInt64() * (100 - 60) + 60;
        }
    }
    public Vector ExplosionVelocity
    {
        get
        {
            Random rand = new Random();
            float randX = (float)rand.NextDouble() * (10 - (-10)) + (-10);
            float randY = (float)rand.NextDouble() * (10 - (-10)) + (-10);
            return new Vector(randX, randY);
        }
    }
    public Vector LaunchVelocity
    {
        get
        {
            Random rand = new Random();
            float randY = (float)rand.NextDouble() * (10 - (-10)) + (-10);
            return new Vector(0, randY);
        }
    }
}