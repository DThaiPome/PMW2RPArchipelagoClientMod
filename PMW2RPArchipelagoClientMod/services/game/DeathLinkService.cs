using PMW2RPArchipelagoClientMod.services.client;
using PMW2RPArchipelagoClientMod.services.game.compat;
using PMW2RPArchipelagoClientMod.services.game.compat.model;
using PMW2RPArchipelagoClientMod.services.util;

namespace PMW2RPArchipelagoClientMod.services.game
{
    public class DeathLinkService : IDeathLinkService
    {
        private IAPConnectionService _apConnectionService;
        private IPlayerPacmanStateService _playerPacmanStateService;
        private IStageStateManagerService _stageStateManagerService;

        private bool _deathQueued = false;
        private bool _runningReceivedDeath = false;
        private IWatcher<bool> _isDeadWatcher;

        private int _deathCount = 0;

        public DeathLinkService(IAPConnectionService apConnectionService,
            IPlayerPacmanStateService playerPacmanStateService,
            IStageStateManagerService stageStateManagerService)
        {
            _apConnectionService = apConnectionService;
            _playerPacmanStateService = playerPacmanStateService;
            _stageStateManagerService = stageStateManagerService;

            _apConnectionService.DeathLinkReceived += _onReceiveDeathLink;
            _playerPacmanStateService.OnUpdatePacman += _onUpdatePacman;

            _isDeadWatcher = new Watcher<bool>(() => _playerPacmanStateService.IsDead);
            _isDeadWatcher.OnValueChanged += _onDeadStateChanged;
        }

        private void _onUpdatePacman(IPacmanRef pacman)
        {
            if (_deathQueued)
            {
                _flushQueuedDeath(pacman);
            }
            else
            {
                _isDeadWatcher.Update();
            }
        }
        
        private void _flushQueuedDeath(IPacmanRef pacman)
        {
            if (!_playerPacmanStateService.IsInMoveState)
            {
                return;
            }
            if (!pacman.IsDead())
            {
                _runningReceivedDeath = true;
                pacman.Kill();
                _stageStateManagerService.m_lifeDiff++;
            }
            _deathQueued = false;
        }

        private void _onReceiveDeathLink()
        {
            if (!(_apConnectionService.IsDeathLink ?? false))
            {
                return;
            }
            _deathQueued = true;
        }

        private void _onDeadStateChanged(bool isDead)
        {
            if (!(_apConnectionService.IsDeathLink ?? false))
            {
                return;
            }

            if (!isDead)
            {
                _runningReceivedDeath = false;
                return;
            }
            
            if (_runningReceivedDeath)
            {
                return;
            }

            if (++_deathCount >= (_apConnectionService.DeathLinkAmnesty ?? 0))
            {
                _deathCount = 0;
                _apConnectionService.SendDeathLink();
            }
        }
    }
}
