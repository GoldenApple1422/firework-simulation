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
    private CustomMouse _mouse = CustomMouse.Instance;
    private CustomKeyboard _keyboard = CustomKeyboard.Instance;
    private RenderTarget2D _renderTarget;
    private Screen _screen;
    private Color _backgroundColor = Color.Black;
    private FireworkEnvironment _fireworkEnv;
    private Texture2D _fadeTexture;
    private ShapesFactory _shapeFactory = new ShapesFactory();
    private IRectangle _gameRec;
    private Random _rand = new Random();
    private bool _gameOn = false;

    // https://gamedev.stackexchange.com/questions/81411/how-to-have-an-event-occur-after-x-seconds
    private const float _delay = 2;
    private float _remainingDelay = _delay;
    SpriteFont _spriteFont;

    private int _gameScore = 0;

    private ICircle _target;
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
        // _spriteFont = Content.Load<SpriteFont>("ScoreFont");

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
        
        Colour c = new Colour(255, 255,255);
        _gameRec = _shapeFactory.CreateRectangle(_screen.Width/2, 35, 65, 15, c );

        _fireworkEnv = new FireworkEnvironment();

        _fadeTexture = new Texture2D(GraphicsDevice, 1, 1);

        _fadeTexture.SetData(new[] { Color.White });
        _spriteFont = Content.Load<SpriteFont>("DefaultFont");
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
        _mouse.Update();
        _keyboard.Update();
        HandleMouse();
        if(_target == null)
        {
           HandleSpace();
        }
        else
        {
            HandleTarget();
        }
        
        HandleCircle();
        HandleRectangle();
        HandleHexagone();
        HandleCustomDisplay();
        HandleGame(gameTime);
        _fireworkEnv.Update();
        if (_gameOn)
        {
            CheckFireworkCollision();
        }
        
        _fireworkEnv.Clear();
        base.Update(gameTime);
    }
    private void HandleMouse()
    {
        if (_mouse.IsLeftButtonClicked())
        {
            var pos = _mouse.GetScreenPosition(_screen);
            if(_target == null && pos != null)
            {
                _target = _shapeFactory.CreateCircle(pos.Value.X, pos.Value.Y, 20, new Colour(100, 100, 100)); 
            }else if (pos != null)
            {
                Vector v = new Vector(pos.Value.X, pos.Value.Y);
                _target.Center =  v;
            }
        }else if (_mouse.IsRightButtonClicked())
        {
            _target = null;
        }
    }
    //Checks if fireworks hit the rectangles
    private void CheckFireworkCollision()
    {
    foreach (var f in _fireworkEnv.Fireworks)
    {
        if (!f.Launcher.Done)
        {
            if (HitRectangle(f.Launcher.Position))
            {
                _gameScore ++;
                f.Launcher.Done = true;
            }
        }
        }
    }
    //Handles the game controls
    public void HandleGame(GameTime gameTime)
    {
        if (_keyboard.IsKeyClicked(Keys.G))
        {
            _gameOn = !_gameOn;
        }
        if (_gameOn)
        {

            HandleGameRec();
            var timer = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _remainingDelay -= timer;

            if (_remainingDelay <= 0)
            {

                _remainingDelay = _delay;
                HandleGameFirework();
            }
        }
        else
        {
            _gameScore = 0;
        }
    }

    private void HandleGameFirework()
    {
        float randX = _rand.Next(0, _screen.Width);
        float lifespan = 80;
        Vector launchVelocity = new Vector(0, (float)_rand.NextDouble() * (-15 - (-20)) + (-20));
        Colour c = new Colour(_rand.Next(0, 256), _rand.Next(0, 256), _rand.Next(0, 256));
        IExplosionPattern eP = new ExplosionPattern();
        IFirework f = FireworkFactory.CreateFireworkDisplay(randX, _screen.Height, randX, _screen.Height, c, lifespan, eP, launchVelocity);
        _fireworkEnv.AddFirework(f);
    }
    private bool HitRectangle(Vector launchPos)
    {
         return launchPos.X >= _gameRec.X &&
           launchPos.X <= _gameRec.X + _gameRec.Width &&
           launchPos.Y >= _gameRec.Y &&
           launchPos.Y <= _gameRec.Y + _gameRec.Height;
    }
    private void HandleGameRec()
    {
            if (_keyboard.IsKeyDown(Keys.Left))
            {
                if (_gameRec.X - 10 > 1)
                {
                    _gameRec.X -= 10;
                }
            }else if (_keyboard.IsKeyDown(Keys.Right))
            {
                if (_gameRec.X + 10 < _screen.Width)
                {
                    _gameRec.X += 10;
                }
            }      
    }
    private void HandleCustomDisplay()
    {
        if (_keyboard.IsKeyClicked(Keys.L))
        {
            float randX = _rand.Next(0, _screen.Width);
            float randLifespan = _rand.Next(50, 75);
            Vector launchVelocity = new Vector(0, (float)_rand.NextDouble() * (-10 - (-15)) + (-15));
            Colour c = new Colour(_rand.Next(0, 256), _rand.Next(0, 256), _rand.Next(0, 256));

            
            //Horizontal Rectangle
            IShape hR = _shapeFactory.CreateRectangle(-60, -10, 120, 20, c);
            IExplosionPattern hP = new ShapeExplosionPattern(hR);
            IFirework f = FireworkFactory.CreateFireworkDisplay(randX, _screen.Height, randX, _screen.Height, c, randLifespan, hP, launchVelocity);
            
            //Vertical Rectangle
            IShape vR = _shapeFactory.CreateRectangle(-10, -60, 20, 120, c);
            IExplosionPattern vP = new ShapeExplosionPattern(vR);
            IFirework f2 = FireworkFactory.CreateFireworkDisplay(randX, _screen.Height, randX, _screen.Height, c, randLifespan, vP, launchVelocity);

            //Circle
            IShape circle = _shapeFactory.CreateCircle(0,0, 130, c);
            IExplosionPattern circlePattern = new ShapeExplosionPattern(circle);
            IFirework f3 = FireworkFactory.CreateFireworkDisplay(randX, _screen.Height, randX, _screen.Height, c, randLifespan, circlePattern, launchVelocity);

            //Hexagone
            IShape hex = _shapeFactory.CreateHexagone(0,0,150,c);
            IExplosionPattern hexP = new ShapeExplosionPattern(hex);
            IFirework f4 = FireworkFactory.CreateFireworkDisplay(randX, _screen.Height, randX, _screen.Height, c, randLifespan, hexP, launchVelocity);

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
            IExplosionPattern eP = new ExplosionPattern();
            Colour c = new Colour(_rand.Next(0, 256), _rand.Next(0, 256), _rand.Next(0, 256));
            IFirework f = FireworkFactory.CreateFirework(_screen.Width, _screen.Height, c, eP);
            _fireworkEnv.AddFirework(f);
        }
    }
    private void HandleTarget()
    {
        if (_keyboard.IsKeyClicked(Keys.Space))
        {
            float randLifespan = _rand.Next(50, 75);
            float randX = _rand.Next(0, _screen.Width);
            Vector origin = new Vector(randX, _screen.Height);
            Vector direction = _target.Center - origin;
            direction = Vector.Normalize(direction);
            Vector launchVelocity = direction * 15f;
            Colour c = new Colour(_rand.Next(0, 256), _rand.Next(0, 256), _rand.Next(0, 256));
            IExplosionPattern eP = new ExplosionPattern();
            IFirework f = FireworkFactory.CreateFireworkDisplay(randX, _screen.Height, randX, _screen.Height, c, randLifespan,eP, launchVelocity);
            _fireworkEnv.AddFirework(f);
        }
    }

    private void HandleRectangle()
    {
        if (_keyboard.IsKeyClicked(Keys.R))
        {
            Colour c = new Colour(_rand.Next(0, 256), _rand.Next(0, 256), _rand.Next(0, 256));

            float width = _rand.Next(100, 200);
            float height = _rand.Next(50, 150);
            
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
            Colour c = new Colour(_rand.Next(0, 256), _rand.Next(0, 256), _rand.Next(0, 256));

            float radius = _rand.Next(50, 100);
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
            Colour c = new Colour(_rand.Next(0, 256), _rand.Next(0, 256), _rand.Next(0, 256));
            
            float radius = _rand.Next(50, 100);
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
        if (_gameOn)
        {
            _shapeRenderer.DrawShape(_gameRec);
        }
        if(_target != null)
        {
            _shapeRenderer.DrawShape(_target);
        }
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
         if (_gameOn)
        {
            _spriteBatch.Begin();
            _spriteBatch.DrawString(_spriteFont,_gameScore.ToString(), new Vector2(50, 50), Color.Aqua);
            _spriteBatch.End(); 
        }
        _screen.UnSet();
        _screen.Present(_spriteRenderer);
        base.Draw(gameTime);
    }
}
