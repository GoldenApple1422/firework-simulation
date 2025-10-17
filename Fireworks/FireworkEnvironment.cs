namespace Fireworks;

public class FireworkEnvironment
{
    public List<IFirework> Fireworks { get; } = new List<IFirework>();

    public void AddFirework(IFirework f)
    {
        f.Launch();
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