using DrawingLib.Input;
using DrawingLib.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;
public class CustomMouse : ICustomMouse
{
    public static CustomMouse Instance { get; } = new();
    public Point WindowPosition { get => Current.Position; }
    public MouseState Previous { get; set; }
    public MouseState Current { get; set; }

    private CustomMouse()
    {
        Previous = Mouse.GetState();
        Current = Mouse.GetState();
    }
    public Vector2? GetScreenPosition(IScreen screen)
    {
        Rectangle rec = screen.CalculateDestinationRectangle();
        int sY = rec.Y;
        int sX = rec.X;
        int scaledHeight = rec.Height;
        int scaledWidth = rec.Width;
        if (WindowPosition.X < sX || WindowPosition.X > sX + scaledWidth || WindowPosition.Y < sY || WindowPosition.Y > sY + scaledHeight)
        {
            return null;
        }
        int relativeX = WindowPosition.X - sX;
        int relativeY = WindowPosition.Y - sY;
        float screenX = relativeX * screen.Width / scaledWidth;
        float screenY = relativeY * screen.Height / scaledHeight;
        Vector2 vector = new Vector2(screenX, screenY);
        return vector;
    }
    public bool IsLeftButtonClicked()
    {
        return Current.LeftButton == ButtonState.Pressed && Previous.LeftButton == ButtonState.Released;
    }
    public bool IsLeftButtonDown()
    {
        return Current.LeftButton == ButtonState.Pressed;
    }
    public bool IsLeftButtonUp()
    {
        return Previous.LeftButton == ButtonState.Released;
    }
    public bool IsMiddleButtonClicked()
    {
        return Current.MiddleButton == ButtonState.Pressed && Previous.MiddleButton == ButtonState.Released;
    }
    public bool IsMiddleButtonDown()
    {
        return Current.MiddleButton == ButtonState.Pressed;
    }
    public bool IsRightButtonClicked()
    {
         return Current.RightButton == ButtonState.Pressed && Previous.RightButton == ButtonState.Released;
    }
    public bool IsRightButtonDown()
    {
        return Current.RightButton == ButtonState.Pressed;
    }
    public void Update()
    {
        Previous = Current;
        Current = Mouse.GetState();
    }
}