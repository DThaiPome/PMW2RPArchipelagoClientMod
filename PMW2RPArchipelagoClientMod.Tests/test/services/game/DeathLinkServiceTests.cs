using Moq;
using PMW2RPArchipelagoClientMod.services.client;
using PMW2RPArchipelagoClientMod.services.game;
using PMW2RPArchipelagoClientMod.services.game.compat;
using PMW2RPArchipelagoClientMod.services.game.compat.model;

namespace PMW2RPArchipelagoClientMod.Tests.test.services.game
{
    public class DeathLinkServiceTests
    {
        private Mock<IAPConnectionService> _mockAPConnectionService;
        private Mock<IPlayerPacmanStateService> _mockPlayerPacmanStateService;
        private Mock<IStageStateManagerService> _mockStageStateManagerService;

        private Mock<IPacmanRef> _mockPacmanRef;
        private Action<IPacmanRef> _mockPacmanUpdateAction;
        private Action _mockReceiveDeathLinkAction;

        private bool _mockDeathLinkEnabled;
        private int _mockAmnestyCount;
        private bool _mockIsDead;
        private bool _mockIsInMoveState;

        private int _testLifeDiff;

        private void _setup()
        {
            _mockAPConnectionService = new Mock<IAPConnectionService>();
            _mockAPConnectionService.SetupGet(x => x.IsDeathLink).Returns(() => _mockDeathLinkEnabled);
            _mockDeathLinkEnabled = true;
            _mockAPConnectionService.SetupGet(x => x.DeathLinkAmnesty).Returns(() => _mockAmnestyCount);
            _mockAmnestyCount = 0;
            _mockAPConnectionService.SetupGet(x => x.DeathLinkReceived).Returns(() => _mockReceiveDeathLinkAction);
            _mockAPConnectionService.SetupSet(x => x.DeathLinkReceived = It.IsAny<Action>())
                .Callback<Action>(value => _mockReceiveDeathLinkAction = value);

            _mockPlayerPacmanStateService = new Mock<IPlayerPacmanStateService>();
            _mockPlayerPacmanStateService.SetupGet(x => x.IsDead).Returns(() => _mockIsDead);
            _mockPlayerPacmanStateService.SetupGet(x => x.OnUpdatePacman).Returns(() => _mockPacmanUpdateAction);
            _mockPlayerPacmanStateService.SetupSet(x => x.OnUpdatePacman = It.IsAny<Action<IPacmanRef>>())
                .Callback<Action<IPacmanRef>>(value => _mockPacmanUpdateAction = value);
            _mockIsDead = false;
            _mockPlayerPacmanStateService.SetupGet(x => x.IsInMoveState).Returns(() => _mockIsInMoveState);
            _mockIsInMoveState = true;

            _mockStageStateManagerService = new Mock<IStageStateManagerService>();
            _mockStageStateManagerService.SetupGet(x => x.m_lifeDiff).Returns(() => _testLifeDiff);
            _mockStageStateManagerService.SetupSet(x => x.m_lifeDiff = It.IsAny<int>())
                .Callback<int>(value => _testLifeDiff = value);
            _testLifeDiff = 0;

            _mockPacmanRef = new Mock<IPacmanRef>();
            _mockPacmanRef.Setup(x => x.IsDead()).Returns(() => _mockIsDead);

            new DeathLinkService(_mockAPConnectionService.Object,
                _mockPlayerPacmanStateService.Object,
                _mockStageStateManagerService.Object);
        }

        /// SENDING DEATH LINKS STANDALONE

        [Fact]
        public void SendDLOnDeath()
        {
            _setup();

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Never);

