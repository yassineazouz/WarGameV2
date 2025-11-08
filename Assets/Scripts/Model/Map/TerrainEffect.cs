using System.Collections.Generic;
using Wargame.Core;

namespace Wargame.Model.Map
{
    public class TerrainEffect
    {
        public int MovementCost { get; set; }
        public float DefenseBonus { get; set; }
        public float AttackBonus { get; set; }
        public bool IsWalkable { get; set; }

        private static readonly Dictionary<TerrainType, TerrainEffect> _effects = 
            new Dictionary<TerrainType, TerrainEffect>
        {
            { 
                TerrainType.Plain, 
                new TerrainEffect 
                { 
                    MovementCost = 1, 
                    DefenseBonus = 0f, 
                    AttackBonus = 0f,
                    IsWalkable = true
                } 
            },
            { 
                TerrainType.Forest, 
                new TerrainEffect 
                { 
                    MovementCost = 2, 
                    DefenseBonus = 0.3f, 
                    AttackBonus = 0f,
                    IsWalkable = true
                } 
            },
            { 
                TerrainType.Mountain, 
                new TerrainEffect 
                { 
                    MovementCost = 3, 
                    DefenseBonus = 0.4f, 
                    AttackBonus = 0.2f,
                    IsWalkable = true
                } 
            },
            { 
                TerrainType.Hill, 
                new TerrainEffect 
                { 
                    MovementCost = 2, 
                    DefenseBonus = 0.2f, 
                    AttackBonus = 0.1f,
                    IsWalkable = true
                } 
            },
            { 
                TerrainType.Fortress, 
                new TerrainEffect 
                { 
                    MovementCost = 1, 
                    DefenseBonus = 0.6f, 
                    AttackBonus = 0f,
                    IsWalkable = true
                } 
            },
            { 
                TerrainType.Water, 
                new TerrainEffect 
                { 
                    MovementCost = 99, 
                    DefenseBonus = 0f, 
                    AttackBonus = 0f,
                    IsWalkable = false
                } 
            }
        };

        public static TerrainEffect GetEffect(TerrainType terrain)
        {
            return _effects.ContainsKey(terrain) 
                ? _effects[terrain] 
                : _effects[TerrainType.Plain];
        }

        // Pour modification dynamique des effets si besoin
        public static void SetEffect(TerrainType terrain, TerrainEffect effect)
        {
            _effects[terrain] = effect;
        }
    }
}