namespace ShapeLibraryTests;
using Fireworks;
using ShapeLib;
[TestClass]
public sealed class FireworkTest
{
    [TestMethod]
    public void TestLaunch()
    {
        IExplosionPattern p = new ExplosionPattern();
        IFirework f = FireworkFactory.CreateFirework(10, 10, new Colour(30, 30, 30), p);
        f.Launch();

        int minY = -15;
        int maxY = -10;
        Assert.IsTrue(f.Launcher.Velocity.X == 0);
        Assert.IsTrue(f.Launcher.Velocity.Y >= minY && f.Launcher.Velocity.Y <= maxY);
    }

    [TestMethod]
    public void TestUpdateParticlesState()
    {
        IExplosionPattern p = new ExplosionPattern();
        IFirework f = FireworkFactory.CreateFirework(10, 10, new Colour(30, 30, 30), p);
        f.Launch();
        while (!f.Exploded)
        {
            f.Update();
        }
        Assert.IsTrue(f.Particles.Count > 0);
        Assert.IsTrue(f.Launcher.Done);
        Assert.IsTrue(f.Exploded);

    }

    [TestMethod]
    public void TestExplosion()
    {
        IExplosionPattern p = new ExplosionPattern();
        IFirework f = FireworkFactory.CreateFirework(10, 10, new Colour(30, 30, 30), p);
        f.Launch();
        while (!f.Exploded)
        {
            f.Update();
        }
        int max = 5;
        int min = -10;
        Assert.IsTrue(f.Particles[0].Velocity.X <= max && f.Particles[0].Velocity.X >= min);
        Assert.IsTrue(f.Particles[0].Velocity.Y >= min &&
        f.Particles[0].Velocity.Y <= max);
    }
}
