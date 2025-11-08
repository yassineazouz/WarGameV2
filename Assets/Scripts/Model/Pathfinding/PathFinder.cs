using System.Collections.Generic;
using System.Linq;
using Wargame.Model.Map;
using Wargame.Model.Units;
using Wargame.Core;

namespace Wargame.Model.Pathfinding
{
    public class PathFinder
    {
        private GameMap _map;

        public PathFinder(GameMap map)
        {
            _map = map;
        }

        public List<HexCell> FindPath(HexCell start, HexCell goal, Unit unit)
        {
            var openSet = new List<PathNode>();
            var closedSet = new HashSet<HexCell>();
            var allNodes = new Dictionary<HexCell, PathNode>();

            var startNode = new PathNode(start) { GCost = 0, HCost = start.GetDistance(goal) };
            openSet.Add(startNode);
            allNodes[start] = startNode;

            int iterations = 0;

            while (openSet.Count > 0 && iterations < GameConstants.PATHFINDING_MAX_ITERATIONS)
            {
                iterations++;

                // Trier pour trouver le nœud avec le plus petit FCost
                openSet.Sort();
                var currentNode = openSet[0];
                openSet.RemoveAt(0);

                if (currentNode.Cell == goal)
                {
                    return ReconstructPath(currentNode);
                }

                closedSet.Add(currentNode.Cell);

                foreach (var neighbor in _map.GetNeighbors(currentCell))
                {
                    if (visited.Contains(neighbor))
                        continue;

                    if (!neighbor.IsWalkable)
                        continue;

                    if (neighbor.IsOccupied && neighbor.OccupyingUnit.Owner != unit.Owner)
                        continue;

                    var terrainEffect = neighbor.GetTerrainEffect();
                    int newMovementLeft = movementLeft - terrainEffect.MovementCost;

                    if (newMovementLeft >= 0)
                    {
                        visited.Add(neighbor);
                        queue.Enqueue((neighbor, newMovementLeft));
                    }
                }
            }

            return reachable;
        }
    }
}
