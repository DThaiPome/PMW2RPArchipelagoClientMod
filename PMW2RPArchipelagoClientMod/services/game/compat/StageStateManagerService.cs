using Il2Cpp;

namespace PMW2RPArchipelagoClientMod.services.game.compat
{
    public class StageStateManagerService : IStageStateManagerService
    {
        public int m_lifeDiff
        {
            get
            {
                return StageStateManager.Instance?.m_lifeDiff ?? 0;
            }
            set
            {
                var manager = StageStateManager.Instance;
                if (manager != null)
                {
                    manager.m_lifeDiff = value;
                }
            }
        }
    }
}
