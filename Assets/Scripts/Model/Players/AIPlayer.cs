using System.Collections.Generic;
using System.Linq;
using Wargame.Core;
using Wargame.Model.Units;
using Wargame.Model.Map;
using Wargame.Model.Pathfinding;

namespace Wargame.Model.Players
{
    public class AIPlayer : Player
    {
        private GameMap _map;
        private PathFinder _pathFinder;
        private MovementValidator _movementValidator;

        public AIPlayer(string name, GameMap map) : base(name)
        {
            PlayerType = PlayerType.AI;
            _map = map;
            _pathFinder = new PathFinder(map);
            _movementValidator = new MovementValidator(map);
        }

        public List<AIAction> CalculateNextMoves()
        {
            var actions = new List<AIAction>();

            foreach (var unit in Units.Where(u => u.Stats.IsAlive && u.Stats.CanMove))
            {
                var currentCell = FindUnitCell(unit);
                if (currentCell == null)
                    continue;

                // Chercher une cible ennemie
                var target = FindNearestEnemy(currentCell);
                if (target == null)
                    continue;

                var targetCell = FindUnitCell(target);

                // Si en portée d'attaque, attaquer
                if (_movementValidator.IsInAttackRange(unit, currentCell, targetCell))
                {
                    actions.Add(new AIAction
                    {
                        ActionType = AIActionType.Attack,
                        Unit = unit,
                        TargetCell = targetCell,
                        TargetUnit = target
                    });
                }
                else
                {
                    // Sinon, se déplacer vers la cible
                    var reachableCells = _pathFinder.GetReachableCells(currentCell, unit);
                    var bestCell = FindClosestCellToTarget(reachableCells, targetCell);

                    if (bestCell != null && bestCell != currentCell)
                    {
                        actions.Add(new AIAction
                        {
                            ActionType = AIActionType.Move,
                            Unit = unit,
                            TargetCell = bestCell
                        });
                    }
                }
            }

            return actions;
        }

        private HexCell FindUnitCell(Unit unit)
        {
            return _map.GetAllCells().FirstOrDefault(c => c.OccupyingUnit == unit);
        }

        private Unit FindNearestEnemy(HexCell fromCell)
        {
            Unit nearestEnemy = null;
            int minDistance = int.MaxValue;

            foreach (var cell in _map.GetAllCells())
            {
                if (cell.IsOccupied && cell.OccupyingUnit.Owner != this)
                {
                    int distance = fromCell.GetDistance(cell);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        nearestEnemy = cell.OccupyingUnit;
                    }
                }
            }

            return nearestEnemy;
        }

        private HexCell FindClosestCellToTarget(List<HexCell> candidates, HexCell target)
        {
            if (candidates.Count == 0)
                return null;

            return candidates.OrderBy(c => c.GetDistance(target)).First();
        }
    }

    public enum AIActionType
    {
        Move,
        Attack,
        Wait
    }

    public class AIAction
    {
        public AIActionType ActionType { get; set; }
        public Unit Unit { get; set; }
        public HexCell TargetCell { get; set; }
        public Unit TargetUnit { get; set; }
    }
}
