namespace Wargame.Model.Units
{
    using Wargame.Core;
    using Wargame.Model.Map;
    
    public class RangedAttackStrategy : IAttackStrategy
    {
        public AttackType AttackType => AttackType.Ranged;
        public int Range { get; private set; }

        public RangedAttackStrategy(int range = 3)
        {
            Range = range;
        }

        public bool CanAttack(Unit attacker, Unit target, HexCell attackerCell, HexCell targetCell)
        {
            int distance = attackerCell.GetDistance(targetCell);
            return distance > 1 && distance <= Range;
        }

        public int CalculateDamage(Unit attacker, Unit target, HexCell targetCell)
        {
            var terrainEffect = TerrainEffect.GetEffect(targetCell.TerrainType);
            var modifiedDefense = target.Stats.DefensePower + 
                (int)Math.Ceiling(target.Stats.DefensePower * terrainEffect.DefenseBonus);
            
            // Les attaques à distance sont moins puissantes
            int reducedAttack = (int)(attacker.Stats.AttackPower * 0.8f);
            return Math.Max(1, reducedAttack - modifiedDefense);
        }
    }
} 
