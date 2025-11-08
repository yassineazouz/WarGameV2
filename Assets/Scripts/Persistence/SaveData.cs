using System;
using System.Collections.Generic;
using Wargame.Core;
using Wargame.Model.Map;

namespace Wargame.Persistence
{
    [Serializable]
    public class SaveData
    {
        public int MapWidth { get; set; }
        public int MapHeight { get; set; }
        public int CurrentTurnNumber { get; set; }
        public int CurrentPlayerIndex { get; set; }
        
        public List<PlayerData> Players { get; set; }
        public List<MapCellData> MapCells { get; set; }
        public List<UnitData> Units { get; set; }

        public SaveData()
        {
            Players = new List<PlayerData>();
            MapCells = new List<MapCellData>();
            Units = new List<UnitData>();
        }
    }

    [Serializable]
    public class PlayerData
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public PlayerType PlayerType { get; set; }
    }

    [Serializable]
    public class MapCellData
    {
        public int Q { get; set; }
        public int R { get; set; }
        public TerrainType TerrainType { get; set; }
        public bool IsExplored { get; set; }
    }

    [Serializable]
    public class UnitData
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public UnitType UnitType { get; set; }
        public string OwnerId { get; set; }
        public int Q { get; set; }
        public int R { get; set; }
        public int CurrentHealthPoints { get; set; }
        public int CurrentMovementPoints { get; set; }
        public bool HasActedThisTurn { get; set; }
    }
}