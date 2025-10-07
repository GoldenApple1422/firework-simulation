using DrawingLib.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ShapeLib;
using System.Collections.Generic;

namespace FireworksSimulator;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private IShapesRenderer _shapeRenderer;
    private SpritesRenderer _spriteRenderer; 
    private List<ICircle> _circles;
    private List<IRectangle> _rectangles;
   
    private float _circleRadius;
    private Colour _circleColour;
    private float _recWidth;
    private float _recHeight;
    private Colour _recColour;
    private CustomMouse _mouse = CustomMouse.Instance;
    private CustomKeyboard _keyboard = CustomKeyboard.Instance;
    private RenderTarget2D _renderTarget;
    private Screen _screen;
    private ShapesFactory _factory;
    private Color _backgroundColor = Color.White; 
    
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        Window.AllowUserResizing = true;
        base.Initialize();
    }

    protected override void LoadContent()

    {
        _factory = new ShapesFactory();
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _spriteRenderer = new SpritesRenderer(GraphicsDevice);
        _shapeRenderer = new ShapesRenderer(GraphicsDevice);
        _renderTarget = new RenderTarget2D(GraphicsDevice, 800, 600);
        _screen = new Screen(_renderTarget, GraphicsDevice);
        _circleRadius = 50;
        _circleColour = new Colour(200, 200, 200);
        _recWidth = 100;
        _recHeight = 100;
        _recColour = new Colour(150, 150, 150);
        _circles = new List<ICircle>();
        _rectangles = new List<IRectangle>();
        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
        _mouse.Update();
        _keyboard.Update();
        if (_mouse.IsLeftButtonClicked())
        {
            //add a circle
            var pos = _mouse.GetScreenPosition(_screen);
            if (pos != null)
            {
               _circles.Add(_factory.CreateCircle(pos.Value.X, pos.Value.Y, _circleRadius, _circleColour)); 
            }
            
        }
        if (_mouse.IsRightButtonClicked())
        {
            //add a rectangle
            var pos = _mouse.GetScreenPosition(_screen);
            if (pos != null)
            {
              _rectangles.Add(_factory.CreateRectangle(pos.Value.X, pos.Value.Y, _recWidth, _recHeight, _recColour));  
            }
            
        }
        if (_mouse.IsMiddleButtonClicked())
        {
            //clear shapes
            _circles.Clear();
            _rectangles.Clear();
        }
        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _screen.Set();
        GraphicsDevice.Clear(_backgroundColor);
        _shapeRenderer.Begin();
        foreach (IRectangle rec in _rectangles)
        {
            _shapeRenderer.DrawShape(rec);
        }
        foreach (ICircle circle in _circles)
        {
            _shapeRenderer.DrawShape(circle);
        }
        _shapeRenderer.End();
        // TODO: Add your drawing code here
        _screen.UnSet();
        _screen.Present(_spriteRenderer);
        base.Draw(gameTime);
    }
}
