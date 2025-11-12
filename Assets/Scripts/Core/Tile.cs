using UnityEngine;

namespace CUPSE.Core
{
    public class Tile
    {
        public Vector2Int Position { get; private set; }
        public int Elevation { get; set; }
        public bool IsHole { get; set; }
        public Piece OccupyingPiece { get; set; }
        public PowerOrb Orb { get; set; }

        // Tile modifications
        public bool IsHotspot { get; set; }
        public bool IsBankrupt { get; set; }
        public bool HasOrbSpy { get; set; }
        public bool HasPowerPlant { get; set; }
        public int HotspotOwner { get; set; } // -1 = none, 0 = player1, 1 = player2
        public int BankruptOwner { get; set; }
        public int OrbSpyOwner { get; set; }

        public Tile(int x, int y)
        {
            Position = new Vector2Int(x, y);
            Elevation = 0;
            IsHole = false;
            HotspotOwner = -1;
            BankruptOwner = -1;
            OrbSpyOwner = -1;
        }

        public void ClampElevation()
        {
            Elevation = Mathf.Clamp(Elevation, -3, 3);
        }

        public bool IsPassable()
        {
            return !IsHole;
        }

        public bool IsOccupied()
        {
            return OccupyingPiece != null;
        }

        public bool HasOrb()
        {
            return Orb != null;
        }

        public void Refurbish()
        {
            // Remove modifications but keep elevation
            IsHotspot = false;
            IsBankrupt = false;
            HasOrbSpy = false;
            HasPowerPlant = false;
            HotspotOwner = -1;
            BankruptOwner = -1;
            OrbSpyOwner = -1;
            IsHole = false;
            Orb = null;
        }
    }
}
