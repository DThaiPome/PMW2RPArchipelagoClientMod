using PMW2RPArchipelagoClientMod.services.game.compat.model;

namespace PMW2RPArchipelagoClientMod.services.game
{
    public interface IPlayerPacmanStateService
    {
        void PushSkipEndJump();
        bool PopSkipEndJump();
        void UpdatePacman(IPacmanRef pacman);
        void UpdateUIVisible(bool visible);

        Action<IPacmanRef> OnUpdatePacman { get; set; }

        bool IsInMoveState { get; }
        bool IsDead { get; }
    }
}
