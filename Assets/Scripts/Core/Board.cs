using UnityEngine;
using System.Collections.Generic;

namespace CUPSE.Core
{
    public class Board
    {
        public const int SIZE = 8;
        private Tile[,] tiles;

        public Board()
        {
            InitializeBoard();
        }

        private void InitializeBoard()
        {
            tiles = new Tile[SIZE, SIZE];
            for (int x = 0; x < SIZE; x++)
            {
                for (int y = 0; y < SIZE; y++)
                {
                    tiles[x, y] = new Tile(x, y);
                }
            }
        }

        public Tile GetTile(int x, int y)
        {
            if (x < 0 || x >= SIZE || y < 0 || y >= SIZE)
                return null;
            return tiles[x, y];
        }

        public Tile GetTile(Vector2Int pos)
        {
            return GetTile(pos.x, pos.y);
        }

        public bool IsValidPosition(int x, int y)
        {
            return x >= 0 && x < SIZE && y >= 0 && y < SIZE;
        }

        public bool IsValidPosition(Vector2Int pos)
        {
            return IsValidPosition(pos.x, pos.y);
        }

        // Get tiles in Moore radius (surrounding tiles)
        public List<Tile> GetRadialTiles(Vector2Int center, int radius)
        {
            List<Tile> result = new List<Tile>();

            for (int x = center.x - radius; x <= center.x + radius; x++)
            {
                for (int y = center.y - radius; y <= center.y + radius; y++)
                {
                    if (x == center.x && y == center.y) continue; // Skip center

                    Tile tile = GetTile(x, y);
                    if (tile != null)
                    {
                        result.Add(tile);
                    }
                }
            }

            return result;
        }

        // Get all tiles in a row
        public List<Tile> GetRowTiles(int y, int additionalRows = 0)
        {
            List<Tile> result = new List<Tile>();

            for (int offset = -additionalRows; offset <= additionalRows; offset++)
            {
                int targetY = y + offset;
                if (targetY < 0 || targetY >= SIZE) continue;

                for (int x = 0; x < SIZE; x++)
                {
                    result.Add(tiles[x, targetY]);
                }
            }

            return result;
        }

        // Get all tiles in a column
        public List<Tile> GetColumnTiles(int x, int additionalColumns = 0)
        {
            List<Tile> result = new List<Tile>();

            for (int offset = -additionalColumns; offset <= additionalColumns; offset++)
            {
                int targetX = x + offset;
                if (targetX < 0 || targetX >= SIZE) continue;

                for (int y = 0; y < SIZE; y++)
                {
                    result.Add(tiles[targetX, y]);
                }
            }

            return result;
        }

        // Get all tiles on the board
        public List<Tile> GetAllTiles()
        {
            List<Tile> result = new List<Tile>();
            for (int x = 0; x < SIZE; x++)
            {
                for (int y = 0; y < SIZE; y++)
                {
                    result.Add(tiles[x, y]);
                }
            }
            return result;
        }

        // Torus wrapping for Flat To Sphere
        public Vector2Int WrapPosition(Vector2Int pos)
        {
            int x = pos.x;
            int y = pos.y;

            if (x < 0) x = SIZE - 1;
            else if (x >= SIZE) x = 0;

            if (y < 0) y = SIZE - 1;
            else if (y >= SIZE) y = 0;

            return new Vector2Int(x, y);
        }
    }
}
