using FlyingFox.ECS;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace FlyingFox.Systems
{
    internal class SpriteSystem : ECSSystem
    {
        public SpriteSystem(Registry registry) : base(registry)
        {
        }

        public override void Update(Registry registry, float deltaTime)
        {
        }

        public override void Draw(Registry registry, SpriteBatch _spriteBatch)
        {
            var view = registry.View<Sprite, Vector2>();

            foreach (var e in view)
            {
                ref Sprite s = ref registry.GetComponent<Sprite>(e);
                Vector2 position = registry.GetComponent<Vector2>(e);
                _spriteBatch.Draw(s.texture, new Rectangle((int)position.X, (int)position.Y, s.width, s.height), null, Color.White, 0.0f, s.origin, s.effects, 0);
            }
        }
    }
}
