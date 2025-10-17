using DrawingLib.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ShapeLib;
using System.Collections.Generic;
using Fireworks;
using System;
namespace FireworksSimulator;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private IShapesRenderer _shapeRenderer;
    private SpritesRenderer _spriteRenderer; 
    // private List<ICircle> _circles;
    // private List<IRectangle> _rectangles;
    // private List<IShape> _shapes;
    // private List<IParticle> _particles;
    // private float _circleRadius;
    // private Colour _circleColour;
    private float _recWidth;
    private float _recHeight;
    private Colour _recColour;
    private CustomMouse _mouse = CustomMouse.Instance;
    private CustomKeyboard _keyboard = CustomKeyboard.Instance;
    private RenderTarget2D _renderTarget;
    private Screen _screen;
    private ShapesFactory _factory;
    // private ParticleFactory _particleFactory = new ParticleFactory();
    private Color _backgroundColor = Color.White;
    // private float _particleLifespan;
    // private float _min = -10;
    // private float _max = 10;

    private FireworkEnvironment _fireworkEnv;
    private Texture2D _fadeTexture;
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
        // _particleLifespan = 255;
        // _circleRadius = 10;
        // _circleColour = new Colour(32, 22, 176);
        _recWidth = 300;
        _recHeight = 250;
        _recColour = new Colour(32, 22, 176);
        // _circles = new List<ICircle>();
        // _rectangles = new List<IRectangle>();
        // _shapes = new List<IShape>();
        // _particles = new List<IParticle>();
        // TODO: use this.Content to load your game content here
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
        if (_keyboard.IsKeyDown(Keys.Space))
        {
            Random rand = new Random();
            IExplosionPattern eP = new ExplosionPattern();
            Colour c = new Colour((int)rand.NextInt64() * 255, (int)rand.NextInt64() * 255, (int)rand.NextInt64() * 255);
            IFirework f = new Firework(_screen.Width, _screen.Height, c, eP);
            _fireworkEnv.AddFirework(f);
        }
        // if (_mouse.IsLeftButtonClicked())
        // {
        //     //add a circle
        //     var pos = _mouse.GetScreenPosition(_screen);
        //     if (pos != null)
        //     {
        //         IParticle particle = _particleFactory.CreateParticle(pos.Value.X, pos.Value.Y, _circleColour, _particleLifespan, _circleRadius);
        //         particle.ApplyGravity();
        //         Random rand = new Random();
        //         float randX = (float)rand.NextDouble() * (_max - _min) + _min;
        //         float randY = (float)rand.NextDouble() * (_max - _min) + _min;
        //         particle.ApplyVelocity(new Vector(randX, randY));
        //        _particles.Add(particle); 
        //     }

        // }
        // if (_mouse.IsRightButtonClicked())
        // {
        //     //add a rectangle
        //     var pos = _mouse.GetScreenPosition(_screen);
        //     if (pos != null)
        //     {
        //       _shapes.Add(_factory.CreateRectangle(pos.Value.X, pos.Value.Y, _recWidth, _recHeight, _recColour));  
        //     }

        // }
        // if (_mouse.IsMiddleButtonClicked())
        // {
        //     //clear shapes
        //     _shapes.Clear();
        //     _particles.Clear();
        // }
        // // TODO: Add your update logic here
        // foreach(IParticle particle in _particles) {
        //     particle.Update();

        // }
        _fireworkEnv.Update();
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _screen.Set();
        GraphicsDevice.Clear(_backgroundColor);
        _spriteRenderer.Begin(false);
        _spriteRenderer.Draw(_fadeTexture, new Rectangle(0, 0, _screen.Width, _screen.Height), Color.Black * 0.1f);
        _spriteRenderer.End();
        _shapeRenderer.Begin();
        // foreach (IShape shape in _shapes)
        // {
        //     _shapeRenderer.DrawShape(shape);
        // }
        // foreach (IParticle particle in _particles)
        // {
        //     if (!particle.Done)
        //     {
        //         _shapeRenderer.DrawShape(particle.Circle);
        //     }


        // }
        foreach (IFirework f in _fireworkEnv.Fireworks)
        {
            if (!f.Launcher.Done)
            {
                _shapeRenderer.DrawShape(f.Launcher.Circle);
            }
            else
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
