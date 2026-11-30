using PMW2RPArchipelagoClientMod.models.data;
using PMW2RPArchipelagoClientMod.services.items.location.locations.@base;

namespace PMW2RPArchipelagoClientMod.services.items.location
{
    public interface ILocationsDispatcher
    {
        void ClearLocation(IUnlockableLocation location);
        GoalBossOption? GoalBoss { get; }
    }
}
