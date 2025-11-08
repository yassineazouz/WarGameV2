using Wargame.Model.Map;
using Wargame.Model.Units;

namespace Wargame.Model.Pathfinding
{
    public class MovementValidator
    {
        private GameMap _map;
        private PathFinder _pathFinder;

        public MovementValidator(GameMap map)
        {
            _map = map;
            _pathFinder = new PathFinder(map);
        }

        public bool CanMove(Unit unit, HexCell from, HexCell to)
        {
            if (!unit.Stats.CanMove)
                return false;

            if (!to.IsWalkable)
                return false;

            if (to.IsOccupied && to.OccupyingUnit.Owner == unit.Owner)
                return false;

            var path = _pathFinder.FindPath(from, to, unit);
            if (path == null)
                return false;

            int totalCost = CalculatePathCost(path);
            return totalCost <= unit.Stats.CurrentMovementPoints;
        }

        public int CalculatePathCost(System.Collections.Generic.List<HexCell> path)
        {
            int cost = 0;
            for (int i = 1; i < path.Count; i++)
            {
                var terrainEffect = path[i].GetTerrainEffect();
                cost += terrainEffect.MovementCost;
            }
            return cost;
        }

        public bool IsInAttackRange(Unit attacker, HexCell attackerCell, HexCell targetCell)
        {
            int distance = attackerCell.GetDistance(targetCell);
            return attacker.AttackStrategy.CanAttack(attacker, null, attackerCell, targetCell);
        }
    }
}