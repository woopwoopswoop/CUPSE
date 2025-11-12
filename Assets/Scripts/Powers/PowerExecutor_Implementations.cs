using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using CUPSE.Core;

namespace CUPSE.Powers
{
    // Partial class containing all power implementations
    public partial class PowerExecutor
    {
        // META POWERS
        private bool ExecuteMultiply(Piece piece)
        {
            // Create a new piece at selected location
            // This requires UI interaction, so return true to indicate it can be activated
            return true;
        }

        private bool ExecuteOrbicRehash(Piece piece)
        {
            // Remove all existing orbs
            foreach (var tile in gameState.Board.GetAllTiles())
            {
                tile.Orb = null;
            }

            // Spawn new orbs (same count as removed)
            int orbCount = 2; // Default spawn count
            gameState.SpawnOrbs(orbCount);
            return true;
        }

        private bool ExecuteGrowQuadradius(Piece piece)
        {
            if (piece.QuadradiusStacks < 3)
            {
                piece.QuadradiusStacks++;
                return true;
            }
            return false;
        }

        private bool ExecuteTwoX(Piece piece)
        {
            var inventory = piece.CloneInventory();

            foreach (var kvp in inventory)
            {
                if (kvp.Key != PowerType.TwoX) // Don't duplicate 2x itself
                {
                    piece.AddPower(kvp.Key, kvp.Value);
                    gameState.CheckMeltdown(piece);
                }
            }

            return true;
        }

        // BOMBS
        private bool ExecuteBombs(Piece piece)
        {
            int bombCount = 8;
            if (piece.QuadradiusStacks > 0)
            {
                bombCount *= (piece.QuadradiusStacks + 1);
            }

            var allTiles = gameState.Board.GetAllTiles();

            for (int i = 0; i < bombCount; i++)
            {
                int index = gameState.RNG.Next(allTiles.Count);
                Tile tile = allTiles[index];

                // Destroy piece if occupied
                if (tile.IsOccupied())
                {
                    gameState.RemovePiece(tile.OccupyingPiece);
                    tile.OccupyingPiece = null;
                }

                // Lower elevation
                tile.Elevation--;
                if (tile.Elevation <= -3)
                {
                    tile.IsHole = true;
                }
                tile.ClampElevation();
            }

            return true;
        }

        private bool ExecuteSmartBombs(Piece piece)
        {
            int bombCount = 8;
            if (piece.QuadradiusStacks > 0)
            {
                bombCount *= (piece.QuadradiusStacks + 1);
            }

            var allTiles = gameState.Board.GetAllTiles();
            List<Tile> validTargets = new List<Tile>();

            // Smart bombs avoid friendly pieces
            foreach (var tile in allTiles)
            {
                if (!tile.IsOccupied() || tile.OccupyingPiece.Owner != piece.Owner)
                {
                    validTargets.Add(tile);
                }
            }

            for (int i = 0; i < bombCount && validTargets.Count > 0; i++)
            {
                int index = gameState.RNG.Next(validTargets.Count);
                Tile tile = validTargets[index];

                if (tile.IsOccupied())
                {
                    gameState.RemovePiece(tile.OccupyingPiece);
                    tile.OccupyingPiece = null;
                }

                tile.Elevation--;
                if (tile.Elevation <= -3)
                {
                    tile.IsHole = true;
                }
                tile.ClampElevation();
            }

            return true;
        }

        private bool ExecuteSnakeTunneling(Piece piece)
        {
            int steps = 24 * (piece.QuadradiusStacks + 1);
            Vector2Int currentPos = piece.Position;

            Vector2Int[] directions = {
                Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
            };

            for (int i = 0; i < steps; i++)
            {
                // Random walk
                Vector2Int dir = directions[gameState.RNG.Next(4)];
                Vector2Int nextPos = currentPos + dir;

                if (!gameState.Board.IsValidPosition(nextPos))
                    continue;

                Tile tile = gameState.Board.GetTile(nextPos);
                if (tile == null) continue;

                // Raise elevation
                tile.Elevation++;
                tile.ClampElevation();

                // Destroy enemy pieces
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    gameState.RemovePiece(tile.OccupyingPiece);
                    tile.OccupyingPiece = null;
                }

                currentPos = nextPos;
            }

            return true;
        }

        // ELEVATION - AREA
        private bool ExecutePlateau(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);
            var sourceTile = gameState.Board.GetTile(piece.Position);
            tiles.Add(sourceTile);

            foreach (var tile in tiles)
            {
                tile.Elevation = 3;
            }

