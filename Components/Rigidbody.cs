using Microsoft.Xna.Framework;
using FlyingFox.Interfaces;
using System;

namespace FlyingFox.Components
{
    internal struct Rigidbody : IRigidBody
    {
        public int mass = 1;

        public Vector2 position;

        public Vector2 oldPosition, velocity, acceleration;

        public Vector2 min
        {
            get
            {
                return new Vector2(position.X - width / 2, position.Y - height / 2);
            }
        }

        public Vector2 max
        {
            get
            {
                return new Vector2(position.X + width / 2, position.Y + height / 2);
            }
        }

        public float width, height;

        public Rigidbody(Vector2 position, int width, int height, int mass)
        {
            acceleration = Vector2.Zero;
            this.position = position;
            this.oldPosition = position;
            this.width = width;
            this.height = height;
            this.mass = mass;
        }

        // Fnet = ma
        public void ApplyForce(Vector2 force)
        {
            acceleration += force / mass;
        }
    }
}
