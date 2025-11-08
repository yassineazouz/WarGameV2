namespace Wargame.Core
{
    public static class GameConstants
    {
        // Vision
        public const int MAX_VISION_RANGE = 5;
        public const int MIN_VISION_RANGE = 1;

        // Combat
        public const float DAMAGE_RANDOMNESS = 0.5f; // 50% de variation
        public const int MIN_DAMAGE = 1;

        // Récupération
        public const float RECOVERY_RATE = 0.1f; // 10% par tour

        // Map
        public const int MIN_MAP_WIDTH = 5;
        public const int MIN_MAP_HEIGHT = 5;
        public const int MAX_MAP_WIDTH = 50;
        public const int MAX_MAP_HEIGHT = 50;

        // Pathfinding
        public const int PATHFINDING_MAX_ITERATIONS = 1000;
    }
}