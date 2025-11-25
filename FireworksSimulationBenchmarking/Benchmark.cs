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
        int n2 = 25;
        BenchEnv(pattern, env, n);
        env.Fireworks.Clear();
        BenchEnv(pattern, env, n2);
    }

    private static void BenchEnv(IExplosionPattern pattern, FireworkEnvironment env, int n)
    {
        Console.WriteLine($"Benching how long it takes to add {n} fireworks");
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
        Console.WriteLine($"Benching how long it takes to complete {n} fireworks");
        Bench(() =>
        {
            bool done = false;
            while (!done)
            {
                env.Update();
                done = true;
                foreach (IFirework f in env.Fireworks)
                {
                    if (!f.Launcher.Done || (!f.Exploded && f.Particles.Count > 0))
                    {
                        done = false;
                        break;
                    }
                }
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
