using Il2Cpp;
using Moq;
using PMW2RPArchipelagoClientMod.models.data;
using PMW2RPArchipelagoClientMod.services.client;
using PMW2RPArchipelagoClientMod.services.game;
using PMW2RPArchipelagoClientMod.services.game.compat;
using PMW2RPArchipelagoClientMod.services.game.compat.model;
using PMW2RPArchipelagoClientMod.services.items.item;
using PMW2RPArchipelagoClientMod.services.items.item.consumables.@base;
using PMW2RPArchipelagoClientMod.services.items.item.items;
using PMW2RPArchipelagoClientMod.services.items.item.items.@base;
using PMW2RPArchipelagoClientMod.services.items.location;
using PMW2RPArchipelagoClientMod.services.items.location.locations;
using PMW2RPArchipelagoClientMod.services.items.location.locations.@base;
using PMW2RPArchipelagoClientMod.Tests.util;
using PMW2RPArchipelagoClientMod.Tests.util.game.compat.model;
using PMW2RPArchipelagoClientMod.util;
using System.Collections;

namespace PMW2RPArchipelagoClientMod.Tests.test.services.game
{
    public class LevelUnlockSyncServiceTests
    {
        private Mock<IUnlocksSource> _mockUnlocksSource;
        private Mock<ILocationsSource> _mockLocationsSource;
        private Mock<IGameSaveDataService> _mockGameSaveDataService;
        private Mock<IAPConnectionService> _mockAPConnectionService;
        private Mock<IStageSelectCinematicService> _mockStageSelectCinematicService;
        private Mock<IActiveSceneService> _mockActiveSceneService;
        private Mock<IPlayerPacmanStateService> _mockPlayerPacmanStateService;
        private Mock<IMasterDataService> _mockMasterDataService;

        private TestStageUnlockStore _testStageUnlockStore;
        private ISet<long> _clearedLocationsStore;

        private LevelUnlockSyncService _levelUnlockSyncService;

        public class StageDataExceptTocMan : StageDataEnumerable
        {
            protected override bool StageAllowed(EWorldStage stage)
            {
                return base.StageAllowed(stage) && stage != EWorldStage.Stage6_5;
            }
        }

        private void _setup(bool saveOperationsAllowed = true)
        {
            _mockUnlocksSource = new Mock<IUnlocksSource>();
            _mockUnlocksSource.Setup(x => x.ConsumablesDelegates).Returns(new ConsumableDelegates());
            _mockLocationsSource = new Mock<ILocationsSource>();
            _mockGameSaveDataService = new Mock<IGameSaveDataService>();
            _mockGameSaveDataService.Setup(x => x.SaveOperationsAllowed).Returns(saveOperationsAllowed);
            _mockAPConnectionService = new Mock<IAPConnectionService>();
            _mockStageSelectCinematicService = new Mock<IStageSelectCinematicService>();
            _mockActiveSceneService = new Mock<IActiveSceneService>();
            _mockPlayerPacmanStateService = new Mock<IPlayerPacmanStateService>();
            _mockMasterDataService = new Mock<IMasterDataService>();
            _mockMasterDataService.Setup(x => x.StageList).Returns(MockStageInfo);

            _testStageUnlockStore = new TestStageUnlockStore();
            _mockStageSelectCinematicService.Setup(x => x.IsStageUnlockHandled(It.IsAny<EWorldStage>()))
                .Returns<EWorldStage>(s => _testStageUnlockStore.UnlockedStages.Contains(s));
            _mockStageSelectCinematicService.Setup(x => x.ProcessStageUnlock(It.IsAny<EWorldStage>()))
                .Callback<EWorldStage>(s => _testStageUnlockStore.UnlockedStages.Add(s));
            _mockGameSaveDataService.Setup(x => x.SetStageFlag(It.IsAny<EWorldStage>(), It.Is<EStageFlag>(f => f == EStageFlag.Clear)))
                .Callback<EWorldStage, EStageFlag>((s, _) => _testStageUnlockStore.ClearedStages.Add(s));

            _clearedLocationsStore = new HashSet<long>();
            _mockLocationsSource.Setup(x => x.Clear(It.IsAny<IUnlockableLocation>()))
                .Callback<IUnlockableLocation>(location => _clearedLocationsStore.Add(location.Id));

            _levelUnlockSyncService = new LevelUnlockSyncService(_mockUnlocksSource.Object,
                _mockLocationsSource.Object,
                _mockGameSaveDataService.Object,
                _mockAPConnectionService.Object,
                _mockStageSelectCinematicService.Object,
                _mockActiveSceneService.Object,
                _mockPlayerPacmanStateService.Object,
                _mockMasterDataService.Object);
        }

        /**
         * LOCAL CLEARS!!!!!
         * */

        /** 
         * INDIVIDUAL LEVEL UNLOCKS
         * */

        public class StageDataEnumerable : IEnumerable<object[]>
        {
            public IEnumerator<object[]> GetEnumerator()
            {
                return _enumerator;
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return _enumerator;
            }

