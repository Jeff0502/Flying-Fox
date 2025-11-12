using Microsoft.Xna.Framework;
namespace FlyingFox.Components
{
    public struct CollisionInfo
    {
        public Vector2 penetrationVector;

        public RectCollider other;
    }
}