            _mockIsDead = true;

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Once);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(5)]
        public void SendDLOnDeathWithAmnesty(int amnestyCount)
        {
            _setup();
            _mockAmnestyCount = amnestyCount;

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Never);

            int count = 0;
            do
            {
                _mockIsDead = false;
                _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);
                _mockIsDead = true;
                _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);
            }
            while (++count < amnestyCount);

            _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Once);
        }

        [Fact]
        public void OnlySendDLOncePerTrigger()
        {
            _setup();

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Never);

            _mockIsDead = true;

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Once);

            _mockIsDead = false;

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Once);
        }

        [Theory]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(5)]
        [InlineData(100)]
        public void SendDLOnFurtherDeaths(int deaths)
        {
            _setup();

            for (int i = 0; i < deaths; i++)
            {
                _mockIsDead = false;

                _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

                _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Exactly(i));

                _mockIsDead = true;

                _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

                _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Exactly(i + 1));
            }
        }

        [Theory]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(5)]
        [InlineData(100)]
        public void HoldDLWhileStillDead(int ticks)
        {
            _setup();

            _mockIsDead = false;

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Never);
            
            _mockIsDead = true;
            for (int i = 0; i < ticks; i++)
            {
                _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

                _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Once);
            }
        }

        [Theory]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(5)]
        [InlineData(100)]
        public void RepeatDLOnFurtherDeathsWithAmnesty(int amnestyCount)
        {
            _setup();
            _mockAmnestyCount = amnestyCount;

            for (int i = 0; i < amnestyCount * 5; i++)
            {
                var expectedCount = (int)(i / amnestyCount);
                var nextExpectedCount = (int)((i + 1) / amnestyCount);

                _mockIsDead = false;

                _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

                _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Exactly(expectedCount));

                _mockIsDead = true;

                _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

                _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Exactly(nextExpectedCount));
            }
        }

        [Fact]
        public void NoDLWhenDLDisabled()
        {
            _setup();
            _mockDeathLinkEnabled = false;

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Never);

            _mockIsDead = true;

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Never);
        }

        /// RECEIVING DEATH LINKS

        [Fact]
        public void KillOnReceivedDeathLink()
        {
            _setup();

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);

            _mockReceiveDeathLinkAction.Invoke();

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockPacmanRef.Verify(x => x.Kill(), Times.Once);
        }

        [Fact]
        public void DoNotKillOnDLOutOfMoveState()
        {
            _setup();
            _mockIsInMoveState = false;

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);

            _mockReceiveDeathLinkAction.Invoke();

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);
        }

        [Fact]
        public void DoNotKillOnDLWhenPacAlreadyDead()
        {
            _setup();
            _mockIsDead = true;

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);

            _mockReceiveDeathLinkAction.Invoke();

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);
        }

        [Fact]
        public void KillOnceOnOverlappingDLReceives()
        {
            _setup();

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);

            _mockReceiveDeathLinkAction.Invoke();
            _mockReceiveDeathLinkAction.Invoke();
            _mockReceiveDeathLinkAction.Invoke();
            _mockReceiveDeathLinkAction.Invoke();
            _mockReceiveDeathLinkAction.Invoke();
            _mockReceiveDeathLinkAction.Invoke();
            _mockReceiveDeathLinkAction.Invoke();

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockPacmanRef.Verify(x => x.Kill(), Times.Once);
        }

        [Fact]
        public void AvoidDuplicateDLDeaths()
        {
            _setup();

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);

            _mockReceiveDeathLinkAction.Invoke();

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockPacmanRef.Verify(x => x.Kill(), Times.Once);

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockPacmanRef.Verify(x => x.Kill(), Times.Once);

            _mockIsDead = true;
            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);
            _mockIsDead = false;
            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockPacmanRef.Verify(x => x.Kill(), Times.Once);
        }

        [Fact]
        public void HoldDLKillUntilControlReturned()
        {
            _setup();
            _mockIsInMoveState = false;

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);

            _mockReceiveDeathLinkAction.Invoke();

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);

            _mockIsInMoveState = true;

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockPacmanRef.Verify(x => x.Kill(), Times.Once);
        }

        [Fact]
        public void DoNotHoldDLKillUntilPacManAlive()
        {
            _setup();
            _mockIsDead = true;

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);

            _mockReceiveDeathLinkAction.Invoke();

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);

            _mockIsDead = false;

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockPacmanRef.Verify(x => x.Kill(), Times.Never);
        }

        [Fact]
        public void DLDeathPadsLives()
        {
            _setup();

            Assert.Equal(0, _testLifeDiff);

            _mockReceiveDeathLinkAction.Invoke();

            Assert.Equal(0, _testLifeDiff);

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            Assert.Equal(1, _testLifeDiff);

            _mockReceiveDeathLinkAction.Invoke();

            Assert.Equal(1, _testLifeDiff);

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            Assert.Equal(2, _testLifeDiff);
        }

        /// INTERSECTION CASES

        [Fact]
        public void DoNotSendDeathLinkDuringReceivedDeath()
        {
            _setup();
            _mockIsDead = false;

            _mockReceiveDeathLinkAction.Invoke();
            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockIsDead = true;

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Never);

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Never);
        }

        [Fact]
        public void SendDeathLinkAfterReceivedDeath()
        {
            _setup();
            _mockIsDead = false;

            _mockReceiveDeathLinkAction.Invoke();
            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockIsDead = true;

            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Never);

            _mockIsDead = false;
            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);
            _mockIsDead = true;
            _mockPacmanUpdateAction.Invoke(_mockPacmanRef.Object);

            _mockAPConnectionService.Verify(x => x.SendDeathLink(), Times.Once);
        }
    }
}
