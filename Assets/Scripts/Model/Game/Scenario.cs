using System;
using System.Collections.Generic;
using Wargame.Core;
using Wargame.Model.Players;
using Wargame.Model.Units;
using Wargame.Model.Map;

namespace Wargame.Model.Game
{
    [Serializable]
    public class Scenario
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int MapWidth { get; set; }
        public int MapHeight { get; set; }
        public List<PlayerSetup> Players { get; set; }
        public Dictionary<HexCoordinates, TerrainType> TerrainSetup { get; set; }
        public Dictionary<HexCoordinates, UnitPlacement> UnitPlacements { get; set; }
        public IVictoryCondition VictoryCondition { get; set; }

        public Scenario()
        {
            Players = new List<PlayerSetup>();
            TerrainSetup = new Dictionary<HexCoordinates, TerrainType>();
            UnitPlacements = new Dictionary<HexCoordinates, UnitPlacement>();
        }
    }

    [Serializable]
    public class PlayerSetup
    {
        public string Name { get; set; }
        public PlayerType PlayerType { get; set; }
    }

    [Serializable]
    public class UnitPlacement
    {
        public UnitType UnitType { get; set; }
        public int PlayerIndex { get; set; }
    }
}
