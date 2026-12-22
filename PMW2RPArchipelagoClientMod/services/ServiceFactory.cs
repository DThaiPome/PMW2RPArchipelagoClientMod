using MelonLoader;
using PMW2RPArchipelagoClientMod.services.client;
using PMW2RPArchipelagoClientMod.services.game;
using PMW2RPArchipelagoClientMod.services.game.compat;
using PMW2RPArchipelagoClientMod.services.items.item;
using PMW2RPArchipelagoClientMod.services.items.location;
using PMW2RPArchipelagoClientMod.services.traps;
using PMW2RPArchipelagoClientMod.services.unlocks.item;
using PMW2RPArchipelagoClientMod.services.unlocks.registry;
using PMW2RPArchipelagoClientMod.services.util;

namespace PMW2RPArchipelagoClientMod.services
{
    public class ServiceFactory
    {
        private static MelonMod _melonMod = null;
        private static IPlayerPacmanStateService _playerPacmanStateService = null;
        private static LevelUnlockSyncService _levelUnlockSyncService = null;
        private static ActiveSceneService _activeSceneService = null;
        private static IGameSaveDataService _gameSaveDataService = null;
        private static IAPConnectionService _apConnectionService = null;
        private static IAPSessionService _apSessionService = null;
        private static StageDataPatchService _stageDataPatchService = null;
        private static StageSelectCinematicService _stageSelectCinematicService = null;
        private static VoiceLineTrapService _voiceLineTrapService = null;
        private static StageSelectUIService _stageSelectUIService = null;
        private static GoalCheckVisibilityService _goalCheckVisibilityService = null;
        private static IIdMapperService _idMapperService = null;
        private static IUnlocksService _unlocksSource = null;
        private static IUnlocksService _debugUnlocksSource = null;
        private static IUnlocksSource _comboUnlocksSource = null;
        private static ILocationsService _locationsService = null;
        private static IReflectionService _reflectionService = null;
        private static GoalCheckService _goalCheckService = null;
        private static IMasterDataService _masterDataService = null;
        private static IDeathLinkService _deathLinkService = null;
        private static IStageStateManagerService _stageStateManagerService = null;

        public static void Init(MelonMod melonMod)
        {
            if (melonMod == null)
            {
                throw new ArgumentNullException("MELON MOD NULL");
            }
            _melonMod = melonMod;
        }

        private static void _assertInit()
        {
            if (_melonMod == null)
            {
                throw new InvalidDataException("MELON MOD NULL");
            }
        }

        public static MelonMod ModInstance
        { 
            get {
                _assertInit();
                return _melonMod;
            }
        }

        public static IUnlocksService UnlocksService
        {
            get
            {
                if (_unlocksSource == null)
                {
                    _unlocksSource = new UnlocksSource(ModInstance, APConnectionService, IdMapperService);
                }
                return _unlocksSource;
            }
        }
        

        public static IUnlocksService DebugUnlocksService
        {
            get
            {
                if (_debugUnlocksSource == null)
                {
                    _debugUnlocksSource = new DebugUnlocksSource();
                }
                return _debugUnlocksSource;
            }
        }

        public static IUnlocksSource Unlocks
        {
            get
            {
                if (_comboUnlocksSource == null)
                {
                    _comboUnlocksSource = new ComboItemSource(UnlocksService, DebugUnlocksService);
                }
                return _comboUnlocksSource;
            }
        }

        public static IPlayerPacmanStateService PlayerPacmanStateService
        {
            get
            {
                if (_playerPacmanStateService == null)
                {
                    _playerPacmanStateService = new PlayerPacmanStateService(Unlocks, ActiveSceneService);
                }
                return _playerPacmanStateService;
            }
        }

        public static LevelUnlockSyncService LevelUnlockSyncService
        {
            get
            {
                if (_levelUnlockSyncService == null)
                {
                    _levelUnlockSyncService = new LevelUnlockSyncService(Unlocks,
                        Locations,
                        GameSaveDataService,
                        APConnectionService,
                        StageSelectCinematicService,
                        ActiveSceneService,
                        PlayerPacmanStateService,
                        MasterDataService);
                }
                return _levelUnlockSyncService;
            }
        }

