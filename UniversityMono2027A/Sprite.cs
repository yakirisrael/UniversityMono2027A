using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace UniversityMono2027A;

public class Sprite : GameObject, IDrawable
{
    public Spritesheet _spritesheet;
    public Color _color = Color.White;
    public Vector2 _origin = new (0.5f, 0.5f);
    public int _sortingOrder = 0;
    public SpriteEffects _effects = SpriteEffects.None;
    


    public Sprite(string name)
    {
        _spritesheet = SpriteManager.GetSprite(name);
    }

    public new void Update(GameTime gameTime)
    {
   
    }


    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(
            _spritesheet.texture,
            _tm._position,
            _spritesheet[2, 2], // We stop here, we manage to get one frame of sprtitesheets
            _color,
            MathHelper.ToRadians( _tm._rotation),
            _origin,
            _tm._scale,
            _effects,
            _sortingOrder
            );
    }
    

}