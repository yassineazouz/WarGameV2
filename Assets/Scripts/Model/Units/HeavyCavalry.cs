using Wargame.Core;

namespace Wargame.Model.Units
{
    public class HeavyCavalry : Unit
    {
        public HeavyCavalry()
        {
            UnitType = UnitType.HeavyCavalry;
            Name = "Heavy Cavalry";
            Stats = new UnitStats
            {
                MaxHealthPoints = 40,
                CurrentHealthPoints = 40,
                AttackPower = 15,
                DefensePower = 4,
                MovementPoints = 4,
                CurrentMovementPoints = 4,
                VisionRange = 3
            };
            AttackStrategy = new MeleeAttackStrategy();
        }
    }
}
