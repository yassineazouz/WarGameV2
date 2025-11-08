using Wargame.Core;

namespace Wargame.Model.Players
{
    /// <summary>
    /// Représente un joueur humain
    /// </summary>
    public class HumanPlayer : Player
    {
        public HumanPlayer(string name) : base(name)
        {
            PlayerType = PlayerType.Human;
        }

        public override void StartTurn()
        {
            base.StartTurn();
            // Logique spécifique au joueur humain si nécessaire
        }

        public override void EndTurn()
        {
            base.EndTurn();
            // Logique de fin de tour pour humain
        }
    }
}