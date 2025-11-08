using UnityEngine;
using Wargame.Model.Game;
using Wargame.Events;

namespace Wargame.Controllers
{
    public class TurnController : MonoBehaviour
    {
        private GameController _gameController;

        public void Initialize(GameController gameController)
        {
            _gameController = gameController;
        }

        public void EndCurrentTurn()
        {
            if (_gameController == null || _gameController.GameState.IsGameOver)
                return;

            _gameController.EndTurn();
        }

        public bool CanEndTurn()
        {
            return _gameController != null && 
                   _gameController.TurnManager != null &&
                   _gameController.TurnManager.CanEndTurn();
        }

        public string GetCurrentPlayerName()
        {
            return _gameController?.GameState.CurrentPlayer?.Name ?? "Unknown";
        }

        public int GetCurrentTurnNumber()
        {
            return _gameController?.GameState.CurrentTurnNumber ?? 0;
        }
    }
}
