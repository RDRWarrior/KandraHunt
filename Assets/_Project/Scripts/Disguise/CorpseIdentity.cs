using UnityEngine;

namespace CosmereHunt.Disguise
{
    public class CorpseIdentity : MonoBehaviour
    {
        [Header("Identity")]
        public string npcId;

        [Header("Visual source (pill phase)")]
        public Color identityColor = Color.magenta;

        [Header("Visual source (forward compatible)")]
        public Material identityMaterial;
    }
}
