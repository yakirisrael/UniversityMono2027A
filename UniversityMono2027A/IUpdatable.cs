using Microsoft.Xna.Framework;

namespace UniversityMono2027A;

public interface IUpdatable
{
    protected void Start();
    protected void Update(GameTime gameTime);
}