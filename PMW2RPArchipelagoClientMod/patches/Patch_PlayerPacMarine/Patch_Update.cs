using Il2Cpp;
using PMW2RPArchipelagoClientMod.services;
using HarmonyLib;
using PMW2RPArchipelagoClientMod.services.game.compat.model;

namespace PMW2RPArchipelagoClientMod.patches.Patch_PlayerPacMarine
{
    [HarmonyPatch(typeof(PlayerPacMarine), "Update", [])]
    public class Patch_Update
    {
        private static PlayerPacMarineRef _playerPacmanRef;

        private static void Prefix(PlayerPacMarine __instance)
        {
            if (_playerPacmanRef == null)
            {
                _playerPacmanRef = new PlayerPacMarineRef(__instance);
            }
            else
            {
                _playerPacmanRef.OverwritePacMarineInstance(__instance);
            }
            ServiceFactory.PlayerPacmanStateService.UpdatePacman(_playerPacmanRef);
        }
    }
}
