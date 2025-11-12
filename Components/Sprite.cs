using FlyingFox.Components;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class Sprite
{
    public Texture2D texture;

    public int width;

    public int height;

    public Vector2 origin;

    public SpriteEffects effects = SpriteEffects.None;

    public Sprite(Texture2D texture)
    {
        this.texture = texture;
        width = texture.Width;
        height = texture.Height;

        origin = new Vector2(width / 2, height / 2);
    }
}
