using Il2Cpp;
using Il2CppSystem.Linq;
using Il2CppSystem.Runtime.InteropServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
