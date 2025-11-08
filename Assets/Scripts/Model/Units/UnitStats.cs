namespace Wargame.Model.Units
{
    using System;

    [Serializable]
    public class UnitStats
    {
        public int MaxHealthPoints { get; set; }
        public int CurrentHealthPoints { get; set; }
        public int AttackPower { get; set; }
        public int DefensePower { get; set; }
        public int MovementPoints { get; set; }
        public int CurrentMovementPoints { get; set; }
        public int VisionRange { get; set; }

        public bool IsAlive => CurrentHealthPoints > 0;
        public bool CanMove => CurrentMovementPoints > 0;

        public void ResetMovementPoints()
        {
            CurrentMovementPoints = MovementPoints;
        }

        public void TakeDamage(int damage)
        {
            CurrentHealthPoints = Math.Max(0, CurrentHealthPoints - damage);
        }

        public void Heal(int amount)
        {
            CurrentHealthPoints = Math.Min(MaxHealthPoints, CurrentHealthPoints + amount);
        }

        public UnitStats Clone()
        {
            return new UnitStats
            {
                MaxHealthPoints = MaxHealthPoints,
                CurrentHealthPoints = CurrentHealthPoints,
                AttackPower = AttackPower,
                DefensePower = DefensePower,
                MovementPoints = MovementPoints,
                CurrentMovementPoints = CurrentMovementPoints,
                VisionRange = VisionRange
            };
        }
    }
}