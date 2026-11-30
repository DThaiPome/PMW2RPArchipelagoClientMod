using Il2Cpp;
using PMW2RPArchipelagoClientMod.services.game.compat.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMW2RPArchipelagoClientMod.Tests.util.game.compat.model
{
    public class MockStageInfo_C : IStageInfo_C
    {
        public const int GOLD_TIME = 100;
        public const int SILVER_TIME = 200;
        public const int BRONZE_TIME = 300;

        private EWorldStage _stage;

        public MockStageInfo_C(EWorldStage stage)
        {
            _stage = stage;
        }

        public int stageId => (int)_stage;

        public int estimateTimeG => GOLD_TIME;

        public EEstimateTime GetMedalKind(double time)
        {
            int timeComp = (int)(time * 100);
            if (timeComp <= GOLD_TIME)
            {
                return EEstimateTime.Gold;
            }
            else if (timeComp <= SILVER_TIME)
            {
                return EEstimateTime.Silver;
            }
            else if (timeComp <= BRONZE_TIME)
            {
                return EEstimateTime.Broze;
            }
            return EEstimateTime.None;
        }
    }
}
