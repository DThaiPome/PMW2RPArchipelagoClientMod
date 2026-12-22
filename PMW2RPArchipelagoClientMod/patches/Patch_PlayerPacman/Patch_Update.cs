using HarmonyLib;
using Il2Cpp;
using PMW2RPArchipelagoClientMod.services;
using PMW2RPArchipelagoClientMod.services.game.compat.model;

namespace PMW2RPArchipelagoClientMod.patches.Patch_PlayerPacman
{
    [HarmonyPatch(typeof(PlayerPacman), "Update", [])]
    public class Patch_Update
    {
        private static PlayerPacmanRef _playerPacmanRef;

        private static void Prefix(PlayerPacman __instance)
        {
            if (_playerPacmanRef == null)
            {
                _playerPacmanRef = new PlayerPacmanRef(__instance);
            }
            else
            {
                _playerPacmanRef.OverwritePacmanInstance(__instance);
            }
            ServiceFactory.PlayerPacmanStateService.UpdatePacman(_playerPacmanRef);
        }
    }
}
