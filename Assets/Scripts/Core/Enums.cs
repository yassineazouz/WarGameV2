namespace Wargame.Core
{
    public enum TerrainType
    {
        Plain,      // Plaine
        Forest,     // Forêt
        Mountain,   // Montagne
        Hill,       // Colline
        Fortress,   // Forteresse
        Water       // Eau
    }

    public enum UnitType
    {
        LightInfantry,  // Infanterie légère
        HeavyInfantry,  // Infanterie lourde
        Archer,         // Archer
        Cavalry,        // Cavalerie
        HeavyCavalry    // Cavalerie lourde
    }

    public enum PlayerType
    {
        Human,  // Joueur humain
        AI      // Intelligence artificielle
    }

    public enum AttackType
    {
        Melee,   // Corps à corps
        Ranged   // À distance
    }

    public enum GamePhase
    {
        Setup,      // Configuration
        InProgress, // En cours
        Ended       // Terminé
    }
}
