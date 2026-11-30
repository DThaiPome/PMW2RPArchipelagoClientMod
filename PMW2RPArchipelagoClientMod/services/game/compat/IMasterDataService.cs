using PMW2RPArchipelagoClientMod.services.game.compat.model;

namespace PMW2RPArchipelagoClientMod.services.game.compat
{
    public interface IMasterDataService
    {
        public IEnumerable<IStageInfo_C> StageList { get; }
    }
}
