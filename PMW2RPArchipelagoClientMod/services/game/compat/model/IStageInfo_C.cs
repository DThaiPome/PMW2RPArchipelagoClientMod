using Il2Cpp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMW2RPArchipelagoClientMod.services.game.compat.model
{
    public interface IStageInfo_C
    {
        int stageId { get; }
        int estimateTimeG { get; }

        EEstimateTime GetMedalKind(double time);
    }
}
