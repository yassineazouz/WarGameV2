using System.Collections.Generic;
using Wargame.Model.Game;
using Wargame.Model.Map;
using Wargame.Model.Players;
using Wargame.Model.Combat;
using Wargame.Events;

namespace Wargame.Controllers
{
    public class GameController
    {
        public GameState GameState { get; private set; }
        public TurnManager TurnManager { get; private set; }
        public FogOfWar FogOfWar { get; private set; }
        public UnitController UnitController { get; private set; }
        public CombatController CombatController { get; private set; }
        
        private IVictoryCondition _victoryCondition;

        public GameController()
        {
        }

        public void InitializeGame(Scenario scenario)
        {
            // Créer la carte
            var map = new GameMap(scenario.MapWidth, scenario.MapHeight);

            // Appliquer le terrain
            foreach (var kvp in scenario.TerrainSetup)
            {
                var cell = map.GetCell(kvp.Key);
                if (cell != null)
                    cell.TerrainType = kvp.Value;
            }

            // Créer les joueurs
            var players = new List<Player>();
            foreach (var playerSetup in scenario.Players)
            {
                Player player = playerSetup.PlayerType == Core.PlayerType.Human
                    ? new HumanPlayer(playerSetup.Name)
                    : new AIPlayer(playerSetup.Name, map);
                players.Add(player);
            }

            // Placer les unités
            foreach (var kvp in scenario.UnitPlacements)
            {
                var cell = map.GetCell(kvp.Key);
                if (cell != null)
                {
                    var unit = Model.Units.UnitFactory.CreateUnit(kvp.Value.UnitType);
                    var player = players[kvp.Value.PlayerIndex];
                    player.AddUnit(unit);
                    map.PlaceUnit(unit, cell);
                    GameEvents.UnitCreated(unit);
                }
            }

            // Initialiser l'état du jeu
            GameState = new GameState(map, players);
            TurnManager = new TurnManager(GameState);
            FogOfWar = new FogOfWar(map);
            
            foreach (var player in players)
            {
                FogOfWar.InitializePlayer(player);
            }

            // Initialiser les contrôleurs
            UnitController = new UnitController(GameState, FogOfWar);
            CombatController = new CombatController(GameState);

            _victoryCondition = scenario.VictoryCondition;

            // Démarrer le jeu
            TurnManager.StartGame();
            FogOfWar.UpdateVision(GameState.CurrentPlayer);
        }

        public void Update(float deltaTime)
        {
            // Vérifier les conditions de victoire
            CheckVictoryConditions();

            // Si c'est le tour de l'IA, calculer et exécuter les actions
            if (GameState.CurrentPlayer is AIPlayer aiPlayer && !GameState.IsGameOver)
            {
                ExecuteAITurn(aiPlayer);
            }
        }

        private void ExecuteAITurn(AIPlayer aiPlayer)
        {
            var actions = aiPlayer.CalculateNextMoves();

            foreach (var action in actions)
            {
                switch (action.ActionType)
                {
                    case AIActionType.Move:
                        UnitController.MoveUnit(action.Unit, action.TargetCell);
                        break;
                    case AIActionType.Attack:
                        CombatController.Attack(action.Unit, action.TargetUnit);
                        break;
                }
            }

            EndTurn();
        }

        public void EndTurn()
        {
            TurnManager.EndTurn();
            FogOfWar.UpdateVision(GameState.CurrentPlayer);
        }

        private void CheckVictoryConditions()
        {
            if (GameState.IsGameOver)
                return;

            foreach (var player in GameState.Players)
            {
                if (_victoryCondition.CheckVictory(GameState, player))
                {
                    GameState.IsGameOver = true;
                    GameState.Winner = player;
                    GameEvents.Victory(player);
                    GameEvents.GameEnded();
                    break;
                }
            }
        }
    }
}