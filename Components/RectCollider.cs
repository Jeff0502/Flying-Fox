using Microsoft.Xna.Framework;
using FlyingFox.Components;
using Microsoft.Xna.Framework.Graphics;

public delegate void CollisionHandler(CollisionInfo info);

namespace FlyingFox.Components
{

    public partial class RectCollider
    {
        private Color color = Color.White;

        protected Vector2 _position;

        private Vector2 oldPosition;

        protected int width, height;

        public CollisionInfo collisionInfo;

        public bool checkCellBounds = false;

        public event CollisionHandler OnCollision;

        public float X
        {
            get { return _position.X; }
        }

        public float Y
        {
            get { return _position.Y; }
        }

        // Left-X
        public float minX
        {
            get { return _position.X - width / 2; }
        }

        // Right-X
        public float maxX
        {
            get { return _position.X + width / 2; }
        }

        // Upper-Y
        public float minY
        {
            get { return _position.Y - height / 2; }
        }

        // Lower-Y
        public float maxY
        {
            get { return _position.Y + height / 2; }
        }


        public RectCollider(Vector2 pos, int w, int h)
        {
            _position = pos;
            oldPosition = pos;
            width = w;
            height = h;
            OnCollision += handleCollision;
        }

        public void handleCollision(CollisionInfo info)
        {
            color = Color.Green;
        }

        public void PerformCollision()
        {
            System.Diagnostics.Debug.WriteLine("coll");
            OnCollision?.Invoke(new CollisionInfo());
        }

        public bool Intersects(RectCollider other)
        {
            return maxX >= other.minX && other.maxX >= minX &&
                maxY >= other.minY && other.maxY >= minY;
        }

        public void SetPenetrationVector(RectCollider other)
        {
            collisionInfo.penetrationVector = calculatePenetrationVector(other);
        }

        private Vector2 calculatePenetrationVector(RectCollider other)
        {
            return new Vector2(minX - other.maxX, minY - other.maxY);
        }

        public void Update()
        {
            if (oldPosition != _position)
                checkCellBounds = true;
            color = Color.White;
            oldPosition = _position;
            _position.X += 0.1f;
            PerformCollision();
        }

        public void Draw(SpriteBatch _spriteBatch)
        {
            _spriteBatch.Draw(Flyingfox.debugTexture, new Rectangle((int)X, (int)Y, width, height), color);
        }



    }
}
