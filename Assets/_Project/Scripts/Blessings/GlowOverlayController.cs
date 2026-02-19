using System.Collections.Generic;
using UnityEngine;

namespace CosmereHunt.Blessings
{
    public class GlowOverlayController : MonoBehaviour
    {
        public Material overlayMaterial;

        private readonly List<Renderer> renderers = new();
        private readonly Dictionary<Renderer, Material[]> original = new();

        private void Awake()
        {
            GetComponentsInChildren(true, renderers);
        }

        public void EnableOverlay(bool enable)
        {
            if (overlayMaterial == null) return;

            for (int i = 0; i < renderers.Count; i++)
            {
                var r = renderers[i];
                if (r == null) continue;

                if (enable)
                {
                    if (!original.ContainsKey(r))
                        original[r] = r.sharedMaterials;

                    var mats = r.sharedMaterials;
                    for (int m = 0; m < mats.Length; m++)
                        if (mats[m] == overlayMaterial) goto Next;

                    var newMats = new Material[mats.Length + 1];
                    for (int m = 0; m < mats.Length; m++) newMats[m] = mats[m];
                    newMats[newMats.Length - 1] = overlayMaterial;

                    r.sharedMaterials = newMats;
                }
                else
                {
                    if (original.TryGetValue(r, out var orig))
                        r.sharedMaterials = orig;
                }

            Next:;
            }
        }

        private void OnDisable()
        {
            EnableOverlay(false);
        }
    }
}
