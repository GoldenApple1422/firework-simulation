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
        if (_keyboard.IsKeyClicked(Keys.Space))
        {
            Random rand = new Random();
            IExplosionPattern eP = new ExplosionPattern();
            Colour c = new Colour(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
            IFirework f = FireworkFactory.CreateFirework(_screen.Width, _screen.Height, c, eP);
            _fireworkEnv.AddFirework(f);
        }
        if (_keyboard.IsKeyClicked(Keys.R))
        {
            Random rand = new Random();
            Colour c = new Colour(rand.Next(0, 256), rand.Next(0, 256), rand.Next(0, 256));
            float randX = rand.Next(0, _screen.Width);
            float randY = rand.Next(0, _screen.Height);
            IExplosionPattern eP = new ShapeExplosionPattern(_shapeFactory.CreateRectangle(randX, randY, 200, 300, c));
            IFirework f = FireworkFactory.CreateFirework(_screen.Width, _screen.Height, c, eP);
            _fireworkEnv.AddFirework(f);
        }
        _fireworkEnv.Update();
        _fireworkEnv.Clear();
        base.Update(gameTime);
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
            else if(f.Launcher.Done && f.Particles.Count > 0)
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
