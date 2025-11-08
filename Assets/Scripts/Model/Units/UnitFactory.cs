namespace Wargame.Model.Units
{
    using System;
    using Wargame.Core;

    public static class UnitFactory
    {
        public static Unit CreateUnit(UnitType unitType)
        {
            return unitType switch
            {
                UnitType.LightInfantry => new LightInfantry(),
                UnitType.HeavyInfantry => new HeavyInfantry(),
                UnitType.Archer => new Archer(),
                UnitType.Cavalry => new Cavalry(),
                UnitType.HeavyCavalry => new HeavyCavalry(),
                _ => throw new ArgumentException($"Unknown unit type: {unitType}")
            };
        }
    }
}
