using System.Linq;
using Wargame.Model.Game;
using Wargame.Model.Units;
using Wargame.Model.Map;
using Wargame.Model.Combat;

namespace Wargame.Controllers
{
    public class CombatController
    {
        private GameState _gameState;
        private CombatResolver _combatResolver;

        public CombatController(GameState gameState)
        {
            _gameState = gameState;
            _combatResolver = new CombatResolver();
        }

        public CombatResult Attack(Unit attacker, Unit defender)
        {
            var attackerCell = FindUnitCell(attacker);
            var defenderCell = FindUnitCell(defender);

            if (attackerCell == null || defenderCell == null)
                return null;

            var result = _combatResolver.ResolveCombat(attacker, defender, attackerCell, defenderCell);

            // Si le défenseur est détruit, retirer son unité
            if (result.DefenderDestroyed)
            {
                defenderCell.OccupyingUnit = null;
                defender.Owner.RemoveUnit(defender);

                // L'attaquant prend la place si c'est une attaque au corps à corps
                if (attackerCell.GetDistance(defenderCell) == 1)
                {
                    _gameState.Map.MoveUnit(attacker, attackerCell, defenderCell);
                }
            }

            attacker.HasActedThisTurn = true;

            return result;
        }

        private HexCell FindUnitCell(Unit unit)
        {
            return _gameState.Map.GetAllCells().FirstOrDefault(c => c.OccupyingUnit == unit);
        }
    }
}