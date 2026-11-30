using Il2Cpp;

namespace PMW2RPArchipelagoClientMod.Tests.util
{
    public class TestStageUnlockStore
    {
        private HashSet<EWorldStage> _unlocked = new HashSet<EWorldStage>();
        private HashSet<EWorldStage> _cleared = new HashSet<EWorldStage>();

        public ISet<EWorldStage> UnlockedStages => _unlocked;
        public ISet<EWorldStage> ClearedStages => _cleared;
    }
}
