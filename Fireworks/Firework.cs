
namespace Fireworks;

using ShapeLib;
public class Firework : IFirework
{

    public float Width { get; set; }
    public float Height { get; set; }
    public Colour Colour { get; set; }
    public bool Exploded { get; }
    public IParticle Launcher { get; set; }
    public List<IParticle> Particles { get; set; } = new List<IParticle>();

    public IExplosionPattern ExplosionPattern { get; set; }

    private ParticleFactory _factory = new ParticleFactory();
    private static Random _rand = new Random(); 
    public Firework(float width, float height, Colour colour, IExplosionPattern explosionPattern)
    {
        Width = width;
        Height = height;
        Colour = colour;
        ExplosionPattern = explosionPattern;
        float randLifespan = (float)_rand.Next(50, 100);
        float randX = (float)_rand.NextDouble() * Width;
        Launcher = _factory.CreateParticle(randX, Height, Colour, randLifespan, 5);
    }
    public Firework(float width, float height, float x, float y, Colour colour, float lifespan, IExplosionPattern explosionPattern)
    {
        Width = width;
        Height = height;
        Colour = colour;
        ExplosionPattern = explosionPattern;
        Launcher = _factory.CreateParticle(x, y, Colour, lifespan, 5);
    }

    public void Launch()
    {
        Launcher.ApplyGravity();
        Launcher.ApplyVelocity(ExplosionPattern.LaunchVelocity);
    }
    public void Update()
    {

        if (!Launcher.Done)
        {
            Launcher.Update();
        }
        else
        {
            if (Particles.Count == 0)
            {
                float randLifespan = (float)_rand.Next(30, 60);
                for (int i = 0; i < ExplosionPattern.NumberOfParticles; i++)
                {
                    IParticle newParticle = _factory.CreateParticle(Launcher.Position.X, Launcher.Position.Y, Launcher.Colour, randLifespan, 2);
                    newParticle.ApplyGravity();
                    newParticle.ApplyVelocity(ExplosionPattern.ExplosionVelocity);
                    Particles.Add(newParticle);
                }
            }
            else
            {
                // List<int> indexToRemove = new List<int>();
                // foreach (IParticle particle in particlesToRemove)
                // {
                //     Particles.RemoveAll(particle);
                // }
                // foreach (IParticle particle in Particles)
                // {
                //     particle.Update();
                //     if (particle.Done)
                //     {
                //         indexToRemove.Add(Particles.IndexOf(particle));
                //     }
                // }
                // foreach (int idx in indexToRemove)
                // {
                //     Particles.RemoveAt(idx);
                // }
                for (int i = Particles.Count - 1; i >= 0; i--){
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