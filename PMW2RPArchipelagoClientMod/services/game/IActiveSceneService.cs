using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMW2RPArchipelagoClientMod.services.game
{
    public interface IActiveSceneService
    {
        bool InLoadedSave {  get; }
        bool OnStageSelect { get; }
        bool InNonVillageStage {  get; }
    }
}
