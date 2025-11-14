using FlyingFox.Components;
using Microsoft.Xna.Framework;
using FlyingFox.ECS;

namespace FlyingFox.Systems
{
    internal class RigidbodySystem : ECSSystem
    {
        public RigidbodySystem(Registry registry) : base(registry)
        {

        }

        public override void Update(Registry registry, float deltaTime)
        {
            var view = registry.View<Rigidbody, Vector2>();

            foreach (var e in view)
            {
                ref Rigidbody rb = ref registry.GetComponent<Rigidbody>(e);
                ref Vector2 position = ref registry.GetComponent<Vector2>(e);
                VerletUpdate(ref rb, ref position);
                ApplyConstraints(ref rb, ref position);
            }
        }

        private void VerletUpdate(ref Rigidbody rb, ref Vector2 position)
        {
            rb.velocity = position - rb.oldPosition;
            rb.velocity *= 0.9f;

            rb.oldPosition = position;

            // Make the refresh rate dynamic
            position = position + rb.velocity + rb.acceleration;

            rb.position = position;
            rb.acceleration = Vector2.Zero;
        }

        private void ApplyConstraints(ref Rigidbody rb, ref Vector2 position)
        {
            // TODO: Perfect the reflection
            if (rb.max.X > Flyingfox.MAP_WIDTH)
                position.X = Flyingfox.MAP_WIDTH - rb.width / 2;
            else if (rb.min.X < 0)
                position.X = rb.width / 2;

            if (rb.max.Y > Flyingfox.MAP_HEIGHT)
                position.Y = Flyingfox.MAP_HEIGHT - rb.height / 2;
            else if (rb.min.Y < 0)
                position.Y = rb.height / 2;
        }
    }
}
