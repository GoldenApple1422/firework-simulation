[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("ShapeLibraryTests")]

namespace Fireworks;

using ShapeLib;
internal class Firework : IFirework
{
    public float Width { get; set; }
    public float Height { get; set; }
    public Colour Colour { get; set; }
    public bool Exploded { get; set; } = false;
    public IParticle Launcher { get; set; }
    public List<IParticle> Particles { get; set; } = new List<IParticle>();

    public IExplosionPattern ExplosionPattern { get; set; }

    private ParticleFactory _factory = new ParticleFactory();
    private static Random _rand = new Random();

    private Vector _launchVelocity;
    public Firework(float width, float height, Colour colour, IExplosionPattern explosionPattern)
    {
        Width = width;
        Height = height;
        Colour = colour;
        ExplosionPattern = explosionPattern;
        float randLifespan = _rand.Next(50, 100);
        float randX = (float)_rand.NextDouble() * Width;
        Launcher = _factory.CreateParticle(randX, Height, Colour, randLifespan, 5);
        _launchVelocity = ExplosionPattern.LaunchVelocity;
    }

    public Firework(float width, float height, float x, float y, Colour colour, float lifespan, IExplosionPattern explosionPattern, Vector launchVelocity)
    {
        Width = width;
        Height = height;
        Colour = colour;
        ExplosionPattern = explosionPattern;
        Launcher = _factory.CreateParticle(x, y, Colour, lifespan, 5);
        _launchVelocity = launchVelocity;
    }

    public void Launch()
    {
        Launcher.ApplyGravity();
        Launcher.ApplyVelocity(_launchVelocity);
    }

    public void Update()
    {
        if (!Launcher.Done)
        {
            Launcher.Update();
        }
        else
        {
            if (!Exploded)
            {
                float randLifespan = _rand.Next(60, 90);

                for (int i = 0; i < ExplosionPattern.NumberOfParticles; i++)
                {

                    IParticle newParticle = _factory.CreateParticle(
                        Launcher.Position.X,
                        Launcher.Position.Y,
                        Launcher.Colour,
                        randLifespan,
                        0.1f
                    );

                    newParticle.ApplyGravity();
                    Vector explosionVelocity = ExplosionPattern.ExplosionVelocity;
                    newParticle.ApplyVelocity(explosionVelocity);

                    Particles.Add(newParticle);
                }

                Exploded = true;
            }
            else if (Exploded && Particles.Count > 0)
            {
                for (int i = Particles.Count - 1; i >= 0; i--)
                {
                    Particles[i].Update();
                    if (Particles[i].Done)
                    {
                        Particles.RemoveAt(i);
                    }
                }
            }
        }
    }
}