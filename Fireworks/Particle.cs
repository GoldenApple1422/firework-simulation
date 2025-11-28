[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("ShapeLibraryTests")]

namespace Fireworks;

using ShapeLib;
internal class Particle : IParticle
{
    public float X { get; set; }
    public float Y { get; set; }

    public Colour Colour { get; set; }
    public float Lifespan { get; set; }
    public Vector Acceleration { get; set; }
    public Vector Velocity { get; set; }
    public Vector Position { get; set; }
    public ICircle Circle { get; set; }
    private bool _done = false;
    public bool Done { 
        get {
            return _done;
        }
        set
        {
            _done = value;
        } }
    private readonly ShapesFactory _factory = new ShapesFactory();

    public Particle(float x, float y, Colour colour, float lifespan, float radius)
    {
        X = x;
        Y = y;
        Colour = colour;
        Lifespan = lifespan;
        Position = new Vector(x, y);
        Circle = _factory.CreateCircle(X, Y, radius, colour);
    }
    public void ApplyGravity()
    {
        Acceleration = new Vector(0, (float)0.1);
    }
    public void ApplyVelocity(Vector velocity)
    {
        Velocity = velocity;
    }
    public void Update()
    {
        Velocity = new Vector(Acceleration.X + Velocity.X, Acceleration.Y + Velocity.Y);
        Position = new Vector(Velocity.X + Position.X, Velocity.Y + Position.Y);
        Circle.Center = new Vector(Position.X, Position.Y);
        if(Lifespan  > 0) Lifespan--;
        if(Lifespan <= 0) Done = true;
    }

}