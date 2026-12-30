using Fusion;
using UnityEngine;

namespace MEYA.BattleRoyale
{
    /// <summary>Compact input snapshot sent from each owning client to Fusion.</summary>
    public struct MeyaNetworkInput : INetworkInput
    {
        public Vector2 Move;
        public Vector2 Look;
        public NetworkButtons Buttons;
    }

    public static class MeyaButtons
    {
        public const int Fire = 0;
        public const int Jump = 1;
    }
}
