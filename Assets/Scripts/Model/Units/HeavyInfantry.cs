using Wargame.Core;

namespace Wargame.Model.Units
{
    public class HeavyInfantry : Unit
    {
        public HeavyInfantry()
        {
            UnitType = UnitType.HeavyInfantry;
            Name = "Heavy Infantry";
            Stats = new UnitStats
            {
                MaxHealthPoints = 35,
                CurrentHealthPoints = 35,
                AttackPower = 10,
                DefensePower = 5,
                MovementPoints = 2,
                CurrentMovementPoints = 2,
                VisionRange = 2
            };
            AttackStrategy = new MeleeAttackStrategy();
        }
    }
}

