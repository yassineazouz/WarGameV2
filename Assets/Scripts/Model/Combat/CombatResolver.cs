using System;
using Wargame.Core;
using Wargame.Model.Units;
using Wargame.Model.Map;
using Wargame.Events;

namespace Wargame.Model.Combat
{
    public class CombatResolver
    {
        private DamageCalculator _damageCalculator;

        public CombatResolver()
        {
            _damageCalculator = new DamageCalculator();
        }

        public CombatResult ResolveCombat(Unit attacker, Unit defender, HexCell attackerCell, HexCell defenderCell)
        {
            if (!attacker.CanAttack(defender))
            {
                throw new InvalidOperationException("Attacker cannot attack this target");
            }

            if (!attacker.AttackStrategy.CanAttack(attacker, defender, attackerCell, defenderCell))
            {
                throw new InvalidOperationException("Target is out of range");
            }

            GameEvents.CombatStarted(attacker, defender);

            var result = new CombatResult
            {
                AttackerHPBefore = attacker.Stats.CurrentHealthPoints,
                DefenderHPBefore = defender.Stats.CurrentHealthPoints
            };

            // Calcul des dégâts de l'attaquant
            int damage = _damageCalculator.CalculateDamage(attacker, defender, defenderCell);
            
            // Application des dégâts au défenseur
            int oldDefenderHP = defender.Stats.CurrentHealthPoints;
            defender.Stats.TakeDamage(damage);
            
            result.DamageDealt = damage;
            result.DefenderDestroyed = !defender.Stats.IsAlive;
            result.DefenderHPAfter = defender.Stats.CurrentHealthPoints;

            GameEvents.UnitHealthChanged(defender, oldDefenderHP, defender.Stats.CurrentHealthPoints);

            // Contre-attaque si le défenseur est vivant et à portée de mêlée
            if (defender.Stats.IsAlive && 
                attackerCell.GetDistance(defenderCell) == 1 &&
                defender.AttackStrategy.AttackType == AttackType.Melee)
            {
                int counterDamage = _damageCalculator.CalculateCounterDamage(defender, attacker, attackerCell);
                int oldAttackerHP = attacker.Stats.CurrentHealthPoints;
                attacker.Stats.TakeDamage(counterDamage);
                result.AttackerHPAfter = attacker.Stats.CurrentHealthPoints;
                
                GameEvents.UnitHealthChanged(attacker, oldAttackerHP, attacker.Stats.CurrentHealthPoints);
            }
            else
            {
                result.AttackerHPAfter = attacker.Stats.CurrentHealthPoints;
            }

            GameEvents.CombatResolved(attacker, defender, damage);

            if (result.DefenderDestroyed)
            {
                GameEvents.UnitDestroyed(defender);
            }

            return result;
        }
    }
}