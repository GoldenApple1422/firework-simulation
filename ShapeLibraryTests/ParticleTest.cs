namespace ShapeLibraryTests;
using Fireworks;
using ShapeLib;
[TestClass]
public sealed class PracticeTest
{
    [TestMethod]
    public void UpdatePositionTest()
    {
        IParticle particle = new Particle(0, 1, new Colour(100, 100, 100), 200, 50);
        particle.ApplyGravity();
        particle.ApplyVelocity(new Vector(5, 5));
        float expectedX = 5;
        float expectedY = (float)6.1;
        particle.Update();

        Assert.AreEqual(expectedX, particle.Position.X);
        Assert.AreEqual(expectedY, particle.Position.Y);
    }
    [TestMethod]
    public void UpdateVelocityTest()
    {
        IParticle particle = new Particle(0, 1, new Colour(100, 100, 100), 200, 50);
        particle.ApplyGravity();
        particle.ApplyVelocity(new Vector(5, 5));
        float expectedX = 5;
        float expectedY = (float)5.1;
        particle.Update();

        Assert.AreEqual(expectedX, particle.Velocity.X);
        Assert.AreEqual(expectedY, particle.Velocity.Y);
    }
    [TestMethod]
    public void LifespanTest()
    {
        Particle particle = new Particle(0, 1, new Colour(100, 100, 100), 2, 50);
        particle.ApplyGravity();
        particle.ApplyVelocity(new Vector(5, 5));
        float expectedX = 0;
        particle.Update();
        particle.Update();
        particle.Update();
        particle.Update();


        Assert.AreEqual(expectedX, particle.Lifespan);
    }
}
