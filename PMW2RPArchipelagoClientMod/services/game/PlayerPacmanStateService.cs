using Il2Cpp;
using PMW2RPArchipelagoClientMod.models.data;
using PMW2RPArchipelagoClientMod.services.game.compat;
using PMW2RPArchipelagoClientMod.services.items.item;
using PMW2RPArchipelagoClientMod.services.items.item.items;

namespace PMW2RPArchipelagoClientMod.services.game
{
    public class PlayerPacmanStateService : IPlayerPacmanStateService
    {
        private IUnlocksSource _unlocksSource;
        private ActiveSceneService _activeSceneService;

        private bool _skipEndJump;

        private float _scSwimSDKChargeTimeMin;
        private float _scSwimSDKChargeTimeMax;
        private float _scSwimSDK2SDKTimeMin;
        private float _scSwimSDK2SDKTimeMax;
        private float _scSwimDK2SDKTimeMin;
        private float _scSwimDK2SDKTimeMax;
        private bool _superDKSet;

        private bool _isInMoveState;
        private bool _isUIVisible;

        private bool _isDead;

        public Action<IPacmanRef> OnUpdatePacman { get; set; }

        public PlayerPacmanStateService(IUnlocksSource unlocksSource,
            ActiveSceneService activeSceneService)
        {
            _unlocksSource = unlocksSource;
            _activeSceneService = activeSceneService;

            _skipEndJump = false;
        }

        public void PushSkipEndJump()
        {
            _skipEndJump = true;
        }

        public bool PopSkipEndJump()
        {
            bool skipEndJump = _skipEndJump;
            _skipEndJump = false;
            return skipEndJump;
        }

        public void UpdatePacman(IPacmanRef pacman)
        {
            _updateState(pacman);
            _runPacActions(pacman);
        }

        private void _updateState(IPacmanRef pacman)
        {
            _setSuperDK(pacman);
            _updateMoveState(pacman);
            _updateDeadState(pacman);
        }

        private void _setSuperDK(IPacmanRef pacman)
        {
            _setSuperDKDefaults(pacman);
            if (MovesetItem.GetDolphinKickLevel(_unlocksSource) != ProgressiveDolphinKick.SuperDolphinKick)
            {
                pacman.scSwimSDKChargeTimeMin = -1;
                pacman.scSwimSDKChargeTimeMax = -1;
                pacman.scSwimSDK2SDKTimeMin = -1;
                pacman.scSwimSDK2SDKTimeMax = -1;
                pacman.scSwimDK2SDKTimeMin = -1;
                pacman.scSwimDK2SDKTimeMax = -1;
            }
            else
            {
                pacman.scSwimSDKChargeTimeMin = _scSwimSDKChargeTimeMin;
                pacman.scSwimSDKChargeTimeMax = _scSwimSDKChargeTimeMax;
                pacman.scSwimSDK2SDKTimeMin = _scSwimSDK2SDKTimeMin;
                pacman.scSwimSDK2SDKTimeMax = _scSwimSDK2SDKTimeMax;
                pacman.scSwimDK2SDKTimeMin = _scSwimDK2SDKTimeMin;
                pacman.scSwimDK2SDKTimeMax = _scSwimDK2SDKTimeMax;
            }
        }

        private void _setSuperDKDefaults(IPacmanRef pacman)
        {
            if (_superDKSet)
            {
                return;
            }
            _superDKSet = true;
            _scSwimSDKChargeTimeMin = pacman.scSwimSDKChargeTimeMin;
            _scSwimSDKChargeTimeMax = pacman.scSwimSDKChargeTimeMax;
            _scSwimSDK2SDKTimeMin = pacman.scSwimSDK2SDKTimeMin;
            _scSwimSDK2SDKTimeMax = pacman.scSwimSDK2SDKTimeMax;
            _scSwimDK2SDKTimeMin = pacman.scSwimDK2SDKTimeMin;
            _scSwimDK2SDKTimeMax = pacman.scSwimDK2SDKTimeMax;
        }

        private void _updateMoveState(IPacmanRef pacman)
        {
            _isInMoveState = !pacman.IsState(PlayerPacman.EState.NoMoveMotion);
        }

        private void _updateDeadState(IPacmanRef pacman)
        {
            _isDead = pacman.IsDead();
        }

        public void UpdateUIVisible(bool visible)
        {
            _isUIVisible = visible && _activeSceneService.InNonVillageStage;
        }

        private void _runPacActions(IPacmanRef pacman)
        {
            OnUpdatePacman?.Invoke(pacman);
        }

        public bool IsInMoveState
        {
            get
            {
                return _isInMoveState && _isUIVisible && !PlayerManager.IsDead() && !PlayerManager.IsGoal();
            }
        }

        public bool IsDead => _isDead;
    }
}