            private IEnumerator<object[]> _enumerator
            {
                get
                {
                    return Enum.GetValues<EWorldStage>()
                        .Where(StageAllowed)
                        .Select(StageToParams)
                        .GetEnumerator();
                }
            }

            protected virtual bool StageAllowed(EWorldStage stage)
            {
                return stage >= EWorldStage.Stage1_1 && stage < PMW2RPConstants.STAGE_CAP;
            }

            protected virtual object[] StageToParams(EWorldStage stage)
            {
                return [stage];
            }
        }

        [Theory]
        [ClassData(typeof(StageDataExceptTocMan))]
        public void UnlocksIndividualLevelLocallyFromRemote_NoTocMan(EWorldStage stage)
        {
            _setup();

            MockUtil.SetupUnlockedMock(_mockUnlocksSource, PMW2RPConstants.StageToRemoteId(stage));
            _setupMockGetStageFlag(_mockGameSaveDataService, stage);

            _verifyNoStagesUnlockedOrQueuedLocally();

            _levelUnlockSyncService.OnLateUpdate();

            _verifyExclusiveStageUnlockedOrQueuedLocally(stage);
        }

        public class TocManUnlockData : IEnumerable<object[]>
        {
            public IEnumerator<object[]> GetEnumerator()
            {
                return _enumerator;
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return _enumerator;
            }

            private IEnumerator<object[]> _enumerator
            {
                get
                {
                    List<object[]> paramObjs = new List<object[]>();
                    bool[] values = [false, true];
                    foreach (bool unlocked in values)
                    {
                        foreach (bool levelRandoEnabled in values)
                        {
                            foreach (bool keysUnlocked in values)
                            {
                                foreach (bool spookyClearLocally in values)
                                {
                                    paramObjs.Add([(unlocked || !levelRandoEnabled) && keysUnlocked && spookyClearLocally,
                                        unlocked,
                                        levelRandoEnabled,
                                        keysUnlocked,
                                        spookyClearLocally]);
                                }
                            }
                        }
                    }
                    return paramObjs.GetEnumerator();
                }
            }
        }

        private static IEnumerable<EWorldStage> PastKeyStages
        {
            get
            {
                return [
                    EWorldStage.Stage8_1,
                    EWorldStage.Stage9_1,
                    EWorldStage.Stage10_1,
                    EWorldStage.Stage11_1,
                    EWorldStage.Stage12_1,
                ];
            }
        }

        [Theory]
        [ClassData(typeof(TocManUnlockData))]
        private void TocManUnlocksUnderCorrectConditions(bool expectUnlock,
            bool unlocked, bool levelRandoEnabled, bool keysUnlocked, bool spookyClearLocally)
        {
            EWorldStage stage = EWorldStage.Stage6_5;
            _setup();
            if (unlocked)
            {
                MockUtil.SetupUnlockedMock(_mockUnlocksSource, PMW2RPConstants.StageToRemoteId(stage));
            }
            if (keysUnlocked)
            {
                MockUtil.SetupUnlockedMock(_mockUnlocksSource, PastKeyItem.PAST_KEY_ITEMS.Values.Select(item => item.Id));
                foreach (EWorldStage s in PastKeyStages)
                {
                    _testStageUnlockStore.UnlockedStages.Add(s);
                }
            }
            if (spookyClearLocally)
            {
                _mockGameSaveDataService.Setup(x => x.GetStageFlag(It.Is<EWorldStage>(s => s == EWorldStage.Stage6_4)))
                    .Returns(EStageFlag.Clear);
            }
            _setupMockGetStageFlag(_mockGameSaveDataService, stage);
            _mockAPConnectionService.Setup(x => x.IsLevelRando).Returns(levelRandoEnabled);

            if (keysUnlocked)
            {
                _verifyExclusiveStagesUnlockedOrQueuedLocally(PastKeyStages);
            }
            else
            {
                _verifyNoStagesUnlockedOrQueuedLocally();
            }

            _levelUnlockSyncService.OnLateUpdate();

            if (expectUnlock)
            {
                _verifyExclusiveStagesUnlockedOrQueuedLocally(PastKeyStages.Concat([stage]));
            }
            else
            {
                if (keysUnlocked)
                {
                    _verifyExclusiveStagesUnlockedOrQueuedLocally(PastKeyStages);
                }
                else
                {
                    _verifyNoStagesUnlockedOrQueuedLocally();
                }
            }
        }

        private void _setupMockGetStageFlag(Mock<IGameSaveDataService> mockGameSaveDataService, EWorldStage stage)
        {
            mockGameSaveDataService.Setup(x => x.GetStageFlag(It.Is<EWorldStage>(s => s == stage))).Returns(EStageFlag.Locked);
        }

        private void _verifyExclusiveStageUnlockedOrQueuedLocally(EWorldStage stage)
        {
            _verifyExclusiveStagesUnlockedOrQueuedLocally([stage]);
        }

