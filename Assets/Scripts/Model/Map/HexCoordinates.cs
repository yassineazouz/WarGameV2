using System;
using System.Collections.Generic;

namespace Wargame.Model.Map
{
    /// <summary>
    /// Système de coordonnées axiales pour hexagones
    /// </summary>
    public struct HexCoordinates : IEquatable<HexCoordinates>
    {
        public int Q { get; }
        public int R { get; }
        public int S => -Q - R; // Coordonnée cube dérivée

        public HexCoordinates(int q, int r)
        {
            Q = q;
            R = r;
        }

        // Distance entre deux hexagones
        public int Distance(HexCoordinates other)
        {
            return (Math.Abs(Q - other.Q) + 
                    Math.Abs(Q + R - other.Q - other.R) + 
                    Math.Abs(R - other.R)) / 2;
        }

        // Voisins (6 directions)
        public static readonly HexCoordinates[] Directions = 
        {
            new HexCoordinates(1, 0),   // Est
            new HexCoordinates(1, -1),  // Nord-Est
            new HexCoordinates(0, -1),  // Nord-Ouest
            new HexCoordinates(-1, 0),  // Ouest
            new HexCoordinates(-1, 1),  // Sud-Ouest
            new HexCoordinates(0, 1)    // Sud-Est
        };

        public HexCoordinates GetNeighbor(int direction)
        {
            var dir = Directions[direction];
            return new HexCoordinates(Q + dir.Q, R + dir.R);
        }

        public List<HexCoordinates> GetAllNeighbors()
        {
            var neighbors = new List<HexCoordinates>();
            foreach (var dir in Directions)
            {
                neighbors.Add(new HexCoordinates(Q + dir.Q, R + dir.R));
            }
            return neighbors;
        }

        // Opérateurs
        public static HexCoordinates operator +(HexCoordinates a, HexCoordinates b)
            => new HexCoordinates(a.Q + b.Q, a.R + b.R);

        public static HexCoordinates operator -(HexCoordinates a, HexCoordinates b)
            => new HexCoordinates(a.Q - b.Q, a.R - b.R);

        // Equality
        public bool Equals(HexCoordinates other)
            => Q == other.Q && R == other.R;

        public override bool Equals(object obj)
            => obj is HexCoordinates other && Equals(other);

        public override int GetHashCode()
            => HashCode.Combine(Q, R);

        public static bool operator ==(HexCoordinates left, HexCoordinates right)
            => left.Equals(right);

        public static bool operator !=(HexCoordinates left, HexCoordinates right)
            => !left.Equals(right);

        public override string ToString() => $"Hex({Q}, {R})";
    }
}