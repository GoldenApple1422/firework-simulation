namespace Fireworks;

public class FireworkdEnvironment
{
    public List<IFirework> Fireworks { get; }

    public void AddFirework(IFirework f)
    {
        Fireworks.Add(f);
    }
    public void Update()
    {
        foreach (IFirework f in Fireworks)
        {
            f.Update();
        }
    }
    public void Clear()
    {
        if (Fireworks.Count > 50)
        {
            Fireworks.Clear();
        }
    }
}