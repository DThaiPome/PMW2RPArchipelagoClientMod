using Il2Cpp;
using PMW2RPArchipelagoClientMod.services.game.compat.model;
using UnityEngine;

namespace PMW2RPArchipelagoClientMod.services.game.compat
{
    public class PlayerPacmanRef : IPacmanRef
    {
        private PlayerPacman _pacman;

        private Vector3 _damageVec = Vector3.zero;
        private Vector3 _damagePos = Vector3.zero;

        public PlayerPacmanRef(PlayerPacman pacman)
        {
            _pacman = pacman;
        }

        public void OverwritePacmanInstance(PlayerPacman pacman)
        {
            _pacman = pacman;
        }

        public float scSwimSDKChargeTimeMin { get => _pacman.scSwimSDKChargeTimeMin; set => _pacman.scSwimSDKChargeTimeMin = value; }
        public float scSwimSDKChargeTimeMax { get => _pacman.scSwimSDKChargeTimeMax; set => _pacman.scSwimSDKChargeTimeMax = value; }
        public float scSwimSDK2SDKTimeMin { get => _pacman.scSwimSDK2SDKTimeMin; set => _pacman.scSwimSDK2SDKTimeMin = value; }
        public float scSwimSDK2SDKTimeMax { get => _pacman.scSwimSDK2SDKTimeMax; set => _pacman.scSwimSDK2SDKTimeMax = value; }
        public float scSwimDK2SDKTimeMin { get => _pacman.scSwimDK2SDKTimeMin; set => _pacman.scSwimDK2SDKTimeMin = value; }
        public float scSwimDK2SDKTimeMax { get => _pacman.scSwimDK2SDKTimeMax; set => _pacman.scSwimDK2SDKTimeMax = value; }

        public bool IsDead()
        {
            return _pacman.IsDead();
        }

        public bool IsState(PlayerPacman.EState state)
        {
            return _pacman.IsState(state);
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
            _syncVecs(ref v, _pacman.GetForwardVec());
            return v;
        }

        public Vector3_C GetPosition(ref Vector3_C v)
        {
            _syncVecs(ref v, _pacman.GetPosition());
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
            return !_pacman.IsState(PlayerPacman.EState.NoMoveMotion);
        }

        public void Kill()
        {
            _pacman.SetDamageCommon(EPacmanDamage.SnowBallDead, _pacman.GetForwardVec(), _pacman.GetPosition());
        }
    }
}
