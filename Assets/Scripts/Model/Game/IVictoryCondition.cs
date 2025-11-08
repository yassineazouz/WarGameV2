namespace Wargame.Model.Game
{
    /// <summary>
    /// Interface pour les conditions de victoire
    /// </summary>
    public interface IVictoryCondition
    {
        /// <summary>
        /// Vérifie si le joueur a rempli les conditions de victoire
        /// </summary>
        bool CheckVictory(GameState gameState, Model.Players.Player player);

        /// <summary>
        /// Retourne la description de la condition de victoire
        /// </summary>
        string GetDescription();

        /// <summary>
        /// Retourne le type de condition de victoire
        /// </summary>
        VictoryType GetVictoryType();
    }

    /// <summary>
    /// Types de conditions de victoire
    /// </summary>
    public enum VictoryType
    {
        Elimination,    // Éliminer tous les ennemis
        Survival,       // Survivre X tours
        Domination,     // Contrôler X% de la carte
        Objective       // Atteindre un objectif spécifique
    }
}