        private void _verifyStageNotUnlockedOrQueuedLocally(EWorldStage stage)
        {
            _verifyStageQueuedOrUnlockedLocally(false, stage);
        }

        private void _verifyNoStagesUnlockedOrQueuedLocally()
        {
            _verifyExclusiveStagesUnlockedOrQueuedLocally([]);
        }

        private void _verifyExclusiveStagesUnlockedOrQueuedLocally(IEnumerable<EWorldStage> stages)
        {
            foreach (var stage in Enum.GetValues<EWorldStage>())
            {
                if (stage == EWorldStage.PacVillage || stage >= PMW2RPConstants.STAGE_CAP)
                {
                    continue;
                }
                if (stages.Contains(stage))
                {
                    _verifyStageQueuedOrUnlockedLocally(true, stage);
                }
                else
                {
                    _verifyStageQueuedOrUnlockedLocally(false, stage);
                }
            }
        }

        private void _verifyStageQueuedOrUnlockedLocally(bool shouldBeUnlocked, EWorldStage stage)
        {
            if (shouldBeUnlocked)
            {
                Assert.True(_testStageUnlockStore.UnlockedStages.Contains(stage));
            }
            else
            {
                Assert.False(_testStageUnlockStore.UnlockedStages.Contains(stage));
            }
        }

        /**
         * GOLDEN FRUIT/KEY UNLOCKS
         * */

        public abstract class AShotgunData<K, I> : IEnumerable<object[]>
        {
            public IEnumerator<object[]> GetEnumerator()
            {
                return _enumerator;
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return _enumerator;
            }

            private IEnumerator<object[]> _enumerator
            {
                get
                {
                    List<object[]> paramObjs = new List<object[]>();
                    foreach (var pair in KeysToValues)
                    {
                        foreach (var stage in pair.Value)
                        {
                            paramObjs.Add([true, pair.Key, stage]);
                        }
                    }
                    foreach (var key in Keys)
                    {
                        I[] keyValues = KeysToValues[key];
                        foreach (I val in Values)
                        {
                            if (keyValues.Contains(val))
                            {
                                continue;
                            }
                            paramObjs.Add([false, key, val]);
                        }
                    }
                    return paramObjs.GetEnumerator();
                }
            }

            protected abstract Dictionary<K, I[]> KeysToValues { get; }

            protected abstract IEnumerable<K> Keys { get; }

            protected abstract IEnumerable<I> Values { get; }
        }

        public abstract class AStageShotgunData<K> : AShotgunData<K, EWorldStage>
        {
            protected override IEnumerable<EWorldStage> Values => Enum.GetValues<EWorldStage>()
                .Where(stage => stage > EWorldStage.PacVillage && stage < PMW2RPConstants.STAGE_CAP);

            protected override Dictionary<K, EWorldStage[]> KeysToValues => KeysToStages;

            protected abstract Dictionary<K, EWorldStage[]> KeysToStages { get; }
        }

        public class StageShotgunData : AStageShotgunData<EWorldStage>
        {
            protected override Dictionary<EWorldStage, EWorldStage[]> KeysToStages
            {
                get
                {
                    var result = new Dictionary<EWorldStage, EWorldStage[]>();
                    foreach (var stage in Values)
                    {
                        result.Add(stage, [stage]);
                    }
                    return result;
                }
            }

            protected override IEnumerable<EWorldStage> Keys => Values;
        }

        public class GoldenFruitUnlocksData : AStageShotgunData<GoldenFruitKind>
        {
            protected override Dictionary<GoldenFruitKind, EWorldStage[]> KeysToStages
            {
                get
                {
                    return new Dictionary<GoldenFruitKind, EWorldStage[]>()
                    {
                        { GoldenFruitKind.Cherry, [EWorldStage.Stage2_1] },
                        { GoldenFruitKind.Strawberry, [EWorldStage.Stage3_1] },
                        { GoldenFruitKind.Apple, [EWorldStage.Stage4_1] },
                        { GoldenFruitKind.Orange, [EWorldStage.Stage5_1] },
                        { GoldenFruitKind.Melon, [EWorldStage.Stage6_1] }
                    };
                }
            }

            protected override IEnumerable<GoldenFruitKind> Keys => Enum.GetValues<GoldenFruitKind>()
                .Where(fruit => fruit != GoldenFruitKind.MAX);
        }

        public class PastKeyUnlocksData : AStageShotgunData<PastKeyKind>
        {
            protected override Dictionary<PastKeyKind, EWorldStage[]> KeysToStages
            {
                get
                {
                    return new Dictionary<PastKeyKind, EWorldStage[]>()
                    {
                        { PastKeyKind.WindyWoodsKey, [EWorldStage.Stage8_1] },
                        { PastKeyKind.ThunderSnowMountainKey, [EWorldStage.Stage9_1]},
                        { PastKeyKind.FieryCavernsKey, [EWorldStage.Stage10_1] },
                        { PastKeyKind.DimUnderwatersKey, [EWorldStage.Stage11_1] },
                        { PastKeyKind.GhostIslandKey, [EWorldStage.Stage12_1] }
                    };
                }
            }

