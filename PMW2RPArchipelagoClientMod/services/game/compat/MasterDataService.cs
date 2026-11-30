using Il2Cpp;
using PMW2RPArchipelagoClientMod.services.game.compat.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMW2RPArchipelagoClientMod.services.game.compat
{
    public class MasterDataService : IMasterDataService
    {
        private List<IStageInfo_C> _stageInfoCompat = null;

        public MasterDataService() { }

        public IEnumerable<IStageInfo_C> StageList
        {
            get
            {
                if (_stageInfoCompat == null)
                {
                    return _initStageInfoCompat();
                }
                return _stageInfoCompat;
            }
        }

        private IEnumerable<IStageInfo_C> _initStageInfoCompat()
        {
            var stageList = MasterData.StageList?.m_stageList;
            if (stageList == null)
            {
                return null;
            }
            _stageInfoCompat = new List<IStageInfo_C>();
            foreach (var stageInfo in stageList)
            {
                _stageInfoCompat.Add(new StageInfo_C(stageInfo));
            }
            return _stageInfoCompat;
        }
    }
}
