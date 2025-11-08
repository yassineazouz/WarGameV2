using System;
using System.Collections.Generic;
using Wargame.Model.Players;
using Wargame.Model.Map;

namespace Wargame.Model.Game
{
    /// <summary>
    /// Représente l'état complet du jeu
    /// </summary>
    [Serializable]
    public class GameState
    {
        public GameMap Map { get; set; }
        public List<Player> Players { get; set; }
        public int CurrentTurnNumber { get; set; }
        public Player CurrentPlayer { get; set; }
        public bool IsGameOver { get; set; }
        public Player Winner { get; set; }
        public DateTime GameStartTime { get; private set; }

        public GameState(GameMap map, List<Player> players)
        {
            if (map == null)
                throw new ArgumentNullException(nameof(map));
            if (players == null || players.Count < 2)
                throw new ArgumentException("Game requires at least 2 players");

            Map = map;
            Players = players;
            CurrentTurnNumber = 0;
            CurrentPlayer = players[0];
            IsGameOver = false;
            Winner = null;
            GameStartTime = DateTime.Now;
        }

        /// <summary>
        /// Obtient l'index du joueur actuel
        /// </summary>
        public int GetCurrentPlayerIndex()
        {
            return Players.IndexOf(CurrentPlayer);
        }

        /// <summary>
        /// Vérifie si un joueur spécifique est le joueur actuel
        /// </summary>
        public bool IsCurrentPlayer(Player player)
        {
            return CurrentPlayer == player;
        }

        public override string ToString()
        {
            return $"GameState: Turn {CurrentTurnNumber}, Current Player: {CurrentPlayer?.Name}, " +
                   $"GameOver: {IsGameOver}";
        }
    }
}