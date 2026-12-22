using Il2Cpp;
using PMW2RPArchipelagoClientMod.services.game.compat.model;
using UnityEngine;

namespace PMW2RPArchipelagoClientMod.services.game.compat
{
    public class PlayerPacMarineRef : IPacmanRef
    {
        private PlayerPacMarine _pacMarine;

        private Vector3 _damageVec = Vector3.zero;
        private Vector3 _damagePos = Vector3.zero;

        public PlayerPacMarineRef(PlayerPacMarine playerPacMarine)
        {
            _pacMarine = playerPacMarine;
        }

        public void OverwritePacMarineInstance(PlayerPacMarine playerPacMarine)
        {
            _pacMarine = playerPacMarine;
        }

        public float scSwimSDKChargeTimeMin { get; set; }
        public float scSwimSDKChargeTimeMax { get; set; }
        public float scSwimSDK2SDKTimeMin { get; set; }
        public float scSwimSDK2SDKTimeMax { get; set; }
        public float scSwimDK2SDKTimeMin { get; set; }
        public float scSwimDK2SDKTimeMax { get; set; }

        public bool IsDead()
        {
            return _pacMarine.m_step == PlayerPacMarine.EStep.Dead;
        }

        private static void _syncVecs(ref Vector3 a, Vector3_C b)
        {
            a.x = b.x;
            a.y = b.y;
            a.z = b.z;
        }

        private static void _syncVecs(ref Vector3_C a, Vector3 b)
        {
            a.x = b.x;
            a.y = b.y;
            a.z = b.z;
        }

        public Vector3_C GetForwardVec(ref Vector3_C v)
        {
            _syncVecs(ref v, Vector3.forward);
            return v;
        }

        public Vector3_C GetPosition(ref Vector3_C v)
        {
            _syncVecs(ref v, _pacMarine.GetPosition());
            return v;
        }

        public Vector3_C GetForwardVec()
        {
            Vector3_C v = new Vector3_C();
            return GetForwardVec(ref v);
        }

        public Vector3_C GetPosition()
        {
            Vector3_C v = new Vector3_C();
            return GetPosition(ref v);
        }

        public bool IsInControlState()
        {
            return _pacMarine.m_step == PlayerPacMarine.EStep.Control;
        }

        public void Kill()
        {
            _pacMarine.SetDead();
        }
    }
}
