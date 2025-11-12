using UnityEngine;
using CUPSE.Core;
using CUPSE.Powers;

namespace CUPSE
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game Settings")]
        public GameMode gameMode = GameMode.LocalHotseat;
        public int randomSeed = -1; // -1 = random

        private GameState gameState;
        private MovementSystem movementSystem;
        private PowerExecutor powerExecutor;

        public GameState GameState => gameState;
        public MovementSystem MovementSystem => movementSystem;
        public PowerExecutor PowerExecutor => powerExecutor;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            InitializeGame();
        }

        public void InitializeGame()
        {
            int seed = randomSeed == -1 ? System.Environment.TickCount : randomSeed;
            gameState = new GameState(gameMode, seed);
            movementSystem = new MovementSystem(gameState);
            powerExecutor = new PowerExecutor(gameState);

            Debug.Log($"Game initialized with seed: {seed}");
            Debug.Log($"Player 1 pieces: {gameState.Player1Pieces.Count}");
            Debug.Log($"Player 2 pieces: {gameState.Player2Pieces.Count}");
        }

        public void SelectPiece(Piece piece)
        {
            if (piece.Owner != gameState.CurrentPlayer)
            {
                Debug.LogWarning("Cannot select opponent's piece");
                return;
            }

            gameState.SelectedPiece = piece;
            Debug.Log($"Selected piece at {piece.Position}");
        }

        public bool TryMovePiece(Vector2Int targetPos)
        {
            if (gameState.SelectedPiece == null)
            {
                Debug.LogWarning("No piece selected");
                return false;
            }

            var legalMoves = movementSystem.GetLegalMoves(gameState.SelectedPiece);
            if (!legalMoves.Contains(targetPos))
            {
                Debug.LogWarning($"Illegal move to {targetPos}");
                return false;
            }

            bool success = movementSystem.MovePiece(gameState.SelectedPiece, targetPos);
            if (success)
            {
                gameState.HasMovedThisTurn = true;
                gameState.RemainingMoves--;

                if (gameState.RemainingMoves <= 0)
                {
                    EndTurn();
                }

                return true;
            }

            return false;
        }

        public bool TryExecutePower(PowerType power)
        {
            if (gameState.SelectedPiece == null)
            {
                Debug.LogWarning("No piece selected");
                return false;
            }

            bool success = powerExecutor.ExecutePower(gameState.SelectedPiece, power);
            if (success)
            {
                Debug.Log($"Executed power: {power}");
            }

            return success;
        }

        public void EndTurn()
        {
            Debug.Log($"Player {gameState.CurrentPlayer + 1} turn ended");

            // Check for game over
            if (gameState.IsGameOver())
            {
                int winner = gameState.GetWinner();
                Debug.Log($"Game Over! Player {winner + 1} wins!");
                return;
            }

            gameState.SwitchPlayer();
            Debug.Log($"Now Player {gameState.CurrentPlayer + 1}'s turn (Round {gameState.RoundNumber})");
        }

        public void RestartGame()
        {
            InitializeGame();
        }
    }
}
