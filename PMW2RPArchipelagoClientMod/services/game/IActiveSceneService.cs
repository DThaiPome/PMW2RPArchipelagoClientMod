namespace PMW2RPArchipelagoClientMod.services.game
{
    public interface IActiveSceneService
    {
        bool InLoadedSave {  get; }
        bool OnStageSelect { get; }
        bool InNonVillageStage {  get; }
    }
}
