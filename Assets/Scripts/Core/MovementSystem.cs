using System.Collections.Generic;
using UnityEngine;

namespace CUPSE.Core
{
    public class MovementSystem
    {
        private GameState gameState;

        public MovementSystem(GameState gameState)
        {
            this.gameState = gameState;
        }

        public List<Vector2Int> GetLegalMoves(Piece piece)
        {
            List<Vector2Int> moves = new List<Vector2Int>();
            Tile currentTile = gameState.Board.GetTile(piece.Position);

            if (currentTile == null) return moves;

            // Get base movement directions
            List<Vector2Int> directions = GetMovementDirections(piece);

            foreach (var dir in directions)
            {
                Vector2Int targetPos = piece.Position + dir;

                // Handle Flat To Sphere wrapping
                if (piece.HasFlatToSphere)
                {
                    targetPos = gameState.Board.WrapPosition(targetPos);
                }
                else if (!gameState.Board.IsValidPosition(targetPos))
                {
                    continue;
                }

                Tile targetTile = gameState.Board.GetTile(targetPos);
                if (targetTile == null || !targetTile.IsPassable())
                {
                    continue;
                }

                // Check elevation
                if (!piece.HasClimbTile)
                {
                    int elevationDiff = targetTile.Elevation - currentTile.Elevation;
                    if (elevationDiff > 1) // Can only step up by 1
                    {
                        continue;
                    }
                }

                moves.Add(targetPos);
            }

            // Add Hotspot moves
            AddHotspotMoves(piece, moves);

            // Add Centerpult moves
            AddCenterpultMoves(piece, moves);

            return moves;
        }

        private List<Vector2Int> GetMovementDirections(Piece piece)
        {
            List<Vector2Int> directions = new List<Vector2Int>
            {
                Vector2Int.up,
                Vector2Int.down,
                Vector2Int.left,
                Vector2Int.right
            };

            // Add diagonal movement if piece has the power
            if (piece.HasMoveDiagonal)
            {
                directions.Add(new Vector2Int(1, 1));
                directions.Add(new Vector2Int(1, -1));
                directions.Add(new Vector2Int(-1, 1));
                directions.Add(new Vector2Int(-1, -1));
            }

            return directions;
        }

        private void AddHotspotMoves(Piece piece, List<Vector2Int> moves)
        {
            // Find all friendly hotspots
            foreach (var tile in gameState.Board.GetAllTiles())
            {
                if (tile.IsHotspot && tile.HotspotOwner == piece.Owner && tile.Position != piece.Position)
                {
                    if (!moves.Contains(tile.Position))
                    {
                        moves.Add(tile.Position);
                    }
                }
            }
        }

        private void AddCenterpultMoves(Piece piece, List<Vector2Int> moves)
        {
            if (!piece.HasPower(PowerType.Centerpult))
                return;

            // Check for plus pattern centers
            for (int x = 0; x < Board.SIZE; x++)
            {
                for (int y = 0; y < Board.SIZE; y++)
                {
                    Vector2Int center = new Vector2Int(x, y);
                    Tile centerTile = gameState.Board.GetTile(center);

                    if (centerTile == null || centerTile.IsOccupied() || !centerTile.IsPassable())
                        continue;

                    // Check for plus pattern (4 adjacent occupied)
                    if (IsPlusPattern(center) || IsXPattern(center))
                    {
                        if (!moves.Contains(center))
                        {
                            moves.Add(center);
                        }
                    }
                }
            }
        }

        private bool IsPlusPattern(Vector2Int center)
        {
            Vector2Int[] adjacent = {
                center + Vector2Int.up,
                center + Vector2Int.down,
                center + Vector2Int.left,
                center + Vector2Int.right
            };

            foreach (var pos in adjacent)
            {
                Tile tile = gameState.Board.GetTile(pos);
                if (tile == null || !tile.IsOccupied())
                    return false;
            }

            return true;
        }

