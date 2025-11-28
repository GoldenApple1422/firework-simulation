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
    // private List<ICircle> _circles;
    // private List<IRectangle> _rectangles;
    private List<IShape> _shapes;
   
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
        _renderTarget = new RenderTarget2D(GraphicsDevice, 900, 800);
        _screen = new Screen(_renderTarget, GraphicsDevice);
        _circleRadius = 50;
        _circleColour = new Colour(32, 22, 176);
        _recWidth = 300;
        _recHeight = 250;
        _recColour = new Colour(32, 22, 176);
        // _circles = new List<ICircle>();
        // _rectangles = new List<IRectangle>();
        _shapes = new List<IShape>();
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
               _shapes.Add(_factory.CreateCircle(pos.Value.X, pos.Value.Y, _circleRadius, _circleColour)); 
            }
            
        }
        if (_mouse.IsRightButtonClicked())
        {
            //add a rectangle
            var pos = _mouse.GetScreenPosition(_screen);
            if (pos != null)
            {
              _shapes.Add(_factory.CreateRectangle(pos.Value.X, pos.Value.Y, _recWidth, _recHeight, _recColour));  
            }
            
        }
        if (_mouse.IsMiddleButtonClicked())
        {
            //clear shapes
            _shapes.Clear();
        }
        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _screen.Set();
        GraphicsDevice.Clear(_backgroundColor);
        _shapeRenderer.Begin();
        foreach (IShape shape in _shapes)
        {
            _shapeRenderer.DrawShape(shape);
        }
        _shapeRenderer.End();
        // TODO: Add your drawing code here
        _screen.UnSet();
        _screen.Present(_spriteRenderer);
        base.Draw(gameTime);
    }
}
