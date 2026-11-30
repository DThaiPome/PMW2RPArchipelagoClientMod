using Il2Cpp;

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
