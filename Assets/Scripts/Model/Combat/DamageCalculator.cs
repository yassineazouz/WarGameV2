using System;
using Wargame.Core;
using Wargame.Model.Units;
using Wargame.Model.Map;

namespace Wargame.Model.Combat
{
    public class DamageCalculator
    {
        private Random _random;

        public DamageCalculator()
        {
            _random = new Random();
        }

        public DamageCalculator(int seed)
        {
            _random = new Random(seed);
        }

        public int CalculateDamage(Unit attacker, Unit defender, HexCell defenderCell)
        {
            // Récupérer les effets du terrain
            var terrainEffect = defenderCell.GetTerrainEffect();

            // Calculer la défense modifiée par le terrain
            int baseDefense = defender.Stats.DefensePower;
            int defenseBonus = (int)Math.Ceiling(baseDefense * terrainEffect.DefenseBonus);
            int totalDefense = baseDefense + defenseBonus;

            // Calculer l'attaque modifiée par le terrain
            int baseAttack = attacker.Stats.AttackPower;
            int attackBonus = (int)Math.Ceiling(baseAttack * terrainEffect.AttackBonus);
            int totalAttack = baseAttack + attackBonus;

            // Dégâts bruts
            int baseDamage = Math.Max(GameConstants.MIN_DAMAGE, totalAttack - totalDefense);

            // Ajouter de l'aléatoire
            int randomness = (int)(baseDamage * GameConstants.DAMAGE_RANDOMNESS);
            int randomModifier = _random.Next(-randomness, randomness + 1);
            int finalDamage = Math.Max(GameConstants.MIN_DAMAGE, baseDamage + randomModifier);

            return finalDamage;
        }

        public int CalculateCounterDamage(Unit defender, Unit attacker, HexCell attackerCell)
        {
            // Le contre-attaque fait généralement moins de dégâts
            int baseDamage = CalculateDamage(defender, attacker, attackerCell);
            return (int)(baseDamage * 0.5f); // 50% de contre-attaque
        }
    }
}