        private bool IsXPattern(Vector2Int center)
        {
            Vector2Int[] diagonals = {
                center + new Vector2Int(1, 1),
                center + new Vector2Int(1, -1),
                center + new Vector2Int(-1, 1),
                center + new Vector2Int(-1, -1)
            };

            foreach (var pos in diagonals)
            {
                Tile tile = gameState.Board.GetTile(pos);
                if (tile == null || !tile.IsOccupied())
                    return false;
            }

            return true;
        }

        public bool MovePiece(Piece piece, Vector2Int targetPos)
        {
            Tile sourceTile = gameState.Board.GetTile(piece.Position);
            Tile targetTile = gameState.Board.GetTile(targetPos);

            if (sourceTile == null || targetTile == null)
                return false;

            // Handle capture
            bool didCapture = false;
            if (targetTile.IsOccupied())
            {
                Piece targetPiece = targetTile.OccupyingPiece;

                // Can only capture enemies (unless Scavenger phase 2)
                if (targetPiece.Owner != piece.Owner)
                {
                    if (!targetPiece.HasJumpProof)
                    {
                        CaptureAndAbsorb(piece, targetPiece);
                        didCapture = true;
                    }
                    else
                    {
                        return false; // Cannot capture jump-proof piece
                    }
                }
                else if (piece.ScavengerStacks >= 2)
                {
                    // Can capture own pieces with Scavenger phase 2
                    CaptureAndAbsorb(piece, targetPiece);
                    didCapture = true;
                }
                else
                {
                    return false; // Cannot capture own piece
                }
            }

            // Move the piece
            sourceTile.OccupyingPiece = null;
            piece.Position = targetPos;
            targetTile.OccupyingPiece = piece;

            // Handle orb pickup
            if (targetTile.HasOrb() && !piece.HasInhibitor)
            {
                piece.AddPower(targetTile.Orb.Power);
                gameState.CheckMeltdown(piece);
                targetTile.Orb = null;

                // Check if enemy has Parasite on this piece
                if (piece.IsParasiteHost)
                {
                    BroadcastParasitePower(piece, targetTile.Orb.Power);
                }
            }

            // Handle Bankrupt tile
            if (targetTile.IsBankrupt && targetTile.BankruptOwner != piece.Owner)
            {
                piece.ClearAllPowers();
                piece.RemovePositiveModifiers();

                if (piece.MoveAgainStacks > 0)
                {
                    gameState.RemainingMoves = 0; // End turn
                }
            }

            // Check tripwire
            if (piece.HasTripwire && piece.Position != piece.TripwireTile)
            {
                gameState.RemovePiece(piece);
                return true; // Move succeeded but piece destroyed
            }

            // Chain capture check
            if (didCapture)
            {
                // TODO: Implement chain capture logic
            }

            return true;
        }

        private void CaptureAndAbsorb(Piece attacker, Piece victim)
        {
            // Scavenger absorbs inventory
            if (attacker.IsScavengerActive)
            {
                var victimInventory = victim.CloneInventory();

                // Give to attacker
                foreach (var kvp in victimInventory)
                {
                    attacker.AddPower(kvp.Key, kvp.Value);
                    gameState.CheckMeltdown(attacker);
                }

                // Broadcast to all Scavenger network pieces
                BroadcastScavengerPowers(attacker.Owner, victimInventory);
            }

            gameState.RemovePiece(victim);
        }

        private void BroadcastParasitePower(Piece host, PowerType power)
        {
            foreach (int owner in host.ParasiteOwners)
            {
                foreach (var piece in gameState.GetPlayerPieces(owner))
                {
                    if (piece.IsParasiteSource)
                    {
                        piece.AddPower(power);
                        gameState.CheckMeltdown(piece);
                    }
                }
            }
        }

        private void BroadcastScavengerPowers(int owner, Dictionary<PowerType, int> powers)
        {
            foreach (var piece in gameState.GetPlayerPieces(owner))
            {
                if (piece.IsScavengerActive || piece.IsNetworkBridgeActive)
                {
                    foreach (var kvp in powers)
                    {
                        piece.AddPower(kvp.Key, kvp.Value);
                        gameState.CheckMeltdown(piece);
                    }
                }
            }
        }
    }
}
