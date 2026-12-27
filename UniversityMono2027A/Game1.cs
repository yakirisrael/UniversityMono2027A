using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace UniversityMono2027A;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Player player = null;
    private Enemy enemy = null;
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferHeight = 1080;
        _graphics.PreferredBackBufferWidth = 1920;
        _graphics.IsFullScreen = true;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        SpriteManager._content = Content;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        
        SpriteManager.AddSprite(
            "pacman", "Images/pacman", 1, 1);
        
        SpriteManager.AddSprite(
            "RedBird", "Images/Birds/Bird1_1", 4, 4);
        
        // TODO: use this.Content to load your game content here

        Start();
    }

    void Start()
    {
        player = new Player();
        enemy = new Enemy();
        
        player.Start();
        enemy.Start();
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        Vector2 pos = new Vector2(
            (_graphics.PreferredBackBufferWidth - player._spritesheet.texture.Width) * 0.5f,
            (_graphics.PreferredBackBufferHeight - player._spritesheet.texture.Height) * 0.5f);
        
        player.Update(gameTime);
        enemy.Update(gameTime);
        
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
    
        _spriteBatch.Begin();
        
        player.Draw(_spriteBatch);
        enemy.Draw(_spriteBatch);
        
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}