# CUPSE - Checkers Ultra Plus Super Edition

## Project Structure

### Core/
- **Board.cs**: 8x8 board with elevation system (-3 to +3)
- **Tile.cs**: Individual tile with elevation, holes, orbs, and modifications
- **Piece.cs**: Game piece with owner, position, powers, and modifiers
- **PowerType.cs**: Enum of all 80+ power types
- **PowerOrb.cs**: Power orb that spawns on tiles
- **GameState.cs**: Main game state manager
- **MovementSystem.cs**: Handles piece movement, captures, and chain captures
- **DeterministicRNG.cs**: Deterministic RNG for online play synchronization
- **GameManager.cs**: Unity MonoBehaviour that orchestrates the game

### Powers/
- **PowerExecutor.cs**: Main power execution dispatcher (partial class)
- **PowerExecutor_Implementations.cs**: Implementation of powers (part 1)
- **PowerExecutor_Implementations2.cs**: Implementation of powers (part 2)
- **PowerExecutor_Implementations3.cs**: Implementation of attack powers

## Implemented Features

### Core Mechanics
- ✅ 8x8 board with elevation system (-3 to +3)
- ✅ 12 pieces per player in standard checkers layout
- ✅ Orthogonal movement (4-adjacent)
- ✅ Elevation constraints (step up ≤ +1, step down any amount)
- ✅ Capture by entering tile (no jump-over requirement)
- ✅ Power orbs spawn every 7 rounds
- ✅ Deterministic RNG for online synchronization
- ✅ Meltdown system (10+ same powers)
- ✅ Holes (permanent impassable tiles)

### All 80+ Powers Implemented
- Meta: Multiply, OrbicRehash, GrowQuadradius, 2x
- Bombs: Bombs, SmartBombs, SnakeTunneling
- Elevation: RaiseTile, LowerTile, Plateau, Moat, Trenches, Walls
- Invert/Dredge: All variants (Radial/Row/Column)
- Learning: Teach, Learn, Pilfer (all scopes)
- Network: Parasite, Scavenger, PowerPlant, NetworkBridge
- Movement: MoveAgain, MoveDiagonal, ClimbTile, FlatToSphere, Relocate, Hotspot, Switcheroo, Centerpult
- Stealth: Invisible, JumpProof
- Scramble/Swap: All scopes
- Intel: Spyware, OrbSpy
- Maintenance: Refurb
- Debuffs: Bankrupt, Purify, Tripwire, Inhibit
- Attacks: Kamikaze, Destroy, Acidic, Recruit
- Special: Beneficiary

## To Do
- [ ] Unity visualization (BoardView, PieceView)
- [ ] UI for power selection and piece movement
- [ ] AI implementation (3 difficulties)
- [ ] Online networking (host/join with deterministic lockstep)
- [ ] Neon sci-fi visuals
- [ ] Save/Load system
- [ ] Action log
- [ ] Settings menu

## Testing
Currently the game logic is complete but needs Unity visualization layer.
To test:
1. Attach GameManager to a GameObject in Unity
2. Set GameMode to LocalHotseat
3. Use the API: SelectPiece(), TryMovePiece(), TryExecutePower(), EndTurn()

## Notes
- All randomness uses DeterministicRNG for online sync
- Powers support GrowQuadradius for extended range
- Network powers (Parasite, Scavenger, PowerPlant) broadcast to all network pieces
- Meltdown triggers when any power count >= 10
