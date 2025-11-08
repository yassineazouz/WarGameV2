namespace Wargame.Model.Units
{
    using Wargame.Core;
    using Wargame.Model.Map;
    
    public interface IAttackStrategy
    {
        AttackType AttackType { get; }
        int Range { get; }
        bool CanAttack(Unit attacker, Unit target, HexCell attackerCell, HexCell targetCell);
        int CalculateDamage(Unit attacker, Unit target, HexCell targetCell);
    }
}  