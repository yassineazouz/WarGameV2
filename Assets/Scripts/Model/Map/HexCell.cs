using System;
using Wargame.Core;
using Wargame.Model.Units;

namespace Wargame.Model.Map
{
    [Serializable]
    public class HexCell
    {
        public HexCoordinates Coordinates { get; private set; }
        public TerrainType TerrainType { get; set; }
        public Unit OccupyingUnit { get; set; }
        public bool IsVisible { get; set; }
        public bool IsExplored { get; set; }

        public HexCell(int q, int r, TerrainType terrainType = TerrainType.Plain)
        {
            Coordinates = new HexCoordinates(q, r);
            TerrainType = terrainType;
            IsVisible = false;
            IsExplored = false;
        }

        public HexCell(HexCoordinates coords, TerrainType terrainType = TerrainType.Plain)
        {
            Coordinates = coords;
            TerrainType = terrainType;
            IsVisible = false;
            IsExplored = false;
        }

        public bool IsOccupied => OccupyingUnit != null;
        
        public bool IsWalkable => TerrainType != TerrainType.Water;

        public int GetDistance(HexCell other)
        {
            return Coordinates.Distance(other.Coordinates);
        }

        public TerrainEffect GetTerrainEffect()
        {
            return TerrainEffect.GetEffect(TerrainType);
        }

        public override string ToString()
        {
            return $"HexCell{Coordinates} - {TerrainType}" + 
                   (IsOccupied ? $" [Occupied by {OccupyingUnit.Name}]" : "");
        }
    }
}