using System;
using Wargame.Model.Players;

namespace Wargame.Model.Game
{
    /// <summary>
    /// Condition de victoire : survivre pendant X tours
    /// </summary>
    [Serializable]
    public class SurvivalVictory : IVictoryCondition
    {
        public int TurnsToSurvive { get; set; }
        private Player _defenderPlayer;

        public SurvivalVictory(int turnsToSurvive, Player defender = null)
        {
            if (turnsToSurvive <= 0)
                throw new ArgumentException("Turns to survive must be positive", nameof(turnsToSurvive));

            TurnsToSurvive = turnsToSurvive;
            _defenderPlayer = defender;
        }

        public bool CheckVictory(GameState gameState, Player player)
        {
            if (gameState == null || player == null)
                return false;

            // Si un défenseur spécifique est défini, vérifier uniquement pour lui
            if (_defenderPlayer != null && player != _defenderPlayer)
                return false;

            // Le joueur gagne s'il a survécu le nombre de tours requis
            return gameState.CurrentTurnNumber >= TurnsToSurvive && player.HasUnitsAlive();
        }

        public string GetDescription()
        {
            if (_defenderPlayer != null)
            {
                return $"{_defenderPlayer.Name} must survive for {TurnsToSurvive} turns";
            }
            return $"Survive for {TurnsToSurvive} turns with at least one unit alive";
        }

        public VictoryType GetVictoryType()
        {
            return VictoryType.Survival;
        }

        public override string ToString()
        {
            return "Survival Victory: " + GetDescription();
        }
    }
}