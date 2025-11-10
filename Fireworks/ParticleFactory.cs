namespace Fireworks;
using ShapeLib;
public class ParticleFactory
{
    public IParticle CreateParticle(float x, float y, Colour colour, float lifespan, float radius)
    {
        return new Particle(x, y, colour, lifespan, radius);
    }
}