using Il2Cpp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMW2RPArchipelagoClientMod.services.game
{
    public interface IPlayerPacmanStateService
    {
        void PushSkipEndJump();
        bool PopSkipEndJump();
        void SetSuperDK(PlayerPacman __instance);
        void UpdateState(PlayerPacman __instance);
        void UpdateUIVisible(bool visible);
        bool IsInMoveState { get; }
    }
}
