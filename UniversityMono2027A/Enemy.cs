using Microsoft.Xna.Framework;

namespace UniversityMono2027A;

public class Enemy : Sprite
{
    public Enemy() : base("RedBird")
    {
    }
    
    public new void Start()
    {
        base.Start();
        
        _tm._scale = new Vector2(0.2f, 0.2f);
    }

    public new void Update(GameTime gameTime)
    {
        base.Update(gameTime);
    }
}