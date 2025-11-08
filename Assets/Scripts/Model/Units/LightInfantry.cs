using Wargame.Core;

namespace Wargame.Model.Units
{
    public class LightInfantry : Unit
    {
        public LightInfantry()
        {
            UnitType = UnitType.LightInfantry;
            Name = "Light Infantry";
            Stats = new UnitStats
            {
                MaxHealthPoints = 20,
                CurrentHealthPoints = 20,
                AttackPower = 6,
                DefensePower = 2,
                MovementPoints = 3,
                CurrentMovementPoints = 3,
                VisionRange = 3
            };
            AttackStrategy = new MeleeAttackStrategy();
        }
    }
}
