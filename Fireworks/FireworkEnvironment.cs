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
        //Added Parallel Updating to each firework, since they are independant
        Parallel.ForEach(Fireworks, f => f.Update());
    }
    public void Clear()
    {
        if (Fireworks.Count > 50)
        {
            Fireworks.Clear();
        }
    }
}