using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace UniversityMono2027A;

public class SpriteManager
{
    public static ContentManager _content;
    
    static Dictionary<string, Spritesheet> _spritesheets = new ();

    public static void AddSprite(string name, string filePath, int columns = 1, int rows = 1)
    {
        _spritesheets[name] = new();
        _spritesheets[name].texture = _content.Load<Texture2D>(filePath);
        _spritesheets[name].columns = columns;
        _spritesheets[name].rows = rows;

    }
    
    public static Spritesheet GetSprite(string name)
    {
        if (!_spritesheets.ContainsKey(name))
            return null;
        
        return _spritesheets[name];
    }


}