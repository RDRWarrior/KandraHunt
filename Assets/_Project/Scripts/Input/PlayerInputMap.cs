using UnityEngine;
using UnityInput = UnityEngine.Input;

namespace CosmereHunt.Input
{
    public static class PlayerInputMap
    {
        public static bool CoinHeld() => UnityInput.GetKey(KeyCode.E);
        public static bool CoinReleased() => UnityInput.GetKeyUp(KeyCode.E);
    }
}
