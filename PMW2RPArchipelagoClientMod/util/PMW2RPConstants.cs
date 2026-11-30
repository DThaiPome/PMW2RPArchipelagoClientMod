using Il2Cpp;

namespace PMW2RPArchipelagoClientMod.util
{
    public class PMW2RPConstants
    {
        private PMW2RPConstants() { }

        /// Only supporting non-DLC stages
        public const EWorldStage STAGE_CAP = EWorldStage.StageSonic_1;

        public static long StageToRemoteId(EWorldStage stage)
        {
            return (long)stage + 1;
        }
    }
}
