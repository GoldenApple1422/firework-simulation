namespace ShapeLibraryTests;

using ShapeLib;
[TestClass]
public class VectorTest
{
    [TestMethod]
    public void AdditionTest()
    {
        Vector v1 = new Vector(2, 4);
        Vector v2 = new Vector(3, 6);
        Vector v3 = v1 + v2;
        Vector expected = new Vector(5, 10);
        Assert.AreEqual(expected.X, v3.X);
        Assert.AreEqual(expected.Y, v3.Y);
    }
    [TestMethod]
    public void SubstractionTest()
    {
        Vector v1 = new Vector(2, 4);
        Vector v2 = new Vector(3, 6);

        Vector v3 = v1 - v2;
        Vector expected = new Vector(-1, -2);

        Assert.AreEqual(expected.X, v3.X);
        Assert.AreEqual(expected.Y, v3.Y);
    }
    [TestMethod]
    public void ScalarMultiplicationTest()
    {
        Vector v1 = new Vector(2, 4);
        float n = 3;

        Vector v3 = v1 * n;
        Vector expected = new Vector(6, 12);

        Assert.AreEqual(expected.X, v3.X);
        Assert.AreEqual(expected.Y, v3.Y);
    }
    [TestMethod]
    public void ScalarDivisionTest()
    {
        Vector v1 = new Vector(6, 18);
        float n = 3;

        Vector v3 = v1 / n;
        Vector expected = new Vector(2, 6);

        Assert.AreEqual(expected.X, v3.X);
        Assert.AreEqual(expected.Y, v3.Y);
    }
    [TestMethod]
    public void MagnitudeTest()
    {
        Vector v1 = new Vector(2, 4);
        double magnitude = Vector.Magnitude(v1);
        //2**2 + 4**4 = 4 + 16 = 20, 20**1/2 =  
        double expected = Math.Sqrt(20);
        Assert.AreEqual(expected, magnitude);
    }
    [TestMethod]
    public void NormalizeTest()
    {
        Vector v1 = new Vector(2, 4);
        Vector normalized = Vector.Normalize(v1);

        Vector expected = new Vector((float)0.4472, (float) 0.8944 );

        Assert.AreEqual(Math.Round(expected.X), Math.Round(normalized.X));
        Assert.AreEqual(Math.Round(expected.Y), Math.Round(normalized.Y));
    }
}