using UnityEngine;

namespace Wargame.Model.Units
{
    using System;
    using Wargame.Core;
    using Wargame.Model.Players;

    public abstract class Unit
    {
        public string Id { get; private set; }
        public string Name { get; set; }
        public UnitType UnitType { get; protected set; }
        public UnitStats Stats { get; protected set; }
        public IAttackStrategy AttackStrategy { get; protected set; }
        public Player Owner { get; set; }
        public bool HasActedThisTurn { get; set; }

        protected Unit()
        {
            Id = Guid.NewGuid().ToString();
        }

        public virtual void StartTurn()
        {
            Stats.ResetMovementPoints();
            HasActedThisTurn = false;
            
            // Récupération si l'unité ne bouge pas
            if (!HasActedThisTurn)
            {
                int healAmount = (int)Math.Ceiling(Stats.MaxHealthPoints * GameConstants.RECOVERY_RATE);
                Stats.Heal(healAmount);
            }
        }

        public virtual bool CanAttack(Unit target)
        {
            return Stats.IsAlive && target != null && target.Stats.IsAlive && target.Owner != Owner;
        }

        public override string ToString()
        {
            return $"{Name} ({UnitType}) - HP: {Stats.CurrentHealthPoints}/{Stats.MaxHealthPoints}";
        }
    }
}