            protected override IEnumerable<PastKeyKind> Keys => Enum.GetValues<PastKeyKind>()
                .Where(key => key != PastKeyKind.MAX);
        }

        [Theory]
        [ClassData(typeof(GoldenFruitUnlocksData))]
        public void GoldenFruitUnlocksFirstWorldLevel(bool expectUnlock, GoldenFruitKind goldenFruit, EWorldStage stage)
        {
            _testWorldKeyUnlocksScenarios(expectUnlock,
                GoldenFruitItem.GOLDEN_FRUIT_ITEMS[goldenFruit],
                stage);
        }

        [Fact]
        public void AllGoldenFruitsUnlockSpookyWhenLevelRandoOff()
        {
            _setup();
            MockUtil.SetupUnlockedMock(_mockUnlocksSource, _getGoldenFruitUnlockIds(), true);
            _mockAPConnectionService.Setup(x => x.IsLevelRando).Returns(false);

            Assert.False(_testStageUnlockStore.UnlockedStages.Contains(EWorldStage.Stage6_4));

            _levelUnlockSyncService.OnLateUpdate();

            Assert.True(_testStageUnlockStore.UnlockedStages.Contains(EWorldStage.Stage6_4));
        }

        [Theory]
        [ClassData(typeof(PastKeyUnlocksData))]
        public void PastKeyUnlocksFirstWorldLevel(bool expectUnlock, PastKeyKind pastKey, EWorldStage stage)
        {
            _testWorldKeyUnlocksScenarios(expectUnlock,
                PastKeyItem.PAST_KEY_ITEMS[pastKey],
                stage);
        }

        [Theory]
        [InlineData(false, false, false)]
        [InlineData(false, true, false)]
        [InlineData(false, false, true)]
        [InlineData(true, true, true)]
        public void AllPastKeysAndSpookyClearUnlockTocManWhenLevelRandoOff(bool expectUnlock, bool keysUnlocked, bool spookyClear)
        {
            _setup();
            MockUtil.SetupUnlockedMock(_mockUnlocksSource, _getPastKeyUnlockIds(), keysUnlocked);
            _mockGameSaveDataService.Setup(x => x.GetStageFlag(It.Is<EWorldStage>(s => s == EWorldStage.Stage6_4)))
                .Returns(spookyClear ? EStageFlag.Clear : EStageFlag.Unlock);
            _mockAPConnectionService.Setup(x => x.IsLevelRando).Returns(false);

            Assert.False(_testStageUnlockStore.UnlockedStages.Contains(EWorldStage.Stage6_5));

            _levelUnlockSyncService.OnLateUpdate();

            if (expectUnlock)
            {
                Assert.True(_testStageUnlockStore.UnlockedStages.Contains(EWorldStage.Stage6_5));
            }
            else
            {
                Assert.False(_testStageUnlockStore.UnlockedStages.Contains(EWorldStage.Stage6_5));
            }
        }

        private void _testWorldKeyUnlocksScenarios(bool expectUnlock, IUnlockableItem item, EWorldStage stage)
        {
            _testWorldKeyUnlocksFirstWorldLevel(expectUnlock,
                false,
                item,
                stage);
            _testWorldKeyUnlocksFirstWorldLevel(false,
                true,
                item,
                stage);
        }

        private void _testWorldKeyUnlocksFirstWorldLevel(bool expectUnlock, bool levelRandoEnabled, IUnlockableItem item, EWorldStage stage)
        {
            _setup();
            MockUtil.SetupUnlockedMock(_mockUnlocksSource, item.Id);
            _mockAPConnectionService.Setup(x => x.IsLevelRando).Returns(levelRandoEnabled);

            _verifyNoStagesUnlockedOrQueuedLocally();

            _levelUnlockSyncService.OnLateUpdate();

            if (expectUnlock)
            {
                _verifyExclusiveStageUnlockedOrQueuedLocally(stage);
            }
            else
            {
                _verifyStageNotUnlockedOrQueuedLocally(stage);
            }
        }

        /**
         * AREA UNLOCKS
         * */

        public class PastUnlockStageData : StageDataEnumerable
        {
            protected override object[] StageToParams(EWorldStage stage)
            {
                return [stage >= EWorldStage.Stage7_1 && stage != EWorldStage.Stage6_5, stage];
            }
        }

        [Theory]
        [ClassData(typeof(PastUnlockStageData))]
        public void PastUnlocksWhenPastStageUnlocks(bool shouldUnlock, EWorldStage stage)
        {
            _setup();
            _mockGameSaveDataService.Setup(x => x.IsEnterPast()).Returns(false);
            MockUtil.SetupUnlockedMock(_mockUnlocksSource, PMW2RPConstants.StageToRemoteId(stage));

            _levelUnlockSyncService.OnLateUpdate();

            _mockGameSaveDataService.Verify(x => x.SetEnterPast(It.Is<bool>(b => b)), shouldUnlock ? Times.Once : Times.Never);
        }

