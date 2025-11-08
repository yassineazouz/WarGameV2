using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Wargame.Model.Game;
using Wargame.Model.Map;
using Wargame.Model.Players;
using Wargame.Model.Units;
using Newtonsoft.Json;

namespace Wargame.Persistence
{
    /// <summary>
    /// Système de sauvegarde/chargement en JSON
    /// </summary>
    public class JsonSaveSystem : ISaveSystem
    {
        private const string SAVE_EXTENSION = ".json";

        public bool SaveGame(GameState gameState, string filePath)
        {
            try
            {
                // Ajouter l'extension si nécessaire
                if (!filePath.EndsWith(SAVE_EXTENSION))
                    filePath += SAVE_EXTENSION;

                // Créer le répertoire si nécessaire
                string directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var saveData = CreateSaveData(gameState);
                var json = JsonConvert.SerializeObject(saveData, Formatting.Indented);
                File.WriteAllText(filePath, json);

                Console.WriteLine($"Game saved successfully to: {filePath}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR - Failed to save game: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        public GameState LoadGame(string filePath)
        {
            try
            {
                // Ajouter l'extension si nécessaire
                if (!filePath.EndsWith(SAVE_EXTENSION))
                    filePath += SAVE_EXTENSION;

                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"Save file not found: {filePath}");
                    return null;
                }

                var json = File.ReadAllText(filePath);
                var saveData = JsonConvert.DeserializeObject<SaveData>(json);
                
                var gameState = RestoreGameState(saveData);
                Console.WriteLine($"Game loaded successfully from: {filePath}");
                return gameState;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR - Failed to load game: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return null;
            }
        }

        public bool SaveExists(string filePath)
        {
            if (!filePath.EndsWith(SAVE_EXTENSION))
                filePath += SAVE_EXTENSION;

            return File.Exists(filePath);
        }

        /// <summary>
        /// Crée les données de sauvegarde depuis l'état du jeu
        /// </summary>
        private SaveData CreateSaveData(GameState gameState)
        {
            var saveData = new SaveData
            {
                MapWidth = gameState.Map.Width,
                MapHeight = gameState.Map.Height,
                CurrentTurnNumber = gameState.CurrentTurnNumber,
                CurrentPlayerIndex = gameState.Players.IndexOf(gameState.CurrentPlayer),
                IsGameOver = gameState.IsGameOver,
                WinnerId = gameState.Winner?.Id
            };

            // Sauvegarder les joueurs
            foreach (var player in gameState.Players)
            {
                saveData.Players.Add(new PlayerData
                {
                    Id = player.Id,
                    Name = player.Name,
                    PlayerType = player.PlayerType
                });
            }

            // Sauvegarder les cellules de la carte
            foreach (var cell in gameState.Map.GetAllCells())
            {
                saveData.MapCells.Add(new MapCellData
                {
                    Q = cell.Coordinates.Q,
                    R = cell.Coordinates.R,
                    TerrainType = cell.TerrainType,
                    IsExplored = cell.IsExplored,
                    IsVisible = cell.IsVisible
                });
            }

            // Sauvegarder les unités
            foreach (var player in gameState.Players)
            {
                foreach (var unit in player.Units)
                {
                    var cell = gameState.Map.GetAllCells()
                        .FirstOrDefault(c => c.OccupyingUnit == unit);
                    
                    if (cell != null)
                    {
                        saveData.Units.Add(new UnitData
                        {
                            Id = unit.Id,
                            Name = unit.Name,
                            UnitType = unit.UnitType,
                            OwnerId = player.Id,
                            Q = cell.Coordinates.Q,
                            R = cell.Coordinates.R,
                            MaxHealthPoints = unit.Stats.MaxHealthPoints,
                            CurrentHealthPoints = unit.Stats.CurrentHealthPoints,
                            AttackPower = unit.Stats.AttackPower,
                            DefensePower = unit.Stats.DefensePower,
                            MovementPoints = unit.Stats.MovementPoints,
                            CurrentMovementPoints = unit.Stats.CurrentMovementPoints,
                            VisionRange = unit.Stats.VisionRange,
                            HasActedThisTurn = unit.HasActedThisTurn
                        });
                    }
                }
            }

            return saveData;
        }

        /// <summary>
        /// Restaure l'état du jeu depuis les données de sauvegarde
        /// </summary>
        private GameState RestoreGameState(SaveData saveData)
        {
            // Recréer la carte
            var map = new GameMap(saveData.MapWidth, saveData.MapHeight);

            // Restaurer les cellules
            foreach (var cellData in saveData.MapCells)
            {
                var cell = map.GetCell(cellData.Q, cellData.R);
                if (cell != null)
                {
                    cell.TerrainType = cellData.TerrainType;
                    cell.IsExplored = cellData.IsExplored;
                    cell.IsVisible = cellData.IsVisible;
                }
            }

            // Recréer les joueurs
            var players = new List<Player>();
            var playerIdMap = new Dictionary<string, Player>();

            foreach (var playerData in saveData.Players)
            {
                Player player = playerData.PlayerType == Core.PlayerType.Human
                    ? new HumanPlayer(playerData.Name)
                    : new AIPlayer(playerData.Name, map);
                
                // Restaurer l'ID via réflexion
                SetPrivateProperty(player, "Id", playerData.Id);
                
                players.Add(player);
                playerIdMap[playerData.Id] = player;
            }

            // Recréer les unités
            foreach (var unitData in saveData.Units)
            {
                var unit = UnitFactory.CreateUnit(unitData.UnitType);
                unit.Name = unitData.Name;
                
                // Restaurer toutes les stats
                unit.Stats.MaxHealthPoints = unitData.MaxHealthPoints;
                unit.Stats.CurrentHealthPoints = unitData.CurrentHealthPoints;
                unit.Stats.AttackPower = unitData.AttackPower;
                unit.Stats.DefensePower = unitData.DefensePower;
                unit.Stats.MovementPoints = unitData.MovementPoints;
                unit.Stats.CurrentMovementPoints = unitData.CurrentMovementPoints;
                unit.Stats.VisionRange = unitData.VisionRange;
                unit.HasActedThisTurn = unitData.HasActedThisTurn;

                // Restaurer l'ID
                SetPrivateProperty(unit, "Id", unitData.Id);

                // Assigner au joueur
                if (playerIdMap.TryGetValue(unitData.OwnerId, out var owner))
                {
                    owner.AddUnit(unit);
                    var cell = map.GetCell(unitData.Q, unitData.R);
                    if (cell != null)
                    {
                        map.PlaceUnit(unit, cell);
                    }
                }
            }

            // Recréer le GameState
            var gameState = new GameState(map, players)
            {
                CurrentTurnNumber = saveData.CurrentTurnNumber,
                CurrentPlayer = players[saveData.CurrentPlayerIndex],
                IsGameOver = saveData.IsGameOver
            };

            // Restaurer le gagnant si le jeu est terminé
            if (saveData.IsGameOver && !string.IsNullOrEmpty(saveData.WinnerId))
            {
                if (playerIdMap.TryGetValue(saveData.WinnerId, out var winner))
                {
                    gameState.Winner = winner;
                }
            }

            return gameState;
        }

        /// <summary>
        /// Définit une propriété privée via réflexion
        /// </summary>
        private void SetPrivateProperty(object obj, string propertyName, object value)
        {
            var type = obj.GetType();
            var property = type.GetProperty(propertyName);
            
            if (property != null && property.CanWrite)
            {
                property.SetValue(obj, value);
            }
            else
            {
                // Si c'est un backing field auto-généré
                var field = type.GetField($"<{propertyName}>k__BackingField",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                field?.SetValue(obj, value);
            }
        }

        /// <summary>
        /// Liste toutes les sauvegardes disponibles dans un répertoire
        /// </summary>
        public List<string> ListSaves(string directory)
        {
            try
            {
                if (!Directory.Exists(directory))
                    return new List<string>();

                return Directory.GetFiles(directory, $"*{SAVE_EXTENSION}")
                    .Select(Path.GetFileNameWithoutExtension)
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR - Failed to list saves: {ex.Message}");
                return new List<string>();
            }
        }

        /// <summary>
        /// Supprime une sauvegarde
        /// </summary>
        public bool DeleteSave(string filePath)
        {
            try
            {
                if (!filePath.EndsWith(SAVE_EXTENSION))
                    filePath += SAVE_EXTENSION;

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    Console.WriteLine($"Save deleted: {filePath}");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR - Failed to delete save: {ex.Message}");
                return false;
            }
        }
    }
}