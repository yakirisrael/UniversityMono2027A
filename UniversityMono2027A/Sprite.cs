using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace UniversityMono2027A;

public class Sprite : GameObject, IDrawable
{
    public Texture2D _texture;
    public Color _color = Color.White;
    public int _sortingOrder = 0;
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(
            _texture,
            _tm._position,
             null,
            _color,
            MathHelper.ToRadians( _tm._rotation),
            Vector2.Zero,
            _tm._scale,
            SpriteEffects.None,
            _sortingOrder
            );
    }
    

}