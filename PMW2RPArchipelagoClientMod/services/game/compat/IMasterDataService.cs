using Il2Cpp;
using PMW2RPArchipelagoClientMod.services.game.compat.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMW2RPArchipelagoClientMod.services.game.compat
{
    public interface IMasterDataService
    {
        public IEnumerable<IStageInfo_C> StageList { get; }
    }
}