        private static Dictionary<EUnlockSSKind, EWorldStage[]> AreaToStages = new Dictionary<EUnlockSSKind, EWorldStage[]>()
        {
            { EUnlockSSKind.Area1, [EWorldStage.Stage1_1, EWorldStage.Stage1_2, EWorldStage.Stage1_3, EWorldStage.Stage1_4] },
            { EUnlockSSKind.Area2, [EWorldStage.Stage2_1, EWorldStage.Stage2_2, EWorldStage.Stage2_3, EWorldStage.Stage2_4] },
            { EUnlockSSKind.Area3, [EWorldStage.Stage3_1, EWorldStage.Stage3_2, EWorldStage.Stage3_3, EWorldStage.Stage3_4] },
            { EUnlockSSKind.Area4, [EWorldStage.Stage4_1, EWorldStage.Stage4_2, EWorldStage.Stage4_3, EWorldStage.Stage4_4] },
            { EUnlockSSKind.Area5, [EWorldStage.Stage5_1, EWorldStage.Stage5_2, EWorldStage.Stage5_3, EWorldStage.Stage5_4] },
            { EUnlockSSKind.Area6, [EWorldStage.Stage6_1, EWorldStage.Stage6_2, EWorldStage.Stage6_3] },
            { EUnlockSSKind.DotRail, [EWorldStage.Stage6_4] },
            { EUnlockSSKind.Area7, [EWorldStage.Stage7_1, EWorldStage.Stage7_2] },
            { EUnlockSSKind.Area8, [EWorldStage.Stage8_1, EWorldStage.Stage8_2] },
            { EUnlockSSKind.Area9, [EWorldStage.Stage9_1, EWorldStage.Stage9_2] },
            { EUnlockSSKind.Area10, [EWorldStage.Stage10_1, EWorldStage.Stage10_2] },
            { EUnlockSSKind.Area11, [EWorldStage.Stage11_1, EWorldStage.Stage11_2] },
            { EUnlockSSKind.Area12, [EWorldStage.Stage12_1] },
            { EUnlockSSKind.DotRail_Past, [EWorldStage.Stage12_2] },
            { EUnlockSSKind.Tocman, [EWorldStage.Stage6_5] }
        };

        public class AreaUnlockStageData : AStageShotgunData<EUnlockSSKind>
        {
            protected override Dictionary<EUnlockSSKind, EWorldStage[]> KeysToStages => AreaToStages;

            protected override IEnumerable<EUnlockSSKind> Keys => Enum.GetValues<EUnlockSSKind>();
        }

        [Theory]
        [ClassData(typeof(AreaUnlockStageData))]
        public void AreaUnlocksWhenMatchingStageUnlocks(bool expectUnlock, EUnlockSSKind area, EWorldStage stage)
        {
            _setup();
            _mockGameSaveDataService.Setup(x => x.IsUnlockStageSelect(It.IsAny<EUnlockSSKind>())).Returns(false);
            MockUtil.SetupUnlockedMock(_mockUnlocksSource, PMW2RPConstants.StageToRemoteId(stage));

            _levelUnlockSyncService.OnLateUpdate();

            _mockGameSaveDataService.Verify(x => x.SetUnlockStageSelect(It.Is<EUnlockSSKind>(ss => ss == area), It.Is<bool>(b => b)),
                expectUnlock ? Times.Once : Times.Never);
        }

        /**
         * MAZES
         * */

        public class MazeData : AShotgunData<int, int>
        {
            protected override Dictionary<int, int[]> KeysToValues
            {
                get
                {
                    Dictionary<int, int[]> result = new Dictionary<int, int[]>();
                    for (int i = 0; i < GalaxianCollectedLocation.GALAXIAN_CAP; i++)
                    {
                        result.Add(i, [i]);
                    }
                    return result;
                }
            }

            protected override IEnumerable<int> Keys => Enumerable.Range(0, 15);

            protected override IEnumerable<int> Values => Enumerable.Range(0, 15);
        }

        [Theory]
        [ClassData(typeof(MazeData))]
        public void LocalMazeUnlockClearsMazeLocation(bool expectUnlock, int localMazeClear, int remoteMazeClear)
        {
            _setup();
            var location = GalaxianCollectedLocation.GALAXIAN_LOCATIONS[remoteMazeClear];
            _mockGameSaveDataService.Setup(x => x.CheckMazeUnlock(It.Is<int>(i => i == localMazeClear))).Returns(true);
            MockUtil.SetupLocationClearedMock(_mockLocationsSource, location, setCleared: false);

            Assert.False(_clearedLocationsStore.Contains(location.Id));

            _levelUnlockSyncService.OnLateUpdate();

            if (expectUnlock)
            {
                Assert.True(_clearedLocationsStore.Contains(location.Id));
            }
            else
            {
                Assert.False(_clearedLocationsStore.Contains(location.Id));
            }
        }

        /**
         * MISSIONS
         * */

