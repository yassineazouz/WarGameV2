using System;

namespace Wargame.Model.Combat
{
    /// <summary>
    /// Résultat d'un combat entre deux unités
    /// </summary>
    [Serializable]
    public class CombatResult
    {
        public int DamageDealt { get; set; }
        public bool DefenderDestroyed { get; set; }
        public int AttackerHPBefore { get; set; }
        public int AttackerHPAfter { get; set; }
        public int DefenderHPBefore { get; set; }
        public int DefenderHPAfter { get; set; }
        public bool CounterAttackOccurred { get; set; }
        public int CounterDamage { get; set; }

        public CombatResult()
        {
            CounterAttackOccurred = false;
            CounterDamage = 0;
        }

        public override string ToString()
        {
            return $"Combat Result: Damage={DamageDealt}, DefenderDestroyed={DefenderDestroyed}, " +
                   $"Attacker HP: {AttackerHPBefore}->{AttackerHPAfter}, " +
                   $"Defender HP: {DefenderHPBefore}->{DefenderHPAfter}";
        }
    }
}