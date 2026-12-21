using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using Archipelago.MultiClient.Net.Models;

namespace PMW2RPArchipelagoClientMod.services.client
{
    public interface IAPSessionService
    {
        DeathLinkService DeathLinkService { get; }
        bool IsDeathLinkEnabled { get; set; }

        Action OnAboutToConnect { get; set; }
        Action<IConnectionSuccessResponse> OnConnectionSuccessful { get; set; }
        Action<ItemInfo> OnItemReceived { get; set; }
        Action<long> OnLocationClearedRemotely { get; set; }

        void OnLateUpdate();
        void ClearLocations(long[] locationIds);
        void SetGoalAchieved();

        public interface IConnectionSuccessResponse
        {
            string SlotName { get; }
            Uri ConnectionUri { get; }
            Dictionary<string, object> SlotData { get; }
            IReadOnlyList<long> LocationsCleared { get; }
        }
    }
}
