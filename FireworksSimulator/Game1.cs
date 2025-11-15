using DrawingLib.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ShapeLib;
using System.Collections.Generic;
using Fireworks;
using System;
using ShapeLib;
namespace FireworksSimulator;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private IShapesRenderer _shapeRenderer;
    private SpritesRenderer _spriteRenderer; 
    private CustomMouse _mouse = CustomMouse.Instance;
    private CustomKeyboard _keyboard = CustomKeyboard.Instance;
    private RenderTarget2D _renderTarget;
    private Screen _screen;
    private Color _backgroundColor = Color.Black;
    private FireworkEnvironment _fireworkEnv;
    private Texture2D _fadeTexture;
    private ShapesFactory _shapeFactory = new ShapesFactory();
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
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _spriteRenderer = new SpritesRenderer(GraphicsDevice);
        _shapeRenderer = new ShapesRenderer(GraphicsDevice);
        _renderTarget = new RenderTarget2D(
            GraphicsDevice,
            900,
            800,
            false,
            SurfaceFormat.Color,
            DepthFormat.None,
            0,
            RenderTargetUsage.PreserveContents
        );
        _screen = new Screen(_renderTarget, GraphicsDevice);
        _fireworkEnv = new FireworkEnvironment();

        _fadeTexture = new Texture2D(GraphicsDevice, 1, 1);

        _fadeTexture.SetData(new[] { Color.White });
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
        _mouse.Update();
        _keyboard.Update();
        HandleSpace();
        HandleCircle();
        HandleRectangle();
        HandleHexagone();
        HandleCustomDisplay();
        _fireworkEnv.Update();
        _fireworkEnv.Clear();
        base.Update(gameTime);
    }

private void HandleCustomDisplay()
{
    if (_keyboard.IsKeyClicked(Keys.L))
    {
        Random rand = new Random();
        float randX = rand.Next(0, _screen.Width);
        float randLifespan = rand.Next(50, 75);
        Vector launchVelocity = new Vector(0, (float)rand.NextDouble() * (-10 - (-15)) + (-15));
        Colour c = new Colour(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));

        
        //Horizontal Rectangle
        IShape hR = _shapeFactory.CreateRectangle(-60, -10, 120, 20, c);
        IExplosionPattern hP = new ShapeExplosionPattern(hR);
        IFirework f = FireworkFactory.CreateFireworkDisplay(randX, _screen.Height, randX, _screen.Height, c, randLifespan, hP, launchVelocity);
        
        //Vertical Rectangle
        IShape vR = _shapeFactory.CreateRectangle(-10, -60, 20, 120, c);
        IExplosionPattern vP = new ShapeExplosionPattern(vR);
        IFirework f2 = FireworkFactory.CreateFireworkDisplay(randX, _screen.Height, randX, _screen.Height, c, randLifespan, vP, launchVelocity);
        
        //Hexagone
        IShape hex = _shapeFactory.CreateHexagone(0,0,150,c);
        IExplosionPattern hexP = new ShapeExplosionPattern(hex);
        IFirework f4 = FireworkFactory.CreateFireworkDisplay(randX, _screen.Height, randX, _screen.Height, c, randLifespan, hexP, launchVelocity);

        //Circle
        IShape circle = _shapeFactory.CreateCircle(0,0, 130, c);
        IExplosionPattern circlePattern = new ShapeExplosionPattern(circle);
        IFirework f3 = FireworkFactory.CreateFireworkDisplay(randX, _screen.Height, randX, _screen.Height, c, randLifespan, circlePattern, launchVelocity);
        
        _fireworkEnv.AddFirework(f);
        _fireworkEnv.AddFirework(f2);
        _fireworkEnv.AddFirework(f3);
        _fireworkEnv.AddFirework(f4);
    }
}
    private void HandleSpace()
    {
        if (_keyboard.IsKeyClicked(Keys.Space))
        {
            Random rand = new Random();
            IExplosionPattern eP = new ExplosionPattern();
            Colour c = new Colour(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
            IFirework f = FireworkFactory.CreateFirework(_screen.Width, _screen.Height, c, eP);
            _fireworkEnv.AddFirework(f);
        }
    }

    private void HandleRectangle()
    {
        if (_keyboard.IsKeyClicked(Keys.R))
        {
            Random rand = new Random();
            Colour c = new Colour(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));

            float width = rand.Next(100, 200);
            float height = rand.Next(50, 150);
            
            IShape rectangle = _shapeFactory.CreateRectangle(-width/2, -height/2, width, height, c);
            IExplosionPattern eP = new ShapeExplosionPattern(rectangle);
            IFirework f = FireworkFactory.CreateFirework(_screen.Width, _screen.Height, c, eP);
            _fireworkEnv.AddFirework(f);
        }
    }

    private void HandleCircle()
    {
        if (_keyboard.IsKeyClicked(Keys.C))
        {
            Random rand = new Random();
            Colour c = new Colour(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));

            float radius = rand.Next(50, 100);
            IShape circle = _shapeFactory.CreateCircle(0, 0, radius, c);

            IExplosionPattern eP = new ShapeExplosionPattern(circle);
            IFirework f = FireworkFactory.CreateFirework(_screen.Width, _screen.Height, c, eP);
            _fireworkEnv.AddFirework(f);
        }
    }
    private void HandleHexagone()
    {
        if (_keyboard.IsKeyClicked(Keys.H))
        {
            Random rand = new Random();
            Colour c = new Colour(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
            
            float radius = rand.Next(50, 100);
            IShape hexagone = _shapeFactory.CreateHexagone(0, 0, radius, c);

            IExplosionPattern eP = new ShapeExplosionPattern(hexagone);
            IFirework f = FireworkFactory.CreateFirework(_screen.Width, _screen.Height, c, eP);
            _fireworkEnv.AddFirework(f);
        }
    }

    protected override void Draw(GameTime gameTime)
    {
        _screen.Set();
        _spriteRenderer.Begin(true);
        _spriteRenderer.Draw(_fadeTexture, new Rectangle(0, 0, _screen.Width, _screen.Height), Color.Black * 0.1f);
        _spriteRenderer.End();
        _shapeRenderer.Begin();

        foreach (IFirework f in _fireworkEnv.Fireworks)
        {
            if (!f.Launcher.Done)
            {
                _shapeRenderer.DrawShape(f.Launcher.Circle);
            }
            else if (f.Launcher.Done && f.Particles.Count > 0)
            {

                foreach (IParticle p in f.Particles)
                {
                    _shapeRenderer.DrawShape(p.Circle);

                }
            }
        }

        _shapeRenderer.End();
        // TODO: Add your drawing code here
        _screen.UnSet();
        _screen.Present(_spriteRenderer);
        base.Draw(gameTime);
    }
}
