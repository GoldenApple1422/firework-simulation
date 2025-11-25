using Fireworks;
using ShapeLib;
using System;
using System.Diagnostics;
namespace FireworkSimulationBenchmarking;

public class Benchmark
{
    public static void Main()
    {
        ShapesFactory s = new ShapesFactory();
        ICircle c = s.CreateCircle(50, 50, 100, new Colour(100, 100, 100));
        IExplosionPattern pattern = new ShapeExplosionPattern(c);
        FireworkEnvironment env = new FireworkEnvironment();
        int n = 50;
        //Benching how long it takes to add 50 fireworks
        Bench(() =>
        {
            for (int i = 0; i < n; i++)
            {
                IFirework nF = FireworkFactory.CreateFirework(50, 50, new Colour(100, 100, 100), pattern);
                env.AddFirework(nF);
            }
        });
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();

    }
    public static void Bench(Action action)
    {
        Stopwatch sw = Stopwatch.StartNew();
        action();
        sw.Stop();
        Console.WriteLine($"Time: {sw.ElapsedMilliseconds} ms");
    }
}
