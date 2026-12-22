using PMW2RPArchipelagoClientMod.services.game.compat.model;

namespace PMW2RPArchipelagoClientMod.services.game.compat
{
    public interface IPacmanRef
    {
        float scSwimSDKChargeTimeMin { get; set; }
        float scSwimSDKChargeTimeMax { get; set; }
        float scSwimSDK2SDKTimeMin { get; set; }
        float scSwimSDK2SDKTimeMax { get; set; }
        float scSwimDK2SDKTimeMin { get; set; }
        float scSwimDK2SDKTimeMax { get; set; }

        bool IsInControlState();
        bool IsDead();
        void Kill();
        Vector3_C GetForwardVec();
        Vector3_C GetForwardVec(ref Vector3_C v);
        Vector3_C GetPosition();
        Vector3_C GetPosition(ref Vector3_C v);
    }
}