            return true;
        }

        private bool ExecuteMoat(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);
            var sourceTile = gameState.Board.GetTile(piece.Position);

            sourceTile.Elevation = 3;

            foreach (var tile in tiles)
            {
                tile.Elevation = -3;
            }

            return true;
        }

        private bool ExecuteTrenchRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                tile.Elevation = -2;
            }

            return true;
        }

        private bool ExecuteTrenchColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                tile.Elevation = -2;
            }

            return true;
        }

        private bool ExecuteWallRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                tile.Elevation += 2;
                tile.ClampElevation();
            }

            return true;
        }

        private bool ExecuteWallColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                tile.Elevation += 2;
                tile.ClampElevation();
            }

            return true;
        }

        // INVERT
        private bool ExecuteInvertRadial(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                tile.Elevation = -tile.Elevation;
                tile.ClampElevation();
            }

            return true;
        }

        private bool ExecuteInvertRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                tile.Elevation = -tile.Elevation;
                tile.ClampElevation();
            }

            return true;
        }

        private bool ExecuteInvertColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                tile.Elevation = -tile.Elevation;
                tile.ClampElevation();
            }

            return true;
        }

        // DREDGE
        private bool ExecuteDredgeRadial(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied())
                {
                    if (tile.OccupyingPiece.Owner == piece.Owner)
                    {
                        tile.Elevation = 3;
                    }
                    else
                    {
                        tile.Elevation = -3;
                    }
                }
            }

            return true;
        }

        private bool ExecuteDredgeRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied())
                {
                    if (tile.OccupyingPiece.Owner == piece.Owner)
                    {
                        tile.Elevation = 3;
                    }
                    else
                    {
                        tile.Elevation = -3;
                    }
                }
            }

            return true;
        }

        private bool ExecuteDredgeColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied())
                {
                    if (tile.OccupyingPiece.Owner == piece.Owner)
                    {
                        tile.Elevation = 3;
                    }
                    else
                    {
                        tile.Elevation = -3;
                    }
                }
            }

            return true;
        }

        // LEARNING/TEACHING
        private bool ExecuteTeachRadial(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);
            var inventory = piece.CloneInventory();

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner == piece.Owner)
                {
                    foreach (var kvp in inventory)
                    {
                        tile.OccupyingPiece.AddPower(kvp.Key, kvp.Value);
                        gameState.CheckMeltdown(tile.OccupyingPiece);
                    }
                }
            }

            return true;
        }

        private bool ExecuteTeachRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);
            var inventory = piece.CloneInventory();

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner == piece.Owner && tile.OccupyingPiece != piece)
                {
                    foreach (var kvp in inventory)
                    {
                        tile.OccupyingPiece.AddPower(kvp.Key, kvp.Value);
                        gameState.CheckMeltdown(tile.OccupyingPiece);
                    }
                }
            }

            return true;
        }

        private bool ExecuteTeachColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);
            var inventory = piece.CloneInventory();

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner == piece.Owner && tile.OccupyingPiece != piece)
                {
                    foreach (var kvp in inventory)
                    {
                        tile.OccupyingPiece.AddPower(kvp.Key, kvp.Value);
                        gameState.CheckMeltdown(tile.OccupyingPiece);
                    }
                }
            }

            return true;
        }

        private bool ExecuteLearnRadial(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner == piece.Owner)
                {
                    var inventory = tile.OccupyingPiece.CloneInventory();
                    foreach (var kvp in inventory)
                    {
                        piece.AddPower(kvp.Key, kvp.Value);
                        gameState.CheckMeltdown(piece);
                    }
                }
            }

            return true;
        }

        private bool ExecuteLearnRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner == piece.Owner && tile.OccupyingPiece != piece)
                {
                    var inventory = tile.OccupyingPiece.CloneInventory();
                    foreach (var kvp in inventory)
                    {
                        piece.AddPower(kvp.Key, kvp.Value);
                        gameState.CheckMeltdown(piece);
                    }
                }
            }

            return true;
        }

        private bool ExecuteLearnColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner == piece.Owner && tile.OccupyingPiece != piece)
                {
                    var inventory = tile.OccupyingPiece.CloneInventory();
                    foreach (var kvp in inventory)
                    {
                        piece.AddPower(kvp.Key, kvp.Value);
                        gameState.CheckMeltdown(piece);
                    }
                }
            }

            return true;
        }

        private bool ExecutePilferRadial(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    var inventory = tile.OccupyingPiece.CloneInventory();
                    foreach (var kvp in inventory)
                    {
                        piece.AddPower(kvp.Key, kvp.Value);
                        gameState.CheckMeltdown(piece);
                    }
                    tile.OccupyingPiece.ClearAllPowers();
                }
            }

            return true;
        }

        private bool ExecutePilferRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    var inventory = tile.OccupyingPiece.CloneInventory();
                    foreach (var kvp in inventory)
                    {
                        piece.AddPower(kvp.Key, kvp.Value);
                        gameState.CheckMeltdown(piece);
                    }
                    tile.OccupyingPiece.ClearAllPowers();
                }
            }

            return true;
        }

        private bool ExecutePilferColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    var inventory = tile.OccupyingPiece.CloneInventory();
                    foreach (var kvp in inventory)
                    {
                        piece.AddPower(kvp.Key, kvp.Value);
                        gameState.CheckMeltdown(piece);
                    }
                    tile.OccupyingPiece.ClearAllPowers();
                }
            }

            return true;
        }

        // Continued in next part...
    }
}
