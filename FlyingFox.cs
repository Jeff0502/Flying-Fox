using FlyingFox.Systems;
using FlyingFox.ECS;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using FlyingFox.Components;
using System.Reflection.Metadata;

namespace FlyingFox
{
    public class Flyingfox : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        // The bounds of the map
        public readonly static int MAP_WIDTH = 640, MAP_HEIGHT = 360;

        // The bounds of the virtual game window 
        private const int VIRTUAL_WIDTH = 640, VIRTUAL_HEIGHT = 360;

        // The bounds of the screen
        private int SCREEN_WIDTH, SCREEN_HEIGHT;

        public readonly static float GRAVITY = 1, PLAYER_SPEED = 5;

        public const int REFRESH_RATE = 60;

        private Registry registry;

        private RenderTarget2D renderTarget;

        public static TextureAtlas textureAtlas;

        private SystemManager systemManager = new SystemManager();

        private Matrix scale;

        private RectCollider r1 = new RectCollider(new Vector2(5, 20), 10, 10);

        private RectCollider r2 = new RectCollider(new Vector2(10, 20), 10, 10);

        private ColliderSystem colliderSystem;

        public static Texture2D debugTexture;

        public Flyingfox()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _graphics.IsFullScreen = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            registry = new Registry(100);

            colliderSystem = new ColliderSystem(registry, MAP_WIDTH, MAP_HEIGHT, 30);
            registry.AddComponent(2, r1);
            registry.AddComponent(3, r2);

            colliderSystem.RegisterColliders(registry);

            // Create the virtual 'display'

            SCREEN_WIDTH = _graphics.GraphicsDevice.Adapter.CurrentDisplayMode.Width;
            SCREEN_HEIGHT = _graphics.GraphicsDevice.Adapter.CurrentDisplayMode.Height;

            _graphics.PreferredBackBufferWidth = SCREEN_WIDTH;
            _graphics.PreferredBackBufferHeight = SCREEN_HEIGHT;
            _graphics.ApplyChanges();

            renderTarget = new RenderTarget2D(_graphics.GraphicsDevice, VIRTUAL_WIDTH, VIRTUAL_HEIGHT);

            scale = Matrix.CreateScale((float)SCREEN_WIDTH / VIRTUAL_WIDTH, (float)SCREEN_HEIGHT / VIRTUAL_HEIGHT, 1.0f);


            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            textureAtlas = new TextureAtlas(Content.Load<Texture2D>("assets"), GraphicsDevice);
            debugTexture = Content.Load<Texture2D>("DebugTexture");

            systemManager.AddSystem(new PlayerSystem(registry));
            systemManager.AddSystem(new RigidbodySystem(registry));
            systemManager.AddSystem(new SpriteSystem(registry));
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            systemManager.Update(registry, deltaTime);
            r1.Update();
            r2.Update();

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            // Draw to rendertarget 'backbuffer'
            _spriteBatch.GraphicsDevice.SetRenderTarget(renderTarget);
            _spriteBatch.GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();
            systemManager.Draw(registry, _spriteBatch);


            r1.Draw(_spriteBatch);
            r2.Draw(_spriteBatch);

            _spriteBatch.End();

            // Draw to screen
            _spriteBatch.GraphicsDevice.SetRenderTarget(null);
            _spriteBatch.Begin(SpriteSortMode.FrontToBack, null, SamplerState.PointClamp, null, null, null, scale);
            _spriteBatch.Draw(renderTarget, Vector2.Zero, Color.White);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }

}