        public static ActiveSceneService ActiveSceneService
        {
            get
            {
                if (_activeSceneService == null)
                {
                    _activeSceneService = new ActiveSceneService();
                }
                return _activeSceneService;
            }
        }

        public static IGameSaveDataService GameSaveDataService
        {
            get
            {
                if (_gameSaveDataService == null)
                {
                    _gameSaveDataService = new GameSaveDataService(ModInstance, ActiveSceneService);
                }
                return _gameSaveDataService;
            }
        }

        public static IAPConnectionService APConnectionService
        {
            get
            {
                if (_apConnectionService == null)
                {
                    _apConnectionService = new APConnectionService(ModInstance, APSessionService);
                }
                return _apConnectionService;
            }
        }

        public static IAPSessionService APSessionService
        {
            get
            {
                if (_apSessionService == null)
                {
                    _apSessionService = new APSessionService(ModInstance);
                }
                return _apSessionService;
            }
        }

        public static ILocationsService LocationsService
        {
            get
            {
                if (_locationsService == null)
                {
                    _locationsService = new LocationsService(ModInstance, APConnectionService, IdMapperService);
                }
                return _locationsService;
            }
        }

        public static ILocationsService Locations => LocationsService;

        public static StageDataPatchService StageDataPatchService
        {
            get
            {
                if (_stageDataPatchService == null)
                {
                    _stageDataPatchService = new StageDataPatchService(ModInstance, APConnectionService);
                }
                return _stageDataPatchService;
            }
        }

        public static StageSelectCinematicService StageSelectCinematicService
        {
            get
            {
                if (_stageSelectCinematicService == null)
                {
                    _stageSelectCinematicService = new StageSelectCinematicService(GameSaveDataService, ActiveSceneService);
                }
                return _stageSelectCinematicService;
            }
        }

        public static VoiceLineTrapService VoiceLineTrapService
        {
            get
            {
                if (_voiceLineTrapService == null)
                {
                    _voiceLineTrapService = new VoiceLineTrapService(ModInstance, Unlocks);
                }
                return _voiceLineTrapService;
            }
        }

        public static StageSelectUIService StageSelectUIService
        {
            get
            {
                if (_stageSelectUIService == null)
                {
                    _stageSelectUIService = new StageSelectUIService(ModInstance, Unlocks, APConnectionService, GameSaveDataService);
                }
                return _stageSelectUIService;
            }
        }

        public static GoalCheckVisibilityService GoalCheckVisibilityService
        {
            get
            {
                if (_goalCheckVisibilityService == null)
                {
                    _goalCheckVisibilityService = new GoalCheckVisibilityService(ModInstance, Unlocks, APConnectionService);
                }
                return _goalCheckVisibilityService;
            }
        }

        public static IIdMapperService IdMapperService
        {
            get
            {
                if (_idMapperService == null)
                {
                    _idMapperService = new IdMapperService(ModInstance, APConnectionService, ReflectionService);
                }
                return _idMapperService;
            }
        }

        public static IReflectionService ReflectionService
        {
            get
            {
                if (_reflectionService == null)
                {
                    _reflectionService = new ReflectionService();
                }
                return _reflectionService;
            }
        }

        public static GoalCheckService GoalCheckService
        {
            get
            {
                if ( _goalCheckService == null)
                {
                    _goalCheckService = new GoalCheckService(APConnectionService, LocationsService);
                }
                return _goalCheckService;
            }
        }

        public static IMasterDataService MasterDataService
        {
            get
            {
                if (_masterDataService == null)
                {
                    _masterDataService = new MasterDataService();
                }
                return _masterDataService;
            }
        }

        public static void InitDeathLinkService()
        {
            if (_deathLinkService == null)
            {
                _deathLinkService = new DeathLinkService(APConnectionService, PlayerPacmanStateService, StageStateManagerService);
            }
        }

        public static IStageStateManagerService StageStateManagerService
        {
            get
            {
                if (_stageStateManagerService == null)
                {
                    _stageStateManagerService = new StageStateManagerService();
                }
                return _stageStateManagerService;
            }
        }
    }
}
