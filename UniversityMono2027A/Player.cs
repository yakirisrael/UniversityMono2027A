using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace UniversityMono2027A;

public class Player : Sprite
{
    public float _speed = 1.0f;

    public Player() : base("pacman")
    {
    }

    public new void Start()
    {
        base.Start();
        
        

        _tm._scale = new Vector2(0.3f, 0.3f);
        _speed = 300.0f;
    }
    public new void Update(GameTime gameTime)
    {
        Vector2 movement = Vector2.Zero;

        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (Keyboard.GetState().IsKeyDown(Keys.W))
        {
            movement.Y += -1;
        }
        if (Keyboard.GetState().IsKeyDown(Keys.S))
        {
            movement.Y += 1;
        }
        if (Keyboard.GetState().IsKeyDown(Keys.A))
        {
            _effects = SpriteEffects.FlipHorizontally;
             movement.X += -1;
        }
        if (Keyboard.GetState().IsKeyDown(Keys.D))
        {
            _effects = SpriteEffects.None;
            movement.X += 1;
        }

        movement = movement * _speed * deltaTime;
        
        _tm._position += movement;
        
        
        base.Update(gameTime);
    }


}