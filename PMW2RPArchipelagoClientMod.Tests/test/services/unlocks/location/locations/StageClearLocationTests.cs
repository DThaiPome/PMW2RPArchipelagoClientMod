using Il2Cpp;
using PMW2RPArchipelagoClientMod.services.items.location.locations;
using Moq;
using PMW2RPArchipelagoClientMod.services.client;
using PMW2RPArchipelagoClientMod.models.data;
using PMW2RPArchipelagoClientMod.services.items.location;

namespace PMW2RPArchipelagoClientMod.Tests.test.services.unlocks.location.locations
{
    public class StageClearLocationTests
    {
        [Theory]
        [InlineData(GoalBossOption.Spooky, EWorldStage.Stage6_4, false)]
        [InlineData(GoalBossOption.TocMan, EWorldStage.Stage6_4, true)]
        [InlineData(GoalBossOption.Spooky, EWorldStage.Stage6_5, true)]
        [InlineData(GoalBossOption.TocMan, EWorldStage.Stage6_5, false)]
        public void OnlyClearGoalStageWhenGoalMatches(GoalBossOption goalBossOption, EWorldStage stage, bool shouldClear)
        {
            StageClearLocation location = new StageClearLocation(stage);

            var locationDispatchMock = new Mock<ILocationsDispatcher>();
            locationDispatchMock.Setup(x => x.GoalBoss).Returns(goalBossOption);
            location.Clear(locationDispatchMock.Object);

            locationDispatchMock.Verify(x => x.ClearLocation(It.Is<StageClearLocation>(location => location.Location == stage)),
                shouldClear ? Times.Once : Times.Never);
        }
    }
}
