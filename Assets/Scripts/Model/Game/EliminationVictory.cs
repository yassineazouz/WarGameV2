using System.Linq;
using Wargame.Model.Players;

namespace Wargame.Model.Game
{
    /// <summary>
    /// Condition de victoire : éliminer tous les adversaires
    /// </summary>
    public class EliminationVictory : IVictoryCondition
    {
        public bool CheckVictory(GameState gameState, Player player)
        {
            if (gameState == null || player == null)
                return false;

            // Vérifier si tous les autres joueurs sont éliminés
            var enemyPlayers = gameState.Players.Where(p => p != player);
            
            foreach (var enemy in enemyPlayers)
            {
                if (enemy.HasUnitsAlive())
                {
                    return false; // Il reste au moins un ennemi vivant
                }
            }

            return true; // Tous les ennemis sont éliminés
        }

        public string GetDescription()
        {
            return "Destroy all enemy units to win";
        }

        public VictoryType GetVictoryType()
        {
            return VictoryType.Elimination;
        }

        public override string ToString()
        {
            return "Elimination Victory: " + GetDescription();
        }
    }
}