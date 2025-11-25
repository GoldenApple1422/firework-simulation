namespace Fireworks;
using ShapeLib;
public class FireworkFactory
{
    public static IFirework CreateFirework(float width, float height, Colour colour, IExplosionPattern explosionPattern)
    {
        return new Firework(width, height, colour, explosionPattern);
    }
    public static IFirework CreateFireworkDisplay(float width, float height, float x, float y, Colour colour, float lifespan, IExplosionPattern explosionPattern, Vector launchVelocity)
    {
        return new Firework(width, height, x, y, colour, lifespan, explosionPattern, launchVelocity);
    }
}