        public class MissionData : AShotgunData<EMissionKind, EMissionKind>
        {
            protected override Dictionary<EMissionKind, EMissionKind[]> KeysToValues
            {
                get
                {
                    Dictionary<EMissionKind, EMissionKind[]> result = new Dictionary<EMissionKind, EMissionKind[]>();
                    for (EMissionKind i = EMissionKind.Mission1; i < MissionClearLocation.MISSION_CAP; i++)
                    {
                        result.Add(i, [i]);
                    }
                    return result;
                }
            }

            protected override IEnumerable<EMissionKind> Keys => _missionRange;

            protected override IEnumerable<EMissionKind> Values => _missionRange;

            private IEnumerable<EMissionKind> _missionRange => Enumerable.Range((int)EMissionKind.Mission1, (int)MissionClearLocation.MISSION_CAP)
                .Select<int, EMissionKind>(i => (EMissionKind)i);
        }

        [Theory]
        [ClassData(typeof(MissionData))]
        public void LocalMissionClearClearsMissionLocation(bool expectUnlock, EMissionKind localMissionClear, EMissionKind remoteMissionClear)
        {
            _setup();
            var location = MissionClearLocation.MISSION_LOCATIONS[remoteMissionClear];
            _mockGameSaveDataService.Setup(x => x.GetMissionFlag(It.Is<EMissionKind>(i => i == localMissionClear))).Returns(EMissionFlag.Achieved);
            MockUtil.SetupLocationClearedMock(_mockLocationsSource, location, setCleared: false);

            Assert.False(_clearedLocationsStore.Contains(location.Id));

            _levelUnlockSyncService.OnLateUpdate();

            if (expectUnlock)
            {
                Assert.True(_clearedLocationsStore.Contains(location.Id));
            }
            else
            {
                Assert.False(_clearedLocationsStore.Contains(location.Id));
            }
        }

        /**
         * GOLD MEDALS
         * */

        public class GoldMedalShotgunStageData : AStageShotgunData<EWorldStage>
        {
            protected override Dictionary<EWorldStage, EWorldStage[]> KeysToStages
            {
                get
                {
                    Dictionary<EWorldStage, EWorldStage[]> result = new Dictionary<EWorldStage, EWorldStage[]>();
                    foreach (var stage in Enum.GetValues<EWorldStage>())
                    {
                        if (stage <= EWorldStage.PacVillage || stage >= PMW2RPConstants.STAGE_CAP)
                        {
                            continue;
                        }
                        if (stage == EWorldStage.Stage5_3)
                        {
                            result.Add(stage, []);
                            continue;
                        }
                        result.Add(stage, [stage]);
                    }
                    return result;
                }
            }

            protected override IEnumerable<EWorldStage> Keys => base.Values;
        }

        public class GoldMedalFlatStageData : IEnumerable<object[]>
        {
            public enum TTScenario
            {
                Zero = 0,
                UnderGold,
                TieGold,
                OverGold
            }

            public IEnumerator<object[]> GetEnumerator()
            {
                return _enumerator;
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return _enumerator;
            }

            private IEnumerator<object[]> _enumerator
            {
                get
                {
                    List<object[]> paramObjs = new List<object[]>();
                    foreach (var stage in Enum.GetValues<EWorldStage>())
                    {
                        if (stage <= EWorldStage.PacVillage || stage >= PMW2RPConstants.STAGE_CAP)
                        {
                            continue;
                        }
                        foreach (var scenario in Enum.GetValues<TTScenario>())
                        {
                            paramObjs.Add([stage != EWorldStage.Stage5_3 && scenario == TTScenario.UnderGold, stage, scenario]);
                        }
                    }
                    return paramObjs.GetEnumerator();
                }
            }
        }


        [Theory]
        [ClassData(typeof(GoldMedalShotgunStageData))]
        public void LocalGoldMedalClearsCorrectLocation(bool expectUnlock, EWorldStage localStage, EWorldStage remoteStage)
        {
            _setup();
            var location = GoldMedalClearLocation.GOLD_MEDAL_LOCATIONS[remoteStage];
            _mockGameSaveDataService.Setup(x => x.GetStageTime(It.Is<EWorldStage>(s => s == localStage)))
                .Returns(expectUnlock ? 0.01 : MockStageInfo_C.BRONZE_TIME);
            _mockGameSaveDataService.Setup(x => x.GetStageTime(It.Is<EWorldStage>(s => s != localStage)))
                .Returns(MockStageInfo_C.BRONZE_TIME);
            MockUtil.SetupLocationClearedMock(_mockLocationsSource, location, setCleared: false);

            Assert.False(_clearedLocationsStore.Contains(location.Id));

            _levelUnlockSyncService.OnLateUpdate();

            if (expectUnlock)
            {
                Assert.True(_clearedLocationsStore.Contains(location.Id));
            }
            else
            {
                Assert.False(_clearedLocationsStore.Contains(location.Id));
            }
        }

