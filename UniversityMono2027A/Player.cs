using Microsoft.Xna.Framework;

namespace UniversityMono2027A;

public class Player : Sprite
{
    public new void Update(GameTime gameTime)
    {
        _tm._position += Vector2.One;
        base.Update(gameTime);
    }
}