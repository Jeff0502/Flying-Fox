using System.Collections.Generic;
using FlyingFox.Systems;


namespace FlyingFox.Components
{
    class Cell
    {
        List<RectCollider> _colliders = new List<RectCollider>();

        int x, y;

        public event CellChangeHandler cellChange;

        public Cell(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public string toString()
        {
            string s = "";

            foreach (var collider in _colliders)
                s += "Collider: " + collider.GetHashCode() + "\n";

            return s;
        }

        public void RemoveCollider(int index)
        {
            _colliders.RemoveAt(index);
        }

        public RectCollider GetCollider(int index)
        {
            return _colliders[index];
        }

        public void AddCollider(RectCollider collider)
        {
            _colliders.Add(collider);
        }

        public void Update()
        {
            for (int i = 0; i < _colliders.Count; i++)
            {
                if (_colliders[i].checkCellBounds)
                {
                    if (_colliders[i].maxX > x + ColliderSystem.cellSize || _colliders[i].minX < x || _colliders[i].minY < y || _colliders[i].maxY > y + ColliderSystem.cellSize)
                    {
                        // Invoke event that should change the cell of the collider
                        cellChange?.Invoke(i, x / ColliderSystem.cellSize, y / ColliderSystem.cellSize);
                    }

                }

                for (int j = 0; j < _colliders.Count; j++)
                {
                    if (i == j)
                        continue;

                    if (_colliders[i].Intersects(_colliders[j]))
                    {
                        _colliders[i].collisionInfo.other = _colliders[j];

                        _colliders[i].SetPenetrationVector(_colliders[j]);
                        _colliders[j].SetPenetrationVector(_colliders[i]);

                        _colliders[j].collisionInfo.other = _colliders[i];
                        _colliders[i].PerformCollision();
                        _colliders[j].PerformCollision();
                    }
                }
            }
        }
    }
}
