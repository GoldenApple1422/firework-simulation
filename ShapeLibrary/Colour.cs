namespace ShapeLib;
public struct Colour
{
    public int Red { get; }
    public int Green { get; }
    public int Blue { get; }
    public Colour(int red, int green, int blue)
    {
        int minVal = 0;
        int maxVal = 255;
        bool isOutOfRange = false;
        if (red > maxVal || red < minVal) isOutOfRange = true;
        if (green > maxVal || green < minVal) isOutOfRange = true;
        if (blue > maxVal || blue < minVal) isOutOfRange = true;
        if (isOutOfRange) throw new ArgumentException($"Value must be between {minVal} and {maxVal}");

        Red = red;
        Green = green;
        Blue = blue;
    }
    public static Colour operator +(Colour c1, Colour c2)
    {
        int r = CheckAddRange(c1.Red, c2.Red);
        int g = CheckAddRange(c1.Green, c2.Green);
        int b = CheckAddRange(c1.Blue, c2.Blue);
        return new Colour(r, g, b);
    }
    public static Colour operator -(Colour c1, Colour c2)
    {
        int r = CheckMinusRange(c1.Red, c2.Red);
        int g = CheckMinusRange(c1.Green, c2.Green);
        int b = CheckMinusRange(c1.Blue, c2.Blue);
        return new Colour(r, g, b);
    }
    public static Colour operator *(Colour c1, int num)
    {
        int r = CheckMultRange(c1.Red, num);
        int g = CheckMultRange(c1.Green, num);
        int b = CheckMultRange(c1.Blue, num);

        return new Colour(r, g, b);
    }
    public static bool operator ==(Colour c1, Colour c2)
    {
        return c1.Red == c2.Red && c1.Green == c2.Green && c1.Blue == c2.Blue;
    }
    public static bool operator !=(Colour c1, Colour c2)
    {
        return c1.Red == c2.Red && c1.Green == c2.Green && c1.Blue == c2.Blue;
    }
    public static int CheckAddRange(int c1, int c2)
    {
        int maxValue = 255;
        int minValue = 0;
        if (c1 + c2 > maxValue) return maxValue;
        if (c1 + c2 < 0) return minValue;
        return c1 + c2;

    }
    public static int CheckMinusRange(int c1, int c2)
    {
        int maxValue = 255;
        int minValue = 0;
        if (c1 - c2 < minValue) return minValue;
        if (c1 - c2 > maxValue) return maxValue;
        return c1 - c2;

    }
    public static int CheckMultRange(int c1, int c2)
    {
        int maxValue = 255;
        int minValue = 0;
        if (c1 * c2 < minValue) return minValue;
        if (c1 * c2 > maxValue) return maxValue;
        return c1 * c2;
    }

    public override string ToString()
    {
        return $"({Red}, {Green}, {Blue})";
    }
}