using Il2Cpp;
using MelonLoader;

namespace PMW2RPArchipelagoClientMod.services.game
{
    public class GameSaveDataService : IGameSaveDataService
    {
        private MelonMod _melonMod;
        private ActiveSceneService _activeSceneService;

        public bool SaveOperationsAllowed => _activeSceneService.InLoadedSave;

        public GameSaveDataService(MelonMod melonMod,
            ActiveSceneService active)
        {
            _melonMod = melonMod;
            _activeSceneService = active;
        }

        private void _assertOpAllowed()
        {
            if (!SaveOperationsAllowed)
            {
                throw new InvalidDataException("Cannot do save operations");
            }
        }

        public EStageFlag GetStageFlag(EWorldStage stage)
        {
            _assertOpAllowed();
            return PACWSaveData.GetStageFlag((int)stage);
        }

        public void SetStageFlag(EWorldStage stage, EStageFlag flag)
        {
            _assertOpAllowed();
            PACWSaveData.SetStageFlag((int)stage, flag, force: true);
        }

        public bool IsUnlockStageSelect(EUnlockSSKind area)
        {
            _assertOpAllowed();
            return PACWSaveData.IsUnlockStageSelect(area);
        }

        public void SetUnlockStageSelect(EUnlockSSKind area, bool unlocked)
        {
            _assertOpAllowed();
            PACWSaveData.SetUnlockStageSelect(area, unlocked);
        }

        public bool IsEnterPast()
        {
            _assertOpAllowed();
            return PACWSaveData.IsEnterPast();
        }

        public void SetEnterPast(bool enterPast)
        {
            _assertOpAllowed();
            PACWSaveData.SetEnterPast(enterPast);
        }

        public EMissionFlag GetMissionFlag(EMissionKind kind)
        {
            _assertOpAllowed();
            return PACWSaveData.GetMissionFlag(kind);
        }

        public void SetMissionFlag(EMissionKind kind, EMissionFlag flag)
        {
            _assertOpAllowed();
            PACWSaveData.SetMissionFlag(kind, flag);
        }

        public bool CheckMazeUnlock(int mazeId)
        {
            _assertOpAllowed();
            return PACWSaveData.GetStageMazeFlag(mazeId) == EStageMazeFlag.Clear
                && PACWSaveData.GetMazeFlag(mazeId) != EMazeFlag.None;
        }

        public void UnlockMaze(int mazeId)
        {
            _assertOpAllowed();
            PACWSaveData.SetStageMazeFlag(mazeId, EStageMazeFlag.Clear);
            if (PACWSaveData.GetMazeFlag(mazeId) == EMazeFlag.None)
            {
                PACWSaveData.SetMazeFlag(mazeId, EMazeFlag.Unlocked);
            }
        }

        public bool IsSkinUnlocked(EPlayerSkin skin)
        {
            _assertOpAllowed();
            return PACWSaveData.GetPlayerSkinFlag(skin) != EPlayerSkinFlag.None;
        }

        public void SetSkinUnlocked(EPlayerSkin skin, bool unlocked)
        {
            _assertOpAllowed();
            EPlayerSkinFlag flag = PACWSaveData.GetPlayerSkinFlag(skin);
            if (flag == EPlayerSkinFlag.None && unlocked)
            {
                PACWSaveData.SetPlayerSkinFlag(skin, EPlayerSkinFlag.Unlocked);
            }
            else if (flag != EPlayerSkinFlag.None && !unlocked)
            {
                PACWSaveData.SetPlayerSkinFlag(skin, EPlayerSkinFlag.None);
            }
        }

        public EPlayerSkin GetPlayerSkin()
        {
            _assertOpAllowed();
            return PACWSaveData.GetPlayerSkin(EPlayerNo.P1);
        }

        public void SetPlayerSkin(EPlayerSkin skin)
        {
            _assertOpAllowed();
            PACWSaveData.SetPlayerSkin(EPlayerNo.P1, skin);
        }

        public int GetStockNum()
        {
            _assertOpAllowed();
            return PACWSaveData.GetStockNum();
        }

        public void SetStockNum(int stock)
        {
            _assertOpAllowed();
            PACWSaveData.SetStockNum(stock);
        }

        public double GetStageTime(EWorldStage stage)
        {
            _assertOpAllowed();
            return PACWSaveData.GetStageTime((int)stage);
        }

        public void SetStageTime(EWorldStage stage, double time)
        {
            _assertOpAllowed();
            PACWSaveData.SetStageTime((int)stage, time);
        }
    }
}
