using System.Collections.Generic;
using System.Linq;
using Wargame.Model.Game;
using Wargame.Model.Units;
using Wargame.Model.Map;
using Wargame.Model.Pathfinding;
using Wargame.Events;

namespace Wargame.Controllers
{
    public class UnitController
    {
        private GameState _gameState;
        private FogOfWar _fogOfWar;
        private PathFinder _pathFinder;
        private MovementValidator _movementValidator;

        public Unit SelectedUnit { get; private set; }
        public HexCell SelectedUnitCell { get; private set; }

        public UnitController(GameState gameState, FogOfWar fogOfWar)
        {
            _gameState = gameState;
            _fogOfWar = fogOfWar;
            _pathFinder = new PathFinder(gameState.Map);
            _movementValidator = new MovementValidator(gameState.Map);
        }

        public void SelectUnit(Unit unit)
        {
            if (SelectedUnit != null)
            {
                GameEvents.UnitDeselected(SelectedUnit);
            }

            SelectedUnit = unit;
            SelectedUnitCell = FindUnitCell(unit);
            GameEvents.UnitSelected(unit);
        }

        public void DeselectUnit()
        {
            if (SelectedUnit != null)
            {
                GameEvents.UnitDeselected(SelectedUnit);
                SelectedUnit = null;
                SelectedUnitCell = null;
            }
        }

        public bool MoveUnit(Unit unit, HexCell targetCell)
        {
            var fromCell = FindUnitCell(unit);
            if (fromCell == null)
                return false;

            if (!_movementValidator.CanMove(unit, fromCell, targetCell))
                return false;

            // Calculer le chemin
            var path = _pathFinder.FindPath(fromCell, targetCell, unit);
            if (path == null || path.Count == 0)
                return false;

            // Calculer le coût
            int pathCost = _movementValidator.CalculatePathCost(path);

            // Déplacer l'unité
            _gameState.Map.MoveUnit(unit, fromCell, targetCell);
            unit.Stats.CurrentMovementPoints -= pathCost;
            unit.HasActedThisTurn = true;

            GameEvents.UnitMoved(unit, targetCell);
            _fogOfWar.UpdateVision(_gameState.CurrentPlayer);

            return true;
        }

        public List<HexCell> GetReachableCells(Unit unit)
        {
            var fromCell = FindUnitCell(unit);
            if (fromCell == null)
                return new List<HexCell>();

            return _pathFinder.GetReachableCells(fromCell, unit);
        }

        public List<HexCell> GetAttackableCells(Unit unit)
        {
            var unitCell = FindUnitCell(unit);
            if (unitCell == null)
                return new List<HexCell>();

            var attackableCells = new List<HexCell>();

            foreach (var cell in _gameState.Map.GetAllCells())
            {
                if (cell.IsOccupied && 
                    cell.OccupyingUnit.Owner != unit.Owner &&
                    _movementValidator.IsInAttackRange(unit, unitCell, cell))
                {
                    attackableCells.Add(cell);
                }
            }

            return attackableCells;
        }

        private HexCell FindUnitCell(Unit unit)
        {
            return _gameState.Map.GetAllCells().FirstOrDefault(c => c.OccupyingUnit == unit);
        }
    }
}