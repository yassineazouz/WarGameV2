using System;
using Wargame.Model.Map;

namespace Wargame.Model.Pathfinding
{
    public class PathNode : IComparable<PathNode>
    {
        public HexCell Cell { get; set; }
        public PathNode Parent { get; set; }
        public int GCost { get; set; } // Coût depuis le départ
        public int HCost { get; set; } // Heuristique vers l'arrivée
        public int FCost => GCost + HCost; // Coût total

        public PathNode(HexCell cell)
        {
            Cell = cell;
        }

        public int CompareTo(PathNode other)
        {
            int compare = FCost.CompareTo(other.FCost);
            if (compare == 0)
                compare = HCost.CompareTo(other.HCost);
            return compare;
        }
    }
}