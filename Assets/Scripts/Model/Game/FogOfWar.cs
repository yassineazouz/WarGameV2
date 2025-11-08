using System.Collections.Generic;
using System.Linq;
using Wargame.Model.Map;
using Wargame.Model.Players;
using Wargame.Model.Units;

namespace Wargame.Model.Game
{
    public class FogOfWar
    {
        private GameMap _map;
        private Dictionary<Player, HashSet<HexCell>> _visibleCells;
        private Dictionary<Player, HashSet<HexCell>> _exploredCells;

        public FogOfWar(GameMap map)
        {
            _map = map;
            _visibleCells = new Dictionary<Player, HashSet<HexCell>>();
            _exploredCells = new Dictionary<Player, HashSet<HexCell>>();
        }

        public void InitializePlayer(Player player)
        {
            _visibleCells[player] = new HashSet<HexCell>();
            _exploredCells[player] = new HashSet<HexCell>();
        }

        public void UpdateVision(Player player)
        {
            // Réinitialiser les cellules visibles
            _visibleCells[player].Clear();

            // Calculer la vision depuis chaque unité du joueur
            foreach (var unit in player.Units.Where(u => u.Stats.IsAlive))
            {
                var unitCell = FindUnitCell(unit);
                if (unitCell == null)
                    continue;

                // Ajouter toutes les cellules dans le champ de vision
                var visibleCells = _map.GetCellsInRange(unitCell, unit.Stats.VisionRange);
                foreach (var cell in visibleCells)
                {
                    _visibleCells[player].Add(cell);
                    _exploredCells[player].Add(cell);
                    cell.IsVisible = true;
                    cell.IsExplored = true;
                }
            }

            // Marquer les cellules non visibles
            foreach (var cell in _map.GetAllCells())
            {
                if (!_visibleCells[player].Contains(cell))
                {
                    cell.IsVisible = false;
                }
            }
        }

        public bool IsVisible(Player player, HexCell cell)
        {
            return _visibleCells.ContainsKey(player) && _visibleCells[player].Contains(cell);
        }

        public bool IsExplored(Player player, HexCell cell)
        {
            return _exploredCells.ContainsKey(player) && _exploredCells[player].Contains(cell);
        }

        public List<HexCell> GetVisibleCells(Player player)
        {
            return _visibleCells.ContainsKey(player) 
                ? _visibleCells[player].ToList() 
                : new List<HexCell>();
        }

        public List<HexCell> GetExploredCells(Player player)
        {
            return _exploredCells.ContainsKey(player) 
                ? _exploredCells[player].ToList() 
                : new List<HexCell>();
        }

        private HexCell FindUnitCell(Unit unit)
        {
            return _map.GetAllCells().FirstOrDefault(c => c.OccupyingUnit == unit);
        }
    }
}
