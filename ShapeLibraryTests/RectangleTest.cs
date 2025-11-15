namespace ShapeLibraryTests;
using ShapeLib;
[TestClass]
public sealed class RectangleTest
{
    [TestMethod]
    [DataRow(50, 50, 100, 100)]
    [DataRow(0, 0, 20, 20)]
    public void VerticesTest(float x, float y, float width, float height)
    {
        Colour col = new Colour(5, 5, 5);
        Rectangle rec = new Rectangle(x, y, width, height, col);
        List<Vector> vertices = rec.Vertices;
        Vector v1 = vertices[0];
        Vector v2 = vertices[1];
        Vector v3 = vertices[2];
        Vector v4 = vertices[3];

        Assert.AreEqual(x, v1.X);
        Assert.AreEqual(y, v1.Y);

        Assert.AreEqual(x + width, v2.X);
        Assert.AreEqual(y, v2.Y);

        Assert.AreEqual(x + width, v3.X);
        Assert.AreEqual(y + height, v3.Y);

        Assert.AreEqual(x, v4.X);
        Assert.AreEqual(y + height, v4.Y);

    }
    [TestMethod]
    public void VerticesSameSizeAfterLazyInstantiation()
    {
        Colour c = new Colour(5, 5, 5);
        Rectangle rec = new Rectangle(5, 5, 5, 5, c);
        List<Vector> ver1 = rec.Vertices;
        int size1 = ver1.Count;
        List<Vector> ver2 = rec.Vertices;
        int size2 = ver2.Count;

        int expected = 4;
        Assert.AreEqual(expected, size1);
        Assert.AreEqual(expected, size2);

    }
}