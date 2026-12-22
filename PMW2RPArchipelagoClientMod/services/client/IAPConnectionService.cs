using Archipelago.MultiClient.Net.Models;
using PMW2RPArchipelagoClientMod.models.data;

namespace PMW2RPArchipelagoClientMod.services.client
{
    public interface IAPConnectionService
    {
        void SendLocationChecked(long id);
        void SendLocationsChecked(long[] ids);
        void Goal();
        void OnLateUpdate();
        void SendDeathLink();
        void SendDeathLink(string reason);

        Action OnConnect { get; set; }
        Action<IReadOnlyList<ItemInfo>> InitItems { get; set; }
        Action<IReadOnlyList<long>> InitLocations { get; set; }
        Action<ItemInfo> ItemReceived { get; set; }
        Action<long> LocationCheckedRemotely { get; set; }
        Action DeathLinkReceived { get; set; }

        GoalBossOption? GoalBoss { get; }
        bool? IsLevelRando { get; }
        bool? IsDeathLink { get; }
        int? DeathLinkAmnesty { get; }
    }
}
