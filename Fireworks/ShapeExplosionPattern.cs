namespace Fireworks;

using ShapeLib;
public class ShapeExplosionPattern : IExplosionPattern
{
    private static Random _rand = new Random();

    public IShape Shape { get; set; }
    public int currentVerticeIndex = -1;
    private List<Vector> Vertices { get; set; }
    public ShapeExplosionPattern(IShape shape)
    {
        Shape = shape;
        Vertices = Shape.Vertices;

        // if (Vertices.Count < 30)
        // {
        //     List<Vector> newVertices = new List<Vector>();
        //     float toAdd = 4;
        //     for (int i = 0; i < Vertices.Count - 1; i++)
        //     {
        //         Vector current = Vertices[i];
        //         Vector next = Vertices[i + 1];
        //         float diffX;
        //         float diffY;
        //         if (next.X > current.X)
        //         {
        //             diffX = next.X - current.X;
        //         }
        //         else
        //         {
        //             diffX = current.X - next.X;
        //         }
        //         if (next.Y > current.Y)
        //         {
        //             diffY = next.Y - current.Y;
        //         }
        //         else
        //         {
        //             diffY = current.Y - next.Y;
        //         }
        //         float j = 0;
        //         newVertices.Add(current);
        //         while (j < toAdd)
        //         {
        //             var vX = diffX / (toAdd + 1);
        //             var vY = diffY / (toAdd + 1);
        //             Vector v = new Vector(current.X + vX * j, current.Y + vY * j);
        //             newVertices.Add(v);
        //             j++;
        //         }
        //         newVertices.Add(next);
        //     }
        //     Vertices = newVertices;
        // }
    }
    public int NumberOfParticles
    {
        get
        {
            return Vertices.Count;
        }
    }
     public Vector ExplosionVelocity
    {
        get
        {
            currentVerticeIndex ++;
            if (currentVerticeIndex >= Vertices.Count) currentVerticeIndex = 0;
            Vector v = Vertices[currentVerticeIndex];
            float vX = v.X;
            float vY = v.Y;
            float magnitude = (float)Math.Sqrt(vX * vX + vY * vY);
            if (magnitude > 0)
            {
                vX /= magnitude;
                vY /= magnitude;
            }
            return new Vector(vX , vY);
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