namespace Fireworks;

using ShapeLib;

public class ExplosionPattern : IExplosionPattern
{
    public int NumberOfParticles
    {
        get
        {
            Random rand = new Random();
            return rand.Next(60, 101);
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
            float randY = (float)rand.NextDouble() * (-25);
            return new Vector(0, randY);
        }
    }
}