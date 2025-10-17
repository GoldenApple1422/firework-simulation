
namespace Fireworks;

using ShapeLib;
public class Firework : IFirework
{

    public float Width { get; set; }
    public float Height { get; set; }
    public Colour Colour { get; set; }
    public bool Exploded { get; }
    public IParticle Launcher { get; }
    public List<IParticle> Particles { get; }

    public IExplosionPattern ExplosionPattern { get; set; }

    private ParticleFactory _factory = new ParticleFactory();
    public Firework(float width, float height, Colour colour, IExplosionPattern explosionPattern)
    {
        Width = width;
        Height = height;
        Colour = colour;
        ExplosionPattern = explosionPattern;
        Random rand = new Random();
        float randLifespan = (float)rand.NextDouble() * (100 - 50) + 50;
        float randX = (float)rand.NextDouble() * Width;
        Launcher = _factory.CreateParticle(randX, Height, Colour, randLifespan, 20);
    }
    public Firework(float width, float height, float x, float y, Colour colour, float lifespan, IExplosionPattern explosionPattern)
    {
        Width = width;
        Height = height;
        Colour = colour;
        ExplosionPattern = explosionPattern;
        Launcher = _factory.CreateParticle(x, y, Colour, lifespan, 20);
    }

    public void Launch()
    {

    }
    public void Update()
    {
        
    }

}