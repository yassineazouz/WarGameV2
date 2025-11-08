using System;
using System.Collections.Generic;
using Wargame.Core;
using Wargame.Model.Units;

namespace Wargame.Model.Players
{
    /// <summary>
    /// Classe de base abstraite pour tous les joueurs
    /// </summary>
    [Serializable]
    public abstract class Player
    {
        public string Id { get; private set; }
        public string Name { get; set; }
        public PlayerType PlayerType { get; protected set; }
        public List<Unit> Units { get; private set; }

        protected Player(string name)
        {
            Id = Guid.NewGuid().ToString();
            Name = name;
            Units = new List<Unit>();
        }

        /// <summary>
        /// Ajoute une unité au joueur
        /// </summary>
        public void AddUnit(Unit unit)
        {
            if (unit == null)
                throw new ArgumentNullException(nameof(unit));

            unit.Owner = this;
            Units.Add(unit);
        }

        /// <summary>
        /// Retire une unité du joueur
        /// </summary>
        public void RemoveUnit(Unit unit)
        {
            if (unit == null)
                throw new ArgumentNullException(nameof(unit));

            Units.Remove(unit);
        }

        /// <summary>
        /// Vérifie si le joueur a encore des unités vivantes
        /// </summary>
        public bool HasUnitsAlive()
        {
            return Units.Exists(u => u.Stats.IsAlive);
        }

        /// <summary>
        /// Vérifie si le joueur a des unités pouvant encore se déplacer
        /// </summary>
        public bool HasUnitsWithMovement()
        {
            return Units.Exists(u => u.Stats.IsAlive && u.Stats.CanMove);
        }

        /// <summary>
        /// Démarre le tour du joueur (réinitialise les unités)
        /// </summary>
        public virtual void StartTurn()
        {
            foreach (var unit in Units)
            {
                if (unit.Stats.IsAlive)
                {
                    unit.StartTurn();
                }
            }
        }

        /// <summary>
        /// Termine le tour du joueur
        /// </summary>
        public virtual void EndTurn()
        {
            // Peut être overridé par les classes dérivées
        }

        public override string ToString()
        {
            return $"{Name} ({PlayerType}) - {Units.Count} units";
        }
    }
}