        [Theory]
        [ClassData(typeof(GoldMedalFlatStageData))]
        public void LocalGoldMedalClearCheckCorrect(bool expectUnlock, EWorldStage stage, GoldMedalFlatStageData.TTScenario scenario)
        {
            _setup();
            var location = GoldMedalClearLocation.GOLD_MEDAL_LOCATIONS[stage];
            _mockGameSaveDataService.Setup(x => x.GetStageTime(It.Is<EWorldStage>(s => s == stage)))
                .Returns(scenario switch
                {
                    GoldMedalFlatStageData.TTScenario.Zero => 0,
                    GoldMedalFlatStageData.TTScenario.UnderGold => MockStageInfo_C.GOLD_TIME - 1,
                    GoldMedalFlatStageData.TTScenario.TieGold => MockStageInfo_C.GOLD_TIME,
                    GoldMedalFlatStageData.TTScenario.OverGold => MockStageInfo_C.GOLD_TIME + 1,
                } / 100.0);
            MockUtil.SetupLocationClearedMock(_mockLocationsSource, location, setCleared: false);

            Assert.False(_clearedLocationsStore.Contains(location.Id));

            _levelUnlockSyncService.OnLateUpdate();

            if (expectUnlock)
            {
                Assert.True(_clearedLocationsStore.Contains(location.Id));
            }
            else
            {
                Assert.False(_clearedLocationsStore.Contains(location.Id));
            }
        }

        private static IEnumerable<IStageInfo_C> MockStageInfo => Enum.GetValues<EWorldStage>()
            .Where(stage => stage > EWorldStage.PacVillage && stage < PMW2RPConstants.STAGE_CAP)
            .Select<EWorldStage, IStageInfo_C>(stage =>
            {
                return new MockStageInfo_C(stage);
            });

        /**
         * LOCAL STAGE CLEAR
         * */

        [Theory]
        [ClassData(typeof(StageShotgunData))]
        public void LocalStageClearClearsCorrectLocation(bool expectUnlock, EWorldStage localStage, EWorldStage remoteStage)
        {
            _setup();
            var location = StageClearLocation.STAGE_CLEAR_LOCATIONS[localStage];
            _mockGameSaveDataService.Setup(x => x.GetStageFlag(It.Is<EWorldStage>(s => s == localStage)))
                .Returns(expectUnlock ? EStageFlag.Clear : EStageFlag.Played);
            MockUtil.SetupLocationClearedMock(_mockLocationsSource, location, setCleared: false);

            Assert.False(_clearedLocationsStore.Contains(location.Id));

            _levelUnlockSyncService.OnLateUpdate();

            if (expectUnlock)
            {
                Assert.True(_clearedLocationsStore.Contains(location.Id));
            }
            else
            {
                Assert.False(_clearedLocationsStore.Contains(location.Id));
            }
        }

        /**
         * REMOTE CLEARS
         * */

        /**
         * REMOTE STAGE CLEARS
         * */

        [Theory]
        [ClassData(typeof(StageShotgunData))]
        public void RemoteStageClearClearsLocallyUnlockedStage(bool expectUnlock, EWorldStage remotelyClearedStage, EWorldStage localStage)
        {
            // Stage is not locked - should start at whatever flag, then cleared afterwards
            _tryClearStageLocallyFromRemoteClear(expectUnlock, remotelyClearedStage, localStage, EStageFlag.Unlock);
            _tryClearStageLocallyFromRemoteClear(expectUnlock, remotelyClearedStage, localStage, EStageFlag.Played);

            // Stage is locked - should start at locked, then stay locked
            _tryClearStageLocallyFromRemoteClear(false, remotelyClearedStage, localStage, EStageFlag.Locked);
        }

        private void _tryClearStageLocallyFromRemoteClear(bool expectUnlock, EWorldStage remotelyClearedStage, EWorldStage localStageToClear, EStageFlag initialLocalFlag)
        {
            _tryClearStageLocallyFromRemoteClearExceptSpookyWithoutGoldenFruits(expectUnlock && remotelyClearedStage != EWorldStage.Stage6_4,
                remotelyClearedStage, localStageToClear, initialLocalFlag,
                false);
            _tryClearStageLocallyFromRemoteClearExceptSpookyWithoutGoldenFruits(expectUnlock,
                remotelyClearedStage, localStageToClear, initialLocalFlag,
                true);
        }

        private void _tryClearStageLocallyFromRemoteClearExceptSpookyWithoutGoldenFruits(bool expectUnlock, EWorldStage remotelyClearedStage, EWorldStage localStageToClear, EStageFlag initialLocalFlag, bool goldenFruitsUnlocked)
        {
            _setup();
            _mockGameSaveDataService.Setup(x => x.GetStageFlag(It.Is<EWorldStage>(s => s == localStageToClear)))
                .Returns(initialLocalFlag);
            var location = StageClearLocation.STAGE_CLEAR_LOCATIONS[remotelyClearedStage];
            MockUtil.SetupLocationClearedMock(_mockLocationsSource, location);
            MockUtil.SetupUnlockedMock(_mockUnlocksSource, _getGoldenFruitUnlockIds(), goldenFruitsUnlocked);

            Assert.False(_testStageUnlockStore.ClearedStages.Contains(localStageToClear));

            _levelUnlockSyncService.OnLateUpdate();

            if (expectUnlock)
            {
                Assert.True(_testStageUnlockStore.ClearedStages.Contains(localStageToClear));
            }
            else
            {
                Assert.False(_testStageUnlockStore.ClearedStages.Contains(localStageToClear));
            }
        }

