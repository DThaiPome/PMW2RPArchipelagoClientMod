using Il2Cpp;
using MelonLoader;

namespace PMW2RPArchipelagoClientMod.services.game
{
    public class StageSelectCinematicService : IStageSelectCinematicService
    {
        private IGameSaveDataService _gameSaveDataService;
        private IActiveSceneService _activeSceneService;

        private object _xUnlocksLock = new();
        private Queue<EWorldStage> _unlocks = new Queue<EWorldStage>();
        private bool _recordNeedsClearing = false;
        private HashSet<EWorldStage> _unlocksRecord = new HashSet<EWorldStage>();

        public StageSelectCinematicService(IGameSaveDataService gameSaveDataService, IActiveSceneService activeSceneService)
        {
            _gameSaveDataService = gameSaveDataService;
            _activeSceneService = activeSceneService;
        }

        public void OnLateUpdate()
        {
            _clearRecordIfNeeded();
        }

        private void _clearRecordIfNeeded()
        {
            var stageSelectManager = StageSelectManager.ThisInstance;
            if (stageSelectManager == null)
            {
                return;
            }

            if (stageSelectManager.m_initOnFadeStep < StageSelectManager.EInitOnFade.End)
            {
                return;
            }

            lock (_xUnlocksLock)
            {
                if (!_recordNeedsClearing)
                {
                    return;
                }
                _recordNeedsClearing = false;
                _unlocksRecord.Clear();
            }
        }

        public void ProcessStageUnlock(EWorldStage stage)
        {
            if (_isStageUnlockHandled(stage))
            {
                return;
            }
            if (stage == EWorldStage.Stage6_4)
            {
                _gameSaveDataService.SetStageFlag(stage, EStageFlag.Unlock);
                return;
            }
            if (_activeSceneService.OnStageSelect || !_queueStageUnlock(stage))
            {
                _gameSaveDataService.SetStageFlag(stage, EStageFlag.Unlock);
            }
        }

        private bool _queueStageUnlock(EWorldStage stage)
        {
            lock (_xUnlocksLock)
            {
                if (_recordNeedsClearing)
                {
                    return false;
                }
                _unlocksRecord.Add(stage);
                _unlocks.Enqueue(stage);
            }
            return true;
        }

        public bool IsStageUnlockHandled(EWorldStage stage)
        {
            return _isStageUnlockHandled(stage);
        }

        private bool _isStageUnlockHandled(EWorldStage stage)
        {
            lock (_xUnlocksLock)
            {
                return _unlocks.Contains(stage) || _gameSaveDataService.GetStageFlag(stage) != EStageFlag.Locked;
            }
        }

        public IEnumerable<EWorldStage> FlushUnlocks()
        {
            List<EWorldStage> stages = new List<EWorldStage>();
            lock (_xUnlocksLock)
            {
                _recordNeedsClearing = true;
                while (_unlocks.Count > 0)
                {
                    stages.Add(_unlocks.Dequeue());
                }
            }
            return stages.AsEnumerable();
        }
    }
}
