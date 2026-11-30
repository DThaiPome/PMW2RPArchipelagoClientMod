using Il2Cpp;
using Moq;
using PMW2RPArchipelagoClientMod.services.game;
using PMW2RPArchipelagoClientMod.services.items.item;
using PMW2RPArchipelagoClientMod.services.items.item.items.@base;
using PMW2RPArchipelagoClientMod.services.items.location;
using PMW2RPArchipelagoClientMod.services.items.location.locations.@base;
using PMW2RPArchipelagoClientMod.util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMW2RPArchipelagoClientMod.Tests.util
{
    public class MockUtil
    {
        public static void SetupLocationClearedMock(Mock<ILocationsSource> mockLocationsSource, IUnlockableLocation location, bool setCleared = true, Func<bool>? extraCondition = null)
        {
            SetupLocationClearedMock(mockLocationsSource, location.Id, setCleared, extraCondition);
        }

        public static void SetupLocationClearedMock(Mock<ILocationsSource> mockLocationsSource, EWorldStage stage, bool setCleared = true, Func<bool>? extraCondition = null)
        {
            SetupLocationClearedMock(mockLocationsSource, PMW2RPConstants.StageToRemoteId(stage), setCleared, extraCondition);
        }

        public static void SetupLocationClearedMock(Mock<ILocationsSource> mockLocationsSource, long locationId, bool setCleared = true, Func<bool>? extraCondition = null)
        {
            if (extraCondition == null)
            {
                extraCondition = () => true;
            }

            mockLocationsSource.Setup(x => x.IsCleared(
                It.Is<IUnlockableLocation>(
                    so => extraCondition.Invoke() && so != null && so.Id == locationId))).Returns(setCleared);

            mockLocationsSource.Setup(x => x.IsCleared(
                It.Is<long>(
                    id => extraCondition.Invoke() && id == locationId))).Returns(setCleared);
        }

        public static void SetupUnlockedMock(Mock<IUnlocksSource> unlocksSourceMock, IEnumerable<long> unlockIds, bool setUnlocked = true)
        {
            unlocksSourceMock.Setup(x => x.IsUnlocked(It.Is<IUnlockableItem>(ui => unlockIds.Contains(ui.Id)))).Returns(setUnlocked);
            unlocksSourceMock.Setup(x => x.IsUnlocked(It.Is<long>(id => unlockIds.Contains(id)))).Returns(setUnlocked);
        }

        public static void SetupUnlockedMock(Mock<IUnlocksSource> unlocksSourceMock, long unlockId)
        {
            SetupUnlockedMock(unlocksSourceMock, [unlockId]);
        }
    }
}
