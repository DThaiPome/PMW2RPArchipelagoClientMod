using Il2Cpp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMW2RPArchipelagoClientMod.services.game
{
    public interface IStageSelectCinematicService
    {
        void OnLateUpdate();
        void ProcessStageUnlock(EWorldStage stage);
        bool IsStageUnlockHandled(EWorldStage stage);
        IEnumerable<EWorldStage> FlushUnlocks();
    }
}
