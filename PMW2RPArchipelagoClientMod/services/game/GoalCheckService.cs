using Il2Cpp;
using PMW2RPArchipelagoClientMod.models.data;
using PMW2RPArchipelagoClientMod.services.client;
using PMW2RPArchipelagoClientMod.services.items.location;
using PMW2RPArchipelagoClientMod.services.items.location.locations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMW2RPArchipelagoClientMod.services.game
{
    public class GoalCheckService
    {
        private IAPConnectionService _apConnectionService;
        private ILocationsSource _locationsSource;

        private bool _goaled = false;

        public GoalCheckService(IAPConnectionService apConnectionService, ILocationsSource locationsSource)
        {
            _apConnectionService = apConnectionService;
            _locationsSource = locationsSource;

            _apConnectionService.InitLocations += _onInitLocations;
        }

        private void _onInitLocations(IReadOnlyList<long> locations)
        {
            _goaled = false;
        }

        public void OnLateUpdate()
        {
            if (_goaled)
            {
                return;
            }

            GoalBossOption? maybeGoalBoss = _apConnectionService.GoalBoss;
            if (maybeGoalBoss == null)
            {
                return;
            }

            GoalBossOption goalBoss = maybeGoalBoss.Value;
            EWorldStage goalStage = goalBoss switch
            {
                GoalBossOption.Spooky => EWorldStage.Stage6_4,
                GoalBossOption.TocMan => EWorldStage.Stage6_5,
                _ => throw new InvalidDataException("Goal boss invalid: " + goalBoss)
            };
            if (_locationsSource.IsCleared(StageClearLocation.STAGE_CLEAR_LOCATIONS[goalStage]))
            {
                _goaled = true;
                _apConnectionService.Goal();
            }
        }
    }
}
