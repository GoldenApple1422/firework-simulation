namespace Fireworks;

using ShapeLib;
using System.Linq;

public class ShapeExplosionPattern : IExplosionPattern
{
    private static Random _rand = new Random();

    public IShape Shape { get; set; }
    public int currentVerticeIdx = -1;
    private List<Vector> Vertices { get; set; }
    public ShapeExplosionPattern(IShape shape)
    {
        Shape = shape;
        if(Shape.Vertices.Count > 30)
        {
            Vertices = Shape.Vertices;
        }
        else
        {
            Vertices = GetVertices(Shape.Vertices, 8);
        }
        
    }

    public List<Vector> GetVertices(List<Vector> shapeVertices, int particlesBetween)
    {

        List<Vector> vertices = new List<Vector>();

        for (int i = 0; i < shapeVertices.Count; i++)
        {
            Vector firstVertice = shapeVertices[i];
            Vector nextVertice = shapeVertices[(i + 1) % shapeVertices.Count];

            for (int j = 0; j <= particlesBetween; j++)
            {
                float t = (float)j / particlesBetween;
                /*
                    Math notes: Linear Interpolation
                    ex: f = (10, 15), n = (20, 25)
                    x = 10 + (20 - 10) * 0.5 = 10 + 5 = 15
                    y = 15 + (25 - 15) * 0.5 = 15 + 5 = 20
                    10 <= 15 <= 20
                    15 <= 20 <= 25
                    New point at (15, 20)
                    t = {0/8, 1/8, 2/8, 3/8, 4/8, 5/8, 6/8, 7/8, 8/8}
                */
                float x = firstVertice.X + (nextVertice.X - firstVertice.X) * t;
                float y = firstVertice.Y + (nextVertice.Y - firstVertice.Y) * t;
                vertices.Add(new Vector(x, y));
            }
        }

        return vertices;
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
            currentVerticeIdx++;
            if (currentVerticeIdx >= Vertices.Count) 
                currentVerticeIdx = 0;
            
            Vector currentVertice = Vertices[currentVerticeIdx];

            float magnitude = (float)Vector.Magnitude(currentVertice);

            currentVertice = Vector.Normalize(currentVertice);
            
            float explosionForce = magnitude * 0.03f;
            
            return currentVertice * explosionForce;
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