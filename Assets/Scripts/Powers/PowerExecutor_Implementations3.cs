using System.Collections.Generic;
using UnityEngine;
using CUPSE.Core;

namespace CUPSE.Powers
{
    // Partial class containing attack power implementations
    public partial class PowerExecutor
    {
        // ATTACKS - KAMIKAZE
        private bool ExecuteKamikazeRadial(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);

            // Destroy all pieces in scope (including self)
            foreach (var tile in tiles)
            {
                if (tile.IsOccupied())
                {
                    gameState.RemovePiece(tile.OccupyingPiece);
                    tile.OccupyingPiece = null;
                }
            }

            // Destroy self
            gameState.RemovePiece(piece);
            return true;
        }

        private bool ExecuteKamikazeRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied())
                {
                    gameState.RemovePiece(tile.OccupyingPiece);
                    tile.OccupyingPiece = null;
                }
            }

            return true;
        }

        private bool ExecuteKamikazeColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied())
                {
                    gameState.RemovePiece(tile.OccupyingPiece);
                    tile.OccupyingPiece = null;
                }
            }

            return true;
        }

        // ATTACKS - DESTROY
        private bool ExecuteDestroyRadial(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    gameState.RemovePiece(tile.OccupyingPiece);
                    tile.OccupyingPiece = null;
                }
            }

            return true;
        }

        private bool ExecuteDestroyRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    gameState.RemovePiece(tile.OccupyingPiece);
                    tile.OccupyingPiece = null;
                }
            }

            return true;
        }

        private bool ExecuteDestroyColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    gameState.RemovePiece(tile.OccupyingPiece);
                    tile.OccupyingPiece = null;
                }
            }

            return true;
        }

        // ATTACKS - ACIDIC
        private bool ExecuteAcidicRadial(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    gameState.RemovePiece(tile.OccupyingPiece);
                    tile.OccupyingPiece = null;
                    tile.IsHole = true;
                }
            }

            return true;
        }

        private bool ExecuteAcidicRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    gameState.RemovePiece(tile.OccupyingPiece);
                    tile.OccupyingPiece = null;
                    tile.IsHole = true;
                }
            }

            return true;
        }

        private bool ExecuteAcidicColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    gameState.RemovePiece(tile.OccupyingPiece);
                    tile.OccupyingPiece = null;
                    tile.IsHole = true;
                }
            }

            return true;
        }

        // ATTACKS - RECRUIT
        private bool ExecuteRecruitRadial(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    var recruited = tile.OccupyingPiece;
                    int oldOwner = recruited.Owner;

                    // Remove from old owner
                    gameState.GetPlayerPieces(oldOwner).Remove(recruited);

                    // Create new piece with new owner
                    var newPiece = new Piece(piece.Owner, recruited.Position);
                    newPiece.PowerInventory = recruited.PowerInventory;
                    newPiece.QuadradiusStacks = recruited.QuadradiusStacks;
                    newPiece.MoveAgainStacks = recruited.MoveAgainStacks;
                    newPiece.HasClimbTile = recruited.HasClimbTile;
                    newPiece.HasMoveDiagonal = recruited.HasMoveDiagonal;
                    newPiece.HasFlatToSphere = recruited.HasFlatToSphere;
                    newPiece.IsInvisible = recruited.IsInvisible;
                    newPiece.HasJumpProof = recruited.HasJumpProof;

                    // Add to new owner
                    gameState.GetPlayerPieces(piece.Owner).Add(newPiece);
                    tile.OccupyingPiece = newPiece;
                }
            }

            return true;
        }

        private bool ExecuteRecruitRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    var recruited = tile.OccupyingPiece;
                    int oldOwner = recruited.Owner;

                    gameState.GetPlayerPieces(oldOwner).Remove(recruited);

                    var newPiece = new Piece(piece.Owner, recruited.Position);
                    newPiece.PowerInventory = recruited.PowerInventory;
                    newPiece.QuadradiusStacks = recruited.QuadradiusStacks;
                    newPiece.MoveAgainStacks = recruited.MoveAgainStacks;
                    newPiece.HasClimbTile = recruited.HasClimbTile;
                    newPiece.HasMoveDiagonal = recruited.HasMoveDiagonal;
                    newPiece.HasFlatToSphere = recruited.HasFlatToSphere;
                    newPiece.IsInvisible = recruited.IsInvisible;
                    newPiece.HasJumpProof = recruited.HasJumpProof;

                    gameState.GetPlayerPieces(piece.Owner).Add(newPiece);
                    tile.OccupyingPiece = newPiece;
                }
            }

            return true;
        }

        private bool ExecuteRecruitColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    var recruited = tile.OccupyingPiece;
                    int oldOwner = recruited.Owner;

                    gameState.GetPlayerPieces(oldOwner).Remove(recruited);

                    var newPiece = new Piece(piece.Owner, recruited.Position);
                    newPiece.PowerInventory = recruited.PowerInventory;
                    newPiece.QuadradiusStacks = recruited.QuadradiusStacks;
                    newPiece.MoveAgainStacks = recruited.MoveAgainStacks;
                    newPiece.HasClimbTile = recruited.HasClimbTile;
                    newPiece.HasMoveDiagonal = recruited.HasMoveDiagonal;
                    newPiece.HasFlatToSphere = recruited.HasFlatToSphere;
                    newPiece.IsInvisible = recruited.IsInvisible;
                    newPiece.HasJumpProof = recruited.HasJumpProof;

                    gameState.GetPlayerPieces(piece.Owner).Add(newPiece);
                    tile.OccupyingPiece = newPiece;
                }
            }

            return true;
        }

        // SPECIAL - BENEFICIARY
        private bool ExecuteBeneficiary(Piece piece)
        {
            // All other friendly pieces sacrifice their powers to this piece
            foreach (var friendly in gameState.GetPlayerPieces(piece.Owner))
            {
                if (friendly != piece)
                {
                    var inventory = friendly.CloneInventory();
                    foreach (var kvp in inventory)
                    {
                        piece.AddPower(kvp.Key, kvp.Value);
                        gameState.CheckMeltdown(piece);
                    }
                    friendly.ClearAllPowers();
                }
            }

            return true;
        }
    }
}
