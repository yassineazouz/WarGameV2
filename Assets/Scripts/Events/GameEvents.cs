using System;
using Wargame.Model.Units;
using Wargame.Model.Players;
using Wargame.Model.Map;

namespace Wargame.Events
{
    public static class GameEvents
    {
        // Événements d'unité
        public static event Action<Unit, HexCell> OnUnitMoved;
        public static event Action<Unit> OnUnitCreated;
        public static event Action<Unit> OnUnitDestroyed;
        public static event Action<Unit, int, int> OnUnitHealthChanged;
        public static event Action<Unit> OnUnitSelected;
        public static event Action<Unit> OnUnitDeselected;

        // Événements de combat
        public static event Action<Unit, Unit> OnCombatStarted;
        public static event Action<Unit, Unit, int> OnCombatResolved;
        
        // Événements de tour
        public static event Action<Player> OnTurnStarted;
        public static event Action<Player> OnTurnEnded;
        
        // Événements de jeu
        public static event Action<Player> OnVictory;
        public static event Action OnGameStarted;
        public static event Action OnGameEnded;
        public static event Action<string> OnGameMessage; // Messages généraux

        // Méthodes de déclenchement
        public static void UnitMoved(Unit unit, HexCell cell) 
            => OnUnitMoved?.Invoke(unit, cell);
        
        public static void UnitCreated(Unit unit) 
            => OnUnitCreated?.Invoke(unit);
        
        public static void UnitDestroyed(Unit unit) 
            => OnUnitDestroyed?.Invoke(unit);
        
        public static void UnitHealthChanged(Unit unit, int oldHP, int newHP) 
            => OnUnitHealthChanged?.Invoke(unit, oldHP, newHP);
        
        public static void UnitSelected(Unit unit) 
            => OnUnitSelected?.Invoke(unit);
        
        public static void UnitDeselected(Unit unit) 
            => OnUnitDeselected?.Invoke(unit);
        
        public static void CombatStarted(Unit attacker, Unit defender) 
            => OnCombatStarted?.Invoke(attacker, defender);
        
        public static void CombatResolved(Unit attacker, Unit defender, int damage) 
            => OnCombatResolved?.Invoke(attacker, defender, damage);
        
        public static void TurnStarted(Player player) 
            => OnTurnStarted?.Invoke(player);
        
        public static void TurnEnded(Player player) 
            => OnTurnEnded?.Invoke(player);
        
        public static void Victory(Player winner) 
            => OnVictory?.Invoke(winner);
        
        public static void GameStarted() 
            => OnGameStarted?.Invoke();
        
        public static void GameEnded() 
            => OnGameEnded?.Invoke();
        
        public static void GameMessage(string message) 
            => OnGameMessage?.Invoke(message);
    }
}