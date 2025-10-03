
using DrawingLib.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
public class Screen : IScreen
{
    public Screen(RenderTarget2D target, GraphicsDevice graphicsDevice)
    {
        Target = target;
        IsSet = false;
        GraphicsDevice = graphicsDevice;
        Width = Target.Width;
        Height = Target.Height;
    }
    public RenderTarget2D Target { get; set; }
    public int Height { get; set; }
    public GraphicsDevice GraphicsDevice{ get; set; }
    public int Width { get; set; }
    public bool IsSet{ get; set; }

    public Rectangle CalculateDestinationRectangle()
    {
        int windowHeight = GraphicsDevice.Viewport.Height;
        int windowWidth = GraphicsDevice.Viewport.Width;
        double screenRatio = (double)Width / Height;
        double windowRatio = (double)windowWidth / windowHeight;
        int scaledWidth = Width;
        int scaledHeight = Height;
        int sX = 0;
        int sY = 0;
        if (windowRatio > screenRatio)
        {
            scaledWidth = (int)(windowHeight * screenRatio);
            scaledHeight = windowHeight;
            sX = (windowWidth - scaledWidth) / 2;
        }
        else if (screenRatio > windowRatio)
        {
            scaledHeight = (int)(windowWidth / screenRatio);
            scaledWidth = windowWidth;
            sY = (windowHeight - scaledHeight) / 2;

        }
        Rectangle rectangle = new Rectangle(sX, sY, scaledWidth, scaledHeight);
        return rectangle;
    }

    public void Dispose()
    {
        Target?.Dispose();
    }

    public void Present(ISpritesRenderer spritesRenderer, bool textureFiltering = true)
    {
        if (spritesRenderer == null) throw new ArgumentNullException();
        Rectangle rectangle = CalculateDestinationRectangle();
        spritesRenderer.Begin(textureFiltering);
        spritesRenderer.Draw(Target, rectangle, Color.White);
        spritesRenderer.End();
    }

    public void Set()
    {
        if (IsSet) throw new Exception("Target already set");
        GraphicsDevice.SetRenderTarget(Target);
        IsSet = true;
    }

    public void UnSet()
    {
        if (!IsSet) throw new Exception("Target already unset");
        GraphicsDevice.SetRenderTarget(null);
        IsSet = false;
    }
}