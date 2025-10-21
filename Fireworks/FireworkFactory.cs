namespace Fireworks;
using ShapeLib;
public class FireworkFactory
{
 public static IFirework CreateFirework(float width, float height, Colour colour, IExplosionPattern explosionPattern)
    {
        return new Firework(width, height, colour, explosionPattern);
    }
}