        /**
         * REMOTE GALAXIAN COLLECTS
         * */

        [Theory]
        [ClassData(typeof(MazeData))]
        public void RemoteMazeCollectClearsMazeUnlockLocally(bool expectUnlock, int remotelyClearedMaze, int localMazeToClear)
        {
            _setup();
            _mockGameSaveDataService.Setup(x => x.CheckMazeUnlock(It.Is<int>(maze => maze == localMazeToClear)))
                .Returns(false);
            var location = GalaxianCollectedLocation.GALAXIAN_LOCATIONS[remotelyClearedMaze];
            MockUtil.SetupLocationClearedMock(_mockLocationsSource, location);

            _levelUnlockSyncService.OnLateUpdate();

            _mockGameSaveDataService.Verify(x => x.UnlockMaze(It.Is<int>(maze => maze == localMazeToClear)), expectUnlock ? Times.Once : Times.Never);
        }

        /**
         * REMOTE MISSION CLEARS
         * */

        [Theory]
        [ClassData(typeof(MissionData))]
        public void RemoteMissionClearClearsMissionLocally(bool expectUnlock, EMissionKind remotelyClearedMission, EMissionKind localMissionToClear)
        {
            _setup();
            _mockGameSaveDataService.Setup(x => x.GetMissionFlag(It.Is<EMissionKind>(mission => mission == localMissionToClear)))
                .Returns(EMissionFlag.None);
            var location = MissionClearLocation.MISSION_LOCATIONS[remotelyClearedMission];
            MockUtil.SetupLocationClearedMock(_mockLocationsSource, location);

            _levelUnlockSyncService.OnLateUpdate();

            _mockGameSaveDataService.Verify(x => x.SetMissionFlag(
                It.Is<EMissionKind>(mission => mission == localMissionToClear), It.Is<EMissionFlag>(flag => flag == EMissionFlag.Achieved)),
                expectUnlock ? Times.Once : Times.Never);
        }

        /**
         * REMOTE GOLD MEDAL CLEARS
         * */

        [Theory]
        [ClassData(typeof(GoldMedalShotgunStageData))]
        public void RemoteGoldMedalClearClearsGoldMedalLocally(bool expectUnlock, EWorldStage remotelyClearedGoldMedal, EWorldStage localGoldMedalToClear)
        {
            _tryRemoteClearGoldMedalLocally(expectUnlock, remotelyClearedGoldMedal, localGoldMedalToClear, true);
            _tryRemoteClearGoldMedalLocally(false, remotelyClearedGoldMedal, localGoldMedalToClear, false);
        }

        private void _tryRemoteClearGoldMedalLocally(bool expectUnlock, EWorldStage remotelyClearedGoldMedal, EWorldStage localGoldMedalToClear, bool stageClearedLocally)
        {
            _setup();
            _mockGameSaveDataService.Setup(x => x.GetStageTime(It.Is<EWorldStage>(s => s == localGoldMedalToClear)))
                .Returns(MockStageInfo_C.BRONZE_TIME);
            _mockGameSaveDataService.Setup(x => x.GetStageFlag(It.Is<EWorldStage>(s => s == localGoldMedalToClear)))
                .Returns(stageClearedLocally ? EStageFlag.Clear : EStageFlag.Unlock);
            var location = GoldMedalClearLocation.GOLD_MEDAL_LOCATIONS[remotelyClearedGoldMedal];
            MockUtil.SetupLocationClearedMock(_mockLocationsSource, location);

            _levelUnlockSyncService.OnLateUpdate();

            _mockGameSaveDataService.Verify(x => x.SetStageTime(
                It.Is<EWorldStage>(s => s == localGoldMedalToClear), It.Is<double>(d => d == (MockStageInfo_C.GOLD_TIME - 1) / 100.0)),
                expectUnlock ? Times.Once : Times.Never);
        }

        private static IEnumerable<long> _getGoldenFruitUnlockIds()
        {
            return Enum.GetValues<GoldenFruitKind>()
                .Where(fruit => fruit < GoldenFruitKind.MAX)
                .Select(fruit => GoldenFruitItem.GOLDEN_FRUIT_ITEMS[fruit].Id);
        }

        private static IEnumerable<long> _getPastKeyUnlockIds()
        {
            return Enum.GetValues<PastKeyKind>()
                .Where(key => key < PastKeyKind.MAX)
                .Select(key => PastKeyItem.PAST_KEY_ITEMS[key].Id);
        }
    }
}
