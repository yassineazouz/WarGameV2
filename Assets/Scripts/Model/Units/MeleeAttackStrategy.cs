namespace Wargame.Model.Units
{
    using Wargame.Core;
    using Wargame.Model.Map;
    
    public class MeleeAttackStrategy : IAttackStrategy
    {
        public AttackType AttackType => AttackType.Melee;
        public int Range => 1;

        public bool CanAttack(Unit attacker, Unit target, HexCell attackerCell, HexCell targetCell)
        {
            return attackerCell.GetDistance(targetCell) <= Range;
        }

        public int CalculateDamage(Unit attacker, Unit target, HexCell targetCell)
        {
            var terrainEffect = TerrainEffect.GetEffect(targetCell.TerrainType);
            var modifiedDefense = target.Stats.DefensePower + 
                (int)Math.Ceiling(target.Stats.DefensePower * terrainEffect.DefenseBonus);
            
            return Math.Max(1, attacker.Stats.AttackPower - modifiedDefense);
        }
    }
    
}  