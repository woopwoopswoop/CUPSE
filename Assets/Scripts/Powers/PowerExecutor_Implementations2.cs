using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using CUPSE.Core;

namespace CUPSE.Powers
{
    // Partial class containing remaining power implementations
    public partial class PowerExecutor
    {
        // NETWORK POWERS
        private bool ExecuteParasiteRadial(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);
            piece.IsParasiteSource = true;

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    tile.OccupyingPiece.IsParasiteHost = true;
                    if (!tile.OccupyingPiece.ParasiteOwners.Contains(piece.Owner))
                    {
                        tile.OccupyingPiece.ParasiteOwners.Add(piece.Owner);
                    }
                }
            }

            return true;
        }

        private bool ExecuteParasiteRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);
            piece.IsParasiteSource = true;

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    tile.OccupyingPiece.IsParasiteHost = true;
                    if (!tile.OccupyingPiece.ParasiteOwners.Contains(piece.Owner))
                    {
                        tile.OccupyingPiece.ParasiteOwners.Add(piece.Owner);
                    }
                }
            }

            return true;
        }

        private bool ExecuteParasiteColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);
            piece.IsParasiteSource = true;

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    tile.OccupyingPiece.IsParasiteHost = true;
                    if (!tile.OccupyingPiece.ParasiteOwners.Contains(piece.Owner))
                    {
                        tile.OccupyingPiece.ParasiteOwners.Add(piece.Owner);
                    }
                }
            }

            return true;
        }

        private bool ExecuteScavenger(Piece piece)
        {
            piece.ScavengerStacks++;
            piece.IsScavengerActive = true;
            return true;
        }

        private bool ExecutePowerPlant(Piece piece)
        {
            var tile = gameState.Board.GetTile(piece.Position);
            tile.HasPowerPlant = true;
            piece.IsPowerPlantActive = true;
            return true;
        }

        private bool ExecuteNetworkBridge(Piece piece)
        {
            piece.IsNetworkBridgeActive = true;
            return true;
        }

        // MOVEMENT MODIFIERS
        private bool ExecuteMoveAgain(Piece piece)
        {
            piece.MoveAgainStacks++;
            gameState.RemainingMoves++;
            return true;
        }

        private bool ExecuteMoveDiagonal(Piece piece)
        {
            piece.HasMoveDiagonal = true;
            return true;
        }

        private bool ExecuteClimbTile(Piece piece)
        {
            piece.HasClimbTile = true;
            return true;
        }

        private bool ExecuteFlatToSphere(Piece piece)
        {
            piece.HasFlatToSphere = true;
            return true;
        }

        private bool ExecuteRelocate(Piece piece)
        {
            // Find all valid empty tiles
            List<Tile> validTiles = new List<Tile>();

            foreach (var tile in gameState.Board.GetAllTiles())
            {
                if (!tile.IsHole && !tile.IsOccupied() && !tile.HasOrb())
                {
                    validTiles.Add(tile);
                }
            }

            if (validTiles.Count == 0)
                return false;

            int index = gameState.RNG.Next(validTiles.Count);
            Tile targetTile = validTiles[index];

            // Move piece
            var sourceTile = gameState.Board.GetTile(piece.Position);
            sourceTile.OccupyingPiece = null;
            piece.Position = targetTile.Position;
            targetTile.OccupyingPiece = piece;

            // Check tripwire
            if (piece.HasTripwire && piece.Position != piece.TripwireTile)
            {
                gameState.RemovePiece(piece);
            }

            return true;
        }

        private bool ExecuteHotspot(Piece piece)
        {
            var tile = gameState.Board.GetTile(piece.Position);
            tile.IsHotspot = true;
            tile.HotspotOwner = piece.Owner;
            return true;
        }

        // STEALTH & DEFENSE
        private bool ExecuteInvisible(Piece piece)
        {
            piece.IsInvisible = true;
            return true;
        }

        private bool ExecuteJumpProof(Piece piece)
        {
            piece.HasJumpProof = true;
            return true;
        }

        // SCRAMBLE
        private bool ExecuteScrambleRadial(Piece piece)
        {
            return ExecuteScramble(GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks));
        }

        private bool ExecuteScrambleRow(Piece piece)
        {
            return ExecuteScramble(gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks));
        }

        private bool ExecuteScrambleColumn(Piece piece)
        {
            return ExecuteScramble(gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks));
        }

        private bool ExecuteScramble(List<Tile> tiles)
        {
            // Gather all pieces in scope
            List<Piece> pieces = new List<Piece>();
            List<Tile> occupiedTiles = new List<Tile>();

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied())
                {
                    pieces.Add(tile.OccupyingPiece);
                    occupiedTiles.Add(tile);
                    tile.OccupyingPiece = null;
                }
            }

            // Shuffle pieces
            for (int i = pieces.Count - 1; i > 0; i--)
            {
                int j = gameState.RNG.Next(i + 1);
                var temp = pieces[i];
                pieces[i] = pieces[j];
                pieces[j] = temp;
            }

            // Place pieces back
            for (int i = 0; i < pieces.Count; i++)
            {
                pieces[i].Position = occupiedTiles[i].Position;
                occupiedTiles[i].OccupyingPiece = pieces[i];

                // Check tripwire
                if (pieces[i].HasTripwire && pieces[i].Position != pieces[i].TripwireTile)
                {
                    gameState.RemovePiece(pieces[i]);
                    occupiedTiles[i].OccupyingPiece = null;
                }
            }

            return true;
        }

        // SWAP
        private bool ExecuteSwapRadial(Piece piece)
        {
            return ExecuteSwap(GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks));
        }

        private bool ExecuteSwapRow(Piece piece)
        {
            return ExecuteSwap(gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks));
        }

        private bool ExecuteSwapColumn(Piece piece)
        {
            return ExecuteSwap(gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks));
        }

        private bool ExecuteSwap(List<Tile> tiles)
        {
            // Swap ownership of all pieces in scope
            foreach (var tile in tiles)
            {
                if (tile.IsOccupied())
                {
                    var swappedPiece = tile.OccupyingPiece;
                    int oldOwner = swappedPiece.Owner;
                    int newOwner = 1 - oldOwner;

                    // Remove from old owner's list
                    gameState.GetPlayerPieces(oldOwner).Remove(swappedPiece);

                    // Change ownership
                    var newPiece = new Piece(newOwner, swappedPiece.Position);
                    newPiece.PowerInventory = swappedPiece.PowerInventory;
                    newPiece.QuadradiusStacks = swappedPiece.QuadradiusStacks;
                    newPiece.MoveAgainStacks = swappedPiece.MoveAgainStacks;
                    newPiece.HasClimbTile = swappedPiece.HasClimbTile;
                    newPiece.HasMoveDiagonal = swappedPiece.HasMoveDiagonal;
                    newPiece.HasFlatToSphere = swappedPiece.HasFlatToSphere;
                    newPiece.IsInvisible = swappedPiece.IsInvisible;
                    newPiece.HasJumpProof = swappedPiece.HasJumpProof;

                    // Add to new owner's list
                    gameState.GetPlayerPieces(newOwner).Add(newPiece);
                    tile.OccupyingPiece = newPiece;
                }
            }

            return true;
        }

        // INTEL
        private bool ExecuteSpywareRadial(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    tile.OccupyingPiece.HasSpyware = true;
                }
            }

            return true;
        }

        private bool ExecuteSpywareRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    tile.OccupyingPiece.HasSpyware = true;
                }
            }

            return true;
        }

        private bool ExecuteSpywareColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    tile.OccupyingPiece.HasSpyware = true;
                }
            }

            return true;
        }

        private bool ExecuteOrbSpyRadial(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                tile.HasOrbSpy = true;
                tile.OrbSpyOwner = piece.Owner;
            }

            return true;
        }

        private bool ExecuteOrbSpyRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                tile.HasOrbSpy = true;
                tile.OrbSpyOwner = piece.Owner;
            }

            return true;
        }

        private bool ExecuteOrbSpyColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                tile.HasOrbSpy = true;
                tile.OrbSpyOwner = piece.Owner;
            }

            return true;
        }

        // MAINTENANCE
        private bool ExecuteRefurbRadial(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                tile.Refurbish();
            }

            return true;
        }

        private bool ExecuteRefurbRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                tile.Refurbish();
            }

            return true;
        }

        private bool ExecuteRefurbColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                tile.Refurbish();
            }

            return true;
        }

        // DEBUFFS
        private bool ExecuteBankruptRadial(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (!tile.IsOccupied())
                {
                    tile.IsBankrupt = true;
                    tile.BankruptOwner = piece.Owner;
                }
            }

            return true;
        }

        private bool ExecuteBankruptRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (!tile.IsOccupied())
                {
                    tile.IsBankrupt = true;
                    tile.BankruptOwner = piece.Owner;
                }
            }

            return true;
        }

        private bool ExecuteBankruptColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (!tile.IsOccupied())
                {
                    tile.IsBankrupt = true;
                    tile.BankruptOwner = piece.Owner;
                }
            }

            return true;
        }

        private bool ExecutePurifyRadial(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied())
                {
                    if (tile.OccupyingPiece.Owner == piece.Owner)
                    {
                        // Remove negative modifiers from friendlies
                        tile.OccupyingPiece.RemoveNegativeModifiers();
                    }
                    else
                    {
                        // Remove positive modifiers from enemies
                        tile.OccupyingPiece.RemovePositiveModifiers();
                    }
                }
            }

            return true;
        }

        private bool ExecutePurifyRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied())
                {
                    if (tile.OccupyingPiece.Owner == piece.Owner)
                    {
                        tile.OccupyingPiece.RemoveNegativeModifiers();
                    }
                    else
                    {
                        tile.OccupyingPiece.RemovePositiveModifiers();
                    }
                }
            }

            return true;
        }

        private bool ExecutePurifyColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied())
                {
                    if (tile.OccupyingPiece.Owner == piece.Owner)
                    {
                        tile.OccupyingPiece.RemoveNegativeModifiers();
                    }
                    else
                    {
                        tile.OccupyingPiece.RemovePositiveModifiers();
                    }
                }
            }

            return true;
        }

        private bool ExecuteTripwireRadial(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    tile.OccupyingPiece.HasTripwire = true;
                    tile.OccupyingPiece.TripwireTile = tile.Position;
                }
            }

            return true;
        }

        private bool ExecuteTripwireRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    tile.OccupyingPiece.HasTripwire = true;
                    tile.OccupyingPiece.TripwireTile = tile.Position;
                }
            }

            return true;
        }

        private bool ExecuteTripwireColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    tile.OccupyingPiece.HasTripwire = true;
                    tile.OccupyingPiece.TripwireTile = tile.Position;
                }
            }

            return true;
        }

        private bool ExecuteInhibitRadial(Piece piece)
        {
            var tiles = GetScopeTiles(piece, PowerScope.Radial, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    tile.OccupyingPiece.HasInhibitor = true;
                }
            }

            return true;
        }

        private bool ExecuteInhibitRow(Piece piece)
        {
            var tiles = gameState.Board.GetRowTiles(piece.Position.y, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    tile.OccupyingPiece.HasInhibitor = true;
                }
            }

            return true;
        }

        private bool ExecuteInhibitColumn(Piece piece)
        {
            var tiles = gameState.Board.GetColumnTiles(piece.Position.x, piece.QuadradiusStacks);

            foreach (var tile in tiles)
            {
                if (tile.IsOccupied() && tile.OccupyingPiece.Owner != piece.Owner)
                {
                    tile.OccupyingPiece.HasInhibitor = true;
                }
            }

            return true;
        }

        // Continued in next file...
    }
}
