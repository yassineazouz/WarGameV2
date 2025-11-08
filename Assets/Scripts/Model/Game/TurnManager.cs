using System;
using Wargame.Model.Players;
using Wargame.Events;

namespace Wargame.Model.Game
{
    /// <summary>
    /// Gère le système de tours du jeu
    /// </summary>
    public class TurnManager
    {
        private GameState _gameState;
        private int _currentPlayerIndex;

        public TurnManager(GameState gameState)
        {
            _gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            _currentPlayerIndex = 0;
        }

        /// <summary>
        /// Démarre le jeu
        /// </summary>
        public void StartGame()
        {
            _gameState.CurrentPlayer = _gameState.Players[0];
            _gameState.CurrentPlayer.StartTurn();
            _gameState.CurrentTurnNumber = 1;
            
            GameEvents.GameStarted();
            GameEvents.TurnStarted(_gameState.CurrentPlayer);
        }

        /// <summary>
        /// Termine le tour actuel et passe au suivant
        /// </summary>
        public void EndTurn()
        {
            if (_gameState.IsGameOver)
                return;

            // Terminer le tour du joueur actuel
            _gameState.CurrentPlayer.EndTurn();
            GameEvents.TurnEnded(_gameState.CurrentPlayer);

            // Passer au joueur suivant
            _currentPlayerIndex = (_currentPlayerIndex + 1) % _gameState.Players.Count;
            
            // Si on revient au premier joueur, incrémenter le numéro de tour
            if (_currentPlayerIndex == 0)
            {
                _gameState.CurrentTurnNumber++;
            }

            // Démarrer le tour du nouveau joueur
            _gameState.CurrentPlayer = _gameState.Players[_currentPlayerIndex];
            _gameState.CurrentPlayer.StartTurn();
            
            GameEvents.TurnStarted(_gameState.CurrentPlayer);
        }

        /// <summary>
        /// Vérifie si le tour peut être terminé
        /// </summary>
        public bool CanEndTurn()
        {
            // Le joueur peut toujours terminer son tour (même avec des points de mouvement restants)
            return !_gameState.IsGameOver;
        }

        /// <summary>
        /// Force la fin du jeu
        /// </summary>
        public void EndGame(Player winner)
        {
            _gameState.IsGameOver = true;
            _gameState.Winner = winner;
            GameEvents.Victory(winner);
            GameEvents.GameEnded();
        }

        public override string ToString()
        {
            return $"TurnManager: Turn {_gameState.CurrentTurnNumber}, " +
                   $"Current Player: {_gameState.CurrentPlayer?.Name}";
        }
    }
}