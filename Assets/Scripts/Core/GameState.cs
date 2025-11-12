using System.Collections.Generic;
using UnityEngine;

namespace CUPSE.Core
{
    public enum GameMode
    {
        LocalHotseat,
        VsAI,
        Online
    }

    public class GameState
    {
        public Board Board { get; private set; }
        public List<Piece> Player1Pieces { get; private set; }
        public List<Piece> Player2Pieces { get; private set; }
        public int CurrentPlayer { get; private set; } // 0 = Player1, 1 = Player2
        public int RoundNumber { get; private set; }
        public int TurnNumber { get; private set; }
        public DeterministicRNG RNG { get; private set; }
        public GameMode Mode { get; private set; }

        // Turn state
        public Piece SelectedPiece { get; set; }
        public int RemainingMoves { get; set; }
        public bool HasMovedThisTurn { get; set; }

        public GameState(GameMode mode, int? seed = null)
        {
            Mode = mode;
            Board = new Board();
            Player1Pieces = new List<Piece>();
            Player2Pieces = new List<Piece>();
            CurrentPlayer = 0;
            RoundNumber = 1;
            TurnNumber = 1;

            int actualSeed = seed ?? System.Environment.TickCount;
            RNG = new DeterministicRNG(actualSeed);

            InitializePieces();
        }

        private void InitializePieces()
        {
            // Player 1 (bottom) - first 3 ranks (y = 0, 1, 2)
            for (int y = 0; y < 3; y++)
            {
                for (int x = 0; x < Board.SIZE; x++)
                {
                    // Standard checkers pattern - pieces on alternating squares
                    if ((x + y) % 2 == 1)
                    {
                        var piece = new Piece(0, new Vector2Int(x, y));
                        Player1Pieces.Add(piece);
                        Board.GetTile(x, y).OccupyingPiece = piece;
                    }
                }
            }

            // Player 2 (top) - last 3 ranks (y = 5, 6, 7)
            for (int y = 5; y < Board.SIZE; y++)
            {
                for (int x = 0; x < Board.SIZE; x++)
                {
                    if ((x + y) % 2 == 1)
                    {
                        var piece = new Piece(1, new Vector2Int(x, y));
                        Player2Pieces.Add(piece);
                        Board.GetTile(x, y).OccupyingPiece = piece;
                    }
                }
            }
        }

        public List<Piece> GetPlayerPieces(int player)
        {
            return player == 0 ? Player1Pieces : Player2Pieces;
        }

        public List<Piece> GetOpponentPieces(int player)
        {
            return player == 0 ? Player2Pieces : Player1Pieces;
        }

        public void SwitchPlayer()
        {
            CurrentPlayer = 1 - CurrentPlayer;
            TurnNumber++;

            if (CurrentPlayer == 0)
            {
                RoundNumber++;
                CheckOrbSpawn();
            }

            ResetTurnState();
        }

        private void ResetTurnState()
        {
            SelectedPiece = null;
            RemainingMoves = 1;
            HasMovedThisTurn = false;
        }

        private void CheckOrbSpawn()
        {
            // Spawn orbs every 7 rounds
            if (RoundNumber % 7 == 0)
            {
                SpawnOrbs(2);
            }
        }

        public void SpawnOrbs(int count)
        {
            List<Tile> validTiles = new List<Tile>();

            foreach (var tile in Board.GetAllTiles())
            {
                if (!tile.IsHole && !tile.IsOccupied() && !tile.HasOrb())
                {
                    validTiles.Add(tile);
                }
            }

            for (int i = 0; i < count && validTiles.Count > 0; i++)
            {
                int index = RNG.Next(validTiles.Count);
                Tile tile = validTiles[index];
                validTiles.RemoveAt(index);

                PowerType randomPower = GetRandomPower();
                tile.Orb = new PowerOrb(randomPower);

                // Check if tile has Orb Spy
                if (tile.HasOrbSpy)
                {
                    tile.Orb.IsIdentityKnown = true;
                    tile.Orb.KnownByPlayer = tile.OrbSpyOwner;
                }

                // Check if tile is Power Plant - broadcast to network
                if (tile.HasPowerPlant)
                {
                    BroadcastPowerPlantPower(randomPower);
                    tile.Orb = null; // Orb is consumed immediately
                }
            }
        }

        private PowerType GetRandomPower()
        {
            // Get all power types except CancelMultiply (which is UI-only)
            var allPowers = System.Enum.GetValues(typeof(PowerType));
            List<PowerType> validPowers = new List<PowerType>();

            foreach (PowerType power in allPowers)
            {
                if (power != PowerType.CancelMultiply)
                {
                    validPowers.Add(power);
                }
            }

            int index = RNG.Next(validPowers.Count);
            return validPowers[index];
        }

        private void BroadcastPowerPlantPower(PowerType power)
        {
            // Give power to all friendly pieces
            foreach (var piece in GetPlayerPieces(CurrentPlayer))
            {
                piece.AddPower(power);
                CheckMeltdown(piece);
            }
        }

        public void RemovePiece(Piece piece)
        {
            if (piece.Owner == 0)
            {
                Player1Pieces.Remove(piece);
            }
            else
            {
                Player2Pieces.Remove(piece);
            }

            Tile tile = Board.GetTile(piece.Position);
            if (tile != null && tile.OccupyingPiece == piece)
            {
                tile.OccupyingPiece = null;
            }
        }

        public void CheckMeltdown(Piece piece)
        {
            PowerType? meltdownPower = piece.CheckMeltdown();
            if (meltdownPower.HasValue)
            {
                // Meltdown! Destroy piece and create hole
                Tile tile = Board.GetTile(piece.Position);
                if (tile != null)
                {
                    tile.IsHole = true;
                    tile.OccupyingPiece = null;
                    tile.Orb = null;
                }
                RemovePiece(piece);
            }
        }

        public bool IsGameOver()
        {
            // Player loses if they have no pieces or no legal moves
            if (Player1Pieces.Count == 0) return true;
            if (Player2Pieces.Count == 0) return true;

            // TODO: Check for no legal moves
            return false;
        }

        public int GetWinner()
        {
            if (Player1Pieces.Count == 0) return 1;
            if (Player2Pieces.Count == 0) return 0;
            return -1; // No winner
        }
    }
}
