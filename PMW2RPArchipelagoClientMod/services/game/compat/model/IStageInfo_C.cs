using Il2Cpp;

namespace PMW2RPArchipelagoClientMod.services.game.compat.model
{
    public interface IStageInfo_C
    {
        int stageId { get; }
        int estimateTimeG { get; }

        EEstimateTime GetMedalKind(double time);
    }
}
