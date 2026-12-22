using Il2Cpp;
using PMW2RPArchipelagoClientMod.services.game.compat;
using PMW2RPArchipelagoClientMod.services.game.compat.model;
using UnityEngine;

namespace PMW2RPArchipelagoClientMod.Tests.util.game.compat
{
    public class MockPacmanRef : IPacmanRef
    {
        public float scSwimSDKChargeTimeMin { get; set; }
        public float scSwimSDKChargeTimeMax { get; set; }
        public float scSwimSDK2SDKTimeMin { get; set; }
        public float scSwimSDK2SDKTimeMax { get; set; }
        public float scSwimDK2SDKTimeMin { get; set; }
        public float scSwimDK2SDKTimeMax { get; set; }

        public MockPacmanRef()
        {
            scSwimSDKChargeTimeMin = 0;
            scSwimSDKChargeTimeMax = 0;
            scSwimSDK2SDKTimeMin = 0;
            scSwimSDK2SDKTimeMax = 0;
            scSwimDK2SDKTimeMin = 0;
            scSwimDK2SDKTimeMax = 0;
        }

        public bool IsDead()
        {
            return false;
        }

        public bool IsState(PlayerPacman.EState state)
        {
            return false;
        }

        public void SetDamageCommon(EPacmanDamage damage, Vector3 damageVec, Vector3 damagePos)
        {
            return;
        }

        public void SetDamageCommon(EPacmanDamage damage, Vector3_C damageVec, Vector3_C damagePos)
        {
            return;
        }

        Vector3_C IPacmanRef.GetForwardVec()
        {
            return new Vector3_C();
        }

        public Vector3_C GetForwardVec(ref Vector3_C v)
        {
            return new Vector3_C();
        }

        Vector3_C IPacmanRef.GetPosition()
        {
            return new Vector3_C();
        }

        public Vector3_C GetPosition(ref Vector3_C v)
        {
            return new Vector3_C();
        }

        public bool IsInControlState()
        {
            return true;
        }

        public void Kill()
        {
            return;
        }
    }
}
