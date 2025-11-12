using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using CUPSE.Core;

namespace CUPSE.Powers
{
    public partial class PowerExecutor
    {
        private GameState gameState;

        public PowerExecutor(GameState gameState)
        {
            this.gameState = gameState;
        }

        public bool ExecutePower(Piece piece, PowerType power)
        {
            if (!piece.HasPower(power))
                return false;

            // Execute the power based on type
            bool success = false;

            switch (power)
            {
                // Meta powers
                case PowerType.Multiply:
                    success = ExecuteMultiply(piece);
                    break;
                case PowerType.OrbicRehash:
                    success = ExecuteOrbicRehash(piece);
                    break;
                case PowerType.GrowQuadradius:
                    success = ExecuteGrowQuadradius(piece);
                    break;
                case PowerType.TwoX:
                    success = ExecuteTwoX(piece);
                    break;

                // Bombs
                case PowerType.Bombs:
                    success = ExecuteBombs(piece);
                    break;
                case PowerType.SmartBombs:
                    success = ExecuteSmartBombs(piece);
                    break;
                case PowerType.SnakeTunneling:
                    success = ExecuteSnakeTunneling(piece);
                    break;

                // Elevation - Single Tile
                case PowerType.RaiseTile:
                    success = true; // Requires tile selection
                    break;
                case PowerType.LowerTile:
                    success = true; // Requires tile selection
                    break;

                // Elevation - Area
                case PowerType.Plateau:
                    success = ExecutePlateau(piece);
                    break;
                case PowerType.Moat:
                    success = ExecuteMoat(piece);
                    break;
                case PowerType.TrenchRow:
                    success = ExecuteTrenchRow(piece);
                    break;
                case PowerType.TrenchColumn:
                    success = ExecuteTrenchColumn(piece);
                    break;
                case PowerType.WallRow:
                    success = ExecuteWallRow(piece);
                    break;
                case PowerType.WallColumn:
                    success = ExecuteWallColumn(piece);
                    break;

                // Invert
                case PowerType.InvertRadial:
                    success = ExecuteInvertRadial(piece);
                    break;
                case PowerType.InvertRow:
                    success = ExecuteInvertRow(piece);
                    break;
                case PowerType.InvertColumn:
                    success = ExecuteInvertColumn(piece);
                    break;

                // Dredge
                case PowerType.DredgeRadial:
                    success = ExecuteDredgeRadial(piece);
                    break;
                case PowerType.DredgeRow:
                    success = ExecuteDredgeRow(piece);
                    break;
                case PowerType.DredgeColumn:
                    success = ExecuteDredgeColumn(piece);
                    break;

                // Learning/Teaching
                case PowerType.TeachRadial:
                    success = ExecuteTeachRadial(piece);
                    break;
                case PowerType.TeachRow:
                    success = ExecuteTeachRow(piece);
                    break;
                case PowerType.TeachColumn:
                    success = ExecuteTeachColumn(piece);
                    break;
                case PowerType.LearnRadial:
                    success = ExecuteLearnRadial(piece);
                    break;
                case PowerType.LearnRow:
                    success = ExecuteLearnRow(piece);
                    break;
                case PowerType.LearnColumn:
                    success = ExecuteLearnColumn(piece);
                    break;
                case PowerType.PilferRadial:
                    success = ExecutePilferRadial(piece);
                    break;
                case PowerType.PilferRow:
                    success = ExecutePilferRow(piece);
                    break;
                case PowerType.PilferColumn:
                    success = ExecutePilferColumn(piece);
                    break;

                // Network Powers
                case PowerType.ParasiteRadial:
                    success = ExecuteParasiteRadial(piece);
                    break;
                case PowerType.ParasiteRow:
                    success = ExecuteParasiteRow(piece);
                    break;
                case PowerType.ParasiteColumn:
                    success = ExecuteParasiteColumn(piece);
                    break;
                case PowerType.Scavenger:
                    success = ExecuteScavenger(piece);
                    break;
                case PowerType.PowerPlant:
                    success = ExecutePowerPlant(piece);
                    break;
                case PowerType.NetworkBridge:
                    success = ExecuteNetworkBridge(piece);
                    break;

                // Movement Modifiers
                case PowerType.MoveAgain:
                    success = ExecuteMoveAgain(piece);
                    break;
                case PowerType.MoveDiagonal:
                    success = ExecuteMoveDiagonal(piece);
                    break;
                case PowerType.ClimbTile:
                    success = ExecuteClimbTile(piece);
                    break;
                case PowerType.FlatToSphere:
                    success = ExecuteFlatToSphere(piece);
                    break;
                case PowerType.Relocate:
                    success = ExecuteRelocate(piece);
                    break;
                case PowerType.Hotspot:
                    success = ExecuteHotspot(piece);
                    break;
                case PowerType.Switcheroo:
                    success = true; // Requires piece selection
                    break;
                case PowerType.Centerpult:
                    success = true; // Handled by movement system
                    break;

                // Stealth & Defense
                case PowerType.Invisible:
                    success = ExecuteInvisible(piece);
                    break;
                case PowerType.JumpProof:
                    success = ExecuteJumpProof(piece);
                    break;

                // Scramble
                case PowerType.ScrambleRadial:
                    success = ExecuteScrambleRadial(piece);
                    break;
                case PowerType.ScrambleRow:
                    success = ExecuteScrambleRow(piece);
                    break;
                case PowerType.ScrambleColumn:
                    success = ExecuteScrambleColumn(piece);
                    break;

                // Swap
                case PowerType.SwapRadial:
                    success = ExecuteSwapRadial(piece);
                    break;
                case PowerType.SwapRow:
                    success = ExecuteSwapRow(piece);
                    break;
                case PowerType.SwapColumn:
                    success = ExecuteSwapColumn(piece);
                    break;

                // Intel
                case PowerType.SpywareRadial:
                    success = ExecuteSpywareRadial(piece);
                    break;
                case PowerType.SpywareRow:
                    success = ExecuteSpywareRow(piece);
                    break;
                case PowerType.SpywareColumn:
                    success = ExecuteSpywareColumn(piece);
                    break;
                case PowerType.OrbSpyRadial:
                    success = ExecuteOrbSpyRadial(piece);
                    break;
                case PowerType.OrbSpyRow:
                    success = ExecuteOrbSpyRow(piece);
                    break;
                case PowerType.OrbSpyColumn:
                    success = ExecuteOrbSpyColumn(piece);
                    break;

                // Maintenance
                case PowerType.RefurbRadial:
                    success = ExecuteRefurbRadial(piece);
                    break;
                case PowerType.RefurbRow:
                    success = ExecuteRefurbRow(piece);
                    break;
                case PowerType.RefurbColumn:
                    success = ExecuteRefurbColumn(piece);
                    break;

                // Debuffs
                case PowerType.BankruptRadial:
                    success = ExecuteBankruptRadial(piece);
                    break;
                case PowerType.BankruptRow:
                    success = ExecuteBankruptRow(piece);
                    break;
                case PowerType.BankruptColumn:
                    success = ExecuteBankruptColumn(piece);
                    break;
                case PowerType.PurifyRadial:
                    success = ExecutePurifyRadial(piece);
                    break;
                case PowerType.PurifyRow:
                    success = ExecutePurifyRow(piece);
                    break;
                case PowerType.PurifyColumn:
                    success = ExecutePurifyColumn(piece);
                    break;
                case PowerType.TripwireRadial:
                    success = ExecuteTripwireRadial(piece);
                    break;
                case PowerType.TripwireRow:
                    success = ExecuteTripwireRow(piece);
                    break;
                case PowerType.TripwireColumn:
                    success = ExecuteTripwireColumn(piece);
                    break;
                case PowerType.InhibitRadial:
                    success = ExecuteInhibitRadial(piece);
                    break;
                case PowerType.InhibitRow:
                    success = ExecuteInhibitRow(piece);
                    break;
                case PowerType.InhibitColumn:
                    success = ExecuteInhibitColumn(piece);
                    break;

                // Attacks
                case PowerType.KamikazeRadial:
                    success = ExecuteKamikazeRadial(piece);
                    break;
                case PowerType.KamikazeRow:
                    success = ExecuteKamikazeRow(piece);
                    break;
                case PowerType.KamikazeColumn:
                    success = ExecuteKamikazeColumn(piece);
                    break;
                case PowerType.DestroyRadial:
                    success = ExecuteDestroyRadial(piece);
                    break;
                case PowerType.DestroyRow:
                    success = ExecuteDestroyRow(piece);
                    break;
                case PowerType.DestroyColumn:
                    success = ExecuteDestroyColumn(piece);
                    break;
                case PowerType.AcidicRadial:
                    success = ExecuteAcidicRadial(piece);
                    break;
                case PowerType.AcidicRow:
                    success = ExecuteAcidicRow(piece);
                    break;
                case PowerType.AcidicColumn:
                    success = ExecuteAcidicColumn(piece);
                    break;
                case PowerType.RecruitRadial:
                    success = ExecuteRecruitRadial(piece);
                    break;
                case PowerType.RecruitRow:
                    success = ExecuteRecruitRow(piece);
                    break;
                case PowerType.RecruitColumn:
                    success = ExecuteRecruitColumn(piece);
                    break;

                // Special
                case PowerType.Beneficiary:
                    success = ExecuteBeneficiary(piece);
                    break;

                default:
                    return false;
            }

            if (success)
            {
                piece.RemovePower(power);
            }

            return success;
        }

        // Helper method to get tiles based on scope
        private List<Tile> GetScopeTiles(Piece piece, PowerScope scope, int widening = 0)
        {
            switch (scope)
            {
                case PowerScope.Radial:
                    int radius = 1 + widening;
                    return gameState.Board.GetRadialTiles(piece.Position, radius);
                case PowerScope.Row:
                    return gameState.Board.GetRowTiles(piece.Position.y, widening);
                case PowerScope.Column:
                    return gameState.Board.GetColumnTiles(piece.Position.x, widening);
                case PowerScope.Global:
                    return gameState.Board.GetAllTiles();
                default:
                    return new List<Tile> { gameState.Board.GetTile(piece.Position) };
            }
        }

        // Implementation continued in next file due to length...
    }
}
