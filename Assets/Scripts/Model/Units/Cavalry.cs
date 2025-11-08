using Wargame.Core;

namespace Wargame.Model.Units
{
    public class Cavalry : Unit
    {
        public Cavalry()
        {
            UnitType = UnitType.Cavalry;
            Name = "Cavalry";
            Stats = new UnitStats
            {
                MaxHealthPoints = 25,
                CurrentHealthPoints = 25,
                AttackPower = 12,
                DefensePower = 3,
                MovementPoints = 5,
                CurrentMovementPoints = 5,
                VisionRange = 4
            };
            AttackStrategy = new MeleeAttackStrategy();
        }
    }
}

