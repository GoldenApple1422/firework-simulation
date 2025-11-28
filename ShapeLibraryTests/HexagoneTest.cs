namespace ShapeLibraryTests;
using ShapeLib;
[TestClass]
public sealed class HexagoneTest
{
    [TestMethod]
    public void HexagoneVerticesTest()
    {
        Hexagone hex = new Hexagone(200, 200, 50, new Colour(20, 20, 20));

        List<Vector> vertices = hex.Vertices;

        List<Vector> expected =
        [
            new Vector(250, 200),
            new Vector(225, 243),
            new Vector(175, 243),
            new Vector(150, 200),
            new Vector(175, 157),
            new Vector(225, 157),
        ];
        for (int i = 0; i < vertices.Count; i++)
        {
            Assert.AreEqual(expected[i].X, Math.Round(vertices[i].X));
            Assert.AreEqual(expected[i].Y, Math.Round(vertices[i].Y));
        }
    }
}