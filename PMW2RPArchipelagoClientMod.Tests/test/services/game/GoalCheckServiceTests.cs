using Il2Cpp;
using Moq;
using PMW2RPArchipelagoClientMod.models.data;
using PMW2RPArchipelagoClientMod.services.client;
using PMW2RPArchipelagoClientMod.services.game;
using PMW2RPArchipelagoClientMod.services.items.location;
using PMW2RPArchipelagoClientMod.services.items.location.locations.@base;
using PMW2RPArchipelagoClientMod.Tests.util;
using PMW2RPArchipelagoClientMod.util;

namespace PMW2RPArchipelagoClientMod.Tests.test.services.game
{
    public class GoalCheckServiceTests
    {
        Action<IReadOnlyList<long>> _realOnInitLocations;
        private Mock<IAPConnectionService> _mockAPConnectionService;
        private Mock<ILocationsSource> _mockLocationsSource;

        private GoalCheckService _goalCheckService;

        private void _setup()
        {
            _mockAPConnectionService = new Mock<IAPConnectionService>();
            _mockAPConnectionService.SetupSet(x => x.InitLocations = It.IsAny<Action<IReadOnlyList<long>>>())
                .Callback<Action<IReadOnlyList<long>>>(value => _realOnInitLocations = value);
            _mockAPConnectionService.SetupGet(x => x.InitLocations)
                .Returns(_realOnInitLocations);

            _mockLocationsSource = new Mock<ILocationsSource>();
            _goalCheckService = new GoalCheckService(_mockAPConnectionService.Object,
                _mockLocationsSource.Object);
        }

        [Fact]
        public void ListensToLocationRefresh()
        {
            _setup();
            _mockAPConnectionService.VerifySet(x => x.InitLocations = It.IsAny<Action<IReadOnlyList<long>>>(), Times.Once);
        }

        [Theory]
        [InlineData(true, GoalBossOption.Spooky, EWorldStage.Stage6_4)]
        [InlineData(false, GoalBossOption.Spooky, EWorldStage.Stage6_5)]
        [InlineData(false, GoalBossOption.Spooky, EWorldStage.Stage3_4)]
        [InlineData(false, GoalBossOption.TocMan, EWorldStage.Stage6_4)]
        [InlineData(true, GoalBossOption.TocMan, EWorldStage.Stage6_5)]
        [InlineData(false, GoalBossOption.TocMan, EWorldStage.Stage6_3)]
        public void GoalOnCorrectBossCleared(bool shouldGoal, GoalBossOption goalBossOption, EWorldStage stage)
        {
            _setup();

            MockUtil.SetupLocationClearedMock(_mockLocationsSource, stage);
            _mockAPConnectionService.Setup(x => x.GoalBoss).Returns(goalBossOption);

            _goalCheckService.OnLateUpdate();

            _mockAPConnectionService.Verify(x => x.Goal(), shouldGoal ? Times.Once : Times.Never);
        }

        [Theory]
        [InlineData(GoalBossOption.Spooky, 1)]
        [InlineData(GoalBossOption.Spooky, 10)]
        [InlineData(GoalBossOption.Spooky, 100)]
        [InlineData(GoalBossOption.Spooky, 1000)]
        [InlineData(GoalBossOption.TocMan, 1)]
        [InlineData(GoalBossOption.TocMan, 10)]
        [InlineData(GoalBossOption.TocMan, 100)]
        [InlineData(GoalBossOption.TocMan, 1000)]
        public void GoalOnlySendsOncePerInit(GoalBossOption goalBossOption, int testCount)
        {
            _setup();
            MockUtil.SetupLocationClearedMock(_mockLocationsSource,
                goalBossOption == GoalBossOption.Spooky ? EWorldStage.Stage6_4 : EWorldStage.Stage6_5);
            _mockAPConnectionService.Setup(x => x.GoalBoss).Returns(goalBossOption);

            for (int i = 0; i < testCount; i++)
            {
                _goalCheckService.OnLateUpdate();
            }

            _mockAPConnectionService.Verify(x => x.Goal(), Times.Once);
        }

        [Theory]
        [InlineData(GoalBossOption.Spooky)]
        [InlineData(GoalBossOption.TocMan)]
        public void LocationRefreshResendsGoal(GoalBossOption goalBossOption)
        {
            _setup();

            bool goal = true;
            MockUtil.SetupLocationClearedMock(_mockLocationsSource,
                goalBossOption == GoalBossOption.Spooky ? EWorldStage.Stage6_4 : EWorldStage.Stage6_5,
                extraCondition: () => goal);
            _mockAPConnectionService.Setup(x => x.GoalBoss).Returns(goalBossOption);

            _goalCheckService.OnLateUpdate();
            _mockAPConnectionService.Verify(x => x.Goal(), Times.Once);
            _realOnInitLocations?.Invoke(new List<long>());

            _goalCheckService.OnLateUpdate();
            _mockAPConnectionService.Verify(x => x.Goal(), Times.Exactly(2));
            _realOnInitLocations?.Invoke(new List<long>());

            goal = false;
            _goalCheckService.OnLateUpdate();
            _mockAPConnectionService.Verify(x => x.Goal(), Times.Exactly(2));
        }
    }
}
