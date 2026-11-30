using Il2Cpp;

namespace PMW2RPArchipelagoClientMod.services.game.compat.model
{
    public class StageInfo_C : IStageInfo_C
    {
        private StageInfo _stageInfo;

        public StageInfo_C(StageInfo stageInfo)
        {
            _stageInfo = stageInfo;
        }

        public int stageId => _stageInfo.stageId;

        public int estimateTimeG => _stageInfo.estimateTimeG;

        public EEstimateTime GetMedalKind(double time)
        {
            return _stageInfo.GetMedalKind(time);
        }
    }
}
