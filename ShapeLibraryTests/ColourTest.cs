namespace ShapeLibraryTests;

using ShapeLib;
[TestClass]
public sealed class ColourTest
{
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void TestMinConstructor()
    {
        Colour a = new Colour(-1, -1, -1);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void TestMaxConstructor()
    {
        Colour a = new Colour(256, 256, 256);
    }
    [TestMethod]
    public void TestAddition()
    {
        Colour a = new Colour(20, 25, 30);
        Colour b = new Colour(30, 20, 25);
        Colour c = a + b;
        Assert.AreEqual(a.Red + b.Red, c.Red);
        Assert.AreEqual(a.Green + b.Green, c.Green);
        Assert.AreEqual(a.Blue + b.Blue, c.Blue);

    }
    [TestMethod]
    public void TestMinus()
    {
        Colour a = new Colour(35, 25, 30);
        Colour b = new Colour(30, 20, 25);
        Colour c = a - b;
        Assert.AreEqual(a.Red - b.Red, c.Red);
        Assert.AreEqual(a.Green - b.Green, c.Green);
        Assert.AreEqual(a.Blue - b.Blue, c.Blue);

    }
    [TestMethod]
    public void TestMinusOutOfRange()
    {
        Colour a = new Colour(25, 15, 20);
        Colour b = new Colour(30, 20, 25);
        Colour c = a - b;
        int expected = 0;
        Assert.AreEqual(expected, c.Red);
        Assert.AreEqual(expected, c.Green);
        Assert.AreEqual(expected, c.Blue);

    }
    [TestMethod]
    public void TestAdditionOutOfRange()
    {
        Colour a = new Colour(255, 255, 255);
        Colour b = new Colour(1, 1, 1);
        Colour c = a + b;
        int expected = 255;
        Assert.AreEqual(expected, c.Red);
        Assert.AreEqual(expected, c.Green);
        Assert.AreEqual(expected, c.Blue);

    }
        [TestMethod]
    public void TestMult()
    {
        Colour a = new Colour(2, 2, 2);
        int b = 3;
        Colour c = a * b;
        Assert.AreEqual(a.Red * b, c.Red);
        Assert.AreEqual(a.Green * b, c.Green);
        Assert.AreEqual(a.Blue * b, c.Blue);

    }
        [TestMethod]
    public void TestMultOutOfRange()
    {
        Colour a = new Colour(255, 255, 255);
        int b = 2;
        Colour c = a * b;
        int expected = 255;
        Assert.AreEqual(expected, c.Red);
        Assert.AreEqual(expected, c.Green);
        Assert.AreEqual(expected, c.Blue);

    }

    
}