using Wargame.Core;

namespace Wargame.Model.Units
{
    public class Archer : Unit
    {
        public Archer()
        {
            UnitType = UnitType.Archer;
            Name = "Archer";
            Stats = new UnitStats
            {
                MaxHealthPoints = 15,
                CurrentHealthPoints = 15,
                AttackPower = 8,
                DefensePower = 1,
                MovementPoints = 2,
                CurrentMovementPoints = 2,
                VisionRange = 4
            };
            AttackStrategy = new RangedAttackStrategy(3);
        }
    }
}
