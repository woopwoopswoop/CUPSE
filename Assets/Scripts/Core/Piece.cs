using System.Collections.Generic;
using UnityEngine;

namespace CUPSE.Core
{
    public class Piece
    {
        public int Owner { get; private set; } // 0 = Player1, 1 = Player2
        public Vector2Int Position { get; set; }
        public Dictionary<PowerType, int> PowerInventory { get; private set; }

        // Modifiers (activated states)
        public int QuadradiusStacks { get; set; }
        public int MoveAgainStacks { get; set; }
        public bool HasClimbTile { get; set; }
        public bool HasMoveDiagonal { get; set; }
        public bool HasFlatToSphere { get; set; }
        public bool IsInvisible { get; set; }
        public bool HasJumpProof { get; set; }
        public int SwitcherooStacks { get; set; } // 0, 1, or 2
        public int ScavengerStacks { get; set; } // 0, 1, or 2

        // Debuffs
        public bool HasSpyware { get; set; }
        public bool HasTripwire { get; set; }
        public Vector2Int TripwireTile { get; set; }
        public bool HasInhibitor { get; set; }
        public bool IsParasiteHost { get; set; } // Enemy has parasited this piece
        public List<int> ParasiteOwners { get; private set; } // Which players have parasited this piece

        // Network participation
        public bool IsParasiteSource { get; set; } // This piece activated Parasite
        public bool IsScavengerActive { get; set; }
        public bool IsPowerPlantActive { get; set; }
        public bool IsNetworkBridgeActive { get; set; }

        public Piece(int owner, Vector2Int startPosition)
        {
            Owner = owner;
            Position = startPosition;
            PowerInventory = new Dictionary<PowerType, int>();
            ParasiteOwners = new List<int>();
            QuadradiusStacks = 0;
            MoveAgainStacks = 0;
            SwitcherooStacks = 0;
            ScavengerStacks = 0;
        }

        public void AddPower(PowerType power, int count = 1)
        {
            if (PowerInventory.ContainsKey(power))
            {
                PowerInventory[power] += count;
            }
            else
            {
                PowerInventory[power] = count;
            }
        }

        public void RemovePower(PowerType power, int count = 1)
        {
            if (!PowerInventory.ContainsKey(power)) return;

            PowerInventory[power] -= count;
            if (PowerInventory[power] <= 0)
            {
                PowerInventory.Remove(power);
            }
        }

        public int GetPowerCount(PowerType power)
        {
            return PowerInventory.ContainsKey(power) ? PowerInventory[power] : 0;
        }

        public bool HasPower(PowerType power)
        {
            return PowerInventory.ContainsKey(power) && PowerInventory[power] > 0;
        }

        public void ClearAllPowers()
        {
            PowerInventory.Clear();
        }

        // Check if this piece would meltdown after adding a power
        public bool WouldMeltdown(PowerType power)
        {
            int newCount = GetPowerCount(power) + 1;
            return newCount >= 10;
        }

        // Check current state for meltdown
        public PowerType? CheckMeltdown()
        {
            foreach (var kvp in PowerInventory)
            {
                if (kvp.Value >= 10)
                {
                    return kvp.Key;
                }
            }
            return null;
        }

        public void RemovePositiveModifiers()
        {
            QuadradiusStacks = 0;
            HasClimbTile = false;
            HasMoveDiagonal = false;
            HasFlatToSphere = false;
            IsInvisible = false;
            HasJumpProof = false;
            MoveAgainStacks = 0;
            IsParasiteSource = false;
            IsScavengerActive = false;
        }

        public void RemoveNegativeModifiers()
        {
            HasSpyware = false;
            HasTripwire = false;
            HasInhibitor = false;
            IsParasiteHost = false;
            ParasiteOwners.Clear();
        }

        public void RemoveAllModifiers()
        {
            RemovePositiveModifiers();
            RemoveNegativeModifiers();
        }

        public Dictionary<PowerType, int> CloneInventory()
        {
            return new Dictionary<PowerType, int>(PowerInventory);
        }
    }
}
