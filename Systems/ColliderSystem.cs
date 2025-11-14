using FlyingFox.ECS;
using FlyingFox.Components;
using System;

public delegate void CellChangeHandler(int colliderIdx, int i, int j);

namespace FlyingFox.Systems
{
    class ColliderSystem : ECSSystem
    {
        private Cell[,] cells;

        // Assuming a square collider
        public static int cellSize;

        private int width, height;

        // You want a width and height divisible by cell size
        public ColliderSystem(Registry registry, int width, int height, int cellSize) : base(registry)
        {
            this.width = width;
            this.height = height;

            cells = new Cell[width / cellSize, height / cellSize];

            for (int i = 0; i < width / cellSize; i++)
            {
                for (int j = 0; j < height / cellSize; j++)
                {
                    cells[i, j] = new Cell(i * cellSize, j * cellSize);
                    cells[i, j].cellChange += handleCellChange;
                }
            }

            ColliderSystem.cellSize = cellSize;
        }

        private Cell hash(float x, float y)
        {
            return cells[(int)x / cellSize, (int)y / cellSize];
        }

        public void RegisterColliders(Registry registry)
        {
            View<RectCollider> view = registry.View<RectCollider>();

            foreach (var colliderID in view)
            {
                RectCollider collider = registry.GetComponent<RectCollider>(colliderID);

                Cell cell = hash(collider.X, collider.Y);

                cell.AddCollider(collider);
            }

        }

        public override void Update(Registry registry, float deltaTime)
        {
            foreach (var cell in cells)
                cell.Update();
        }

        private void handleCellChange(int colliderIndex, int i, int j)
        {
            RectCollider temp = cells[i, j].GetCollider(colliderIndex);
            hash(temp.X, temp.Y).AddCollider(temp);
            cells[i, j].RemoveCollider(colliderIndex);
        }

        public override string ToString()
        {
            string s = "";

            foreach (var cell in cells)
                s += "Cell: " + cell.toString();

            return s;
        }
    }
}
