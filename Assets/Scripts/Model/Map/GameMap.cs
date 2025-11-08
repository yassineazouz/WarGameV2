using System;
using System.Collections.Generic;
using System.Linq;
using Wargame.Core;
using Wargame.Model.Units;

namespace Wargame.Model.Map
{
    [Serializable]
    public class GameMap
    {
        private Dictionary<HexCoordinates, HexCell> _cells;
        
        public int Width { get; private set; }
        public int Height { get; private set; }

        public GameMap(int width, int height)
        {
            if (width < GameConstants.MIN_MAP_WIDTH || height < GameConstants.MIN_MAP_HEIGHT)
                throw new ArgumentException("Map too small");

            Width = width;
            Height = height;
            _cells = new Dictionary<HexCoordinates, HexCell>();
            InitializeMap();
        }

        private void InitializeMap()
        {
            for (int q = 0; q < Width; q++)
            {
                for (int r = 0; r < Height; r++)
                {
                    var coords = new HexCoordinates(q, r);
                    _cells[coords] = new HexCell(coords, TerrainType.Plain);
                }
            }
        }

        public HexCell GetCell(HexCoordinates coords)
        {
            return _cells.ContainsKey(coords) ? _cells[coords] : null;
        }

        public HexCell GetCell(int q, int r)
        {
            return GetCell(new HexCoordinates(q, r));
        }

        public bool IsValidCell(HexCoordinates coords)
        {
            return _cells.ContainsKey(coords);
        }

        public List<HexCell> GetNeighbors(HexCell cell)
        {
            var neighbors = new List<HexCell>();
            var neighborCoords = cell.Coordinates.GetAllNeighbors();

            foreach (var coord in neighborCoords)
            {
                var neighbor = GetCell(coord);
                if (neighbor != null)
                    neighbors.Add(neighbor);
            }

            return neighbors;
        }

        public List<HexCell> GetAllCells()
        {
            return _cells.Values.ToList();
        }

        public List<HexCell> GetCellsInRange(HexCell center, int range)
        {
            var cells = new List<HexCell>();

            foreach (var cell in _cells.Values)
            {
                if (cell.GetDistance(center) <= range)
                    cells.Add(cell);
            }

            return cells;
        }

        public Unit GetUnitAt(HexCoordinates coords)
        {
            var cell = GetCell(coords);
            return cell?.OccupyingUnit;
        }

        public void PlaceUnit(Unit unit, HexCell cell)
        {
            if (cell.IsOccupied)
                throw new InvalidOperationException("Cell is already occupied");

            cell.OccupyingUnit = unit;
        }

        public void RemoveUnit(HexCell cell)
        {
            if (!cell.IsOccupied)
                throw new InvalidOperationException("Cell is not occupied");

            cell.OccupyingUnit = null;
        }

        public void MoveUnit(Unit unit, HexCell fromCell, HexCell toCell)
        {
            if (fromCell.OccupyingUnit != unit)
                throw new InvalidOperationException("Unit not in source cell");

            if (toCell.IsOccupied)
                throw new InvalidOperationException("Destination cell occupied");

            fromCell.OccupyingUnit = null;
            toCell.OccupyingUnit = unit;
        }
    }
}