using UnityEngine;

namespace CosmereHunt.Visual
{
    public class OutlineStateController : MonoBehaviour
    {
        [Header("Materials (overlay)")]
        public Material awarenessMat;   // red outline (Awareness)
        public Material revealMat;      // blue outline (Zinc pulse)

        private Renderer[] rends;
        private Material[][] originalMats;

        private bool awarenessOn;
        private bool revealOn;

        private void Awake()
        {
            rends = GetComponentsInChildren<Renderer>(true);

            originalMats = new Material[rends.Length][];
            for (int i = 0; i < rends.Length; i++)
                originalMats[i] = rends[i] != null ? rends[i].materials : null;
        }

        public void SetAwareness(bool on)
        {
            awarenessOn = on;
            Refresh();
        }

        public void SetReveal(bool on)
        {
            revealOn = on;
            Refresh();
        }

        private void Refresh()
        {
            for (int i = 0; i < rends.Length; i++)
            {
                var r = rends[i];
                if (r == null) continue;

                // Always restore base first
                r.materials = originalMats[i];

                // Add overlays (order doesn’t matter much)
                if (awarenessOn && awarenessMat != null)
                    AddOverlay(r, awarenessMat);

                if (revealOn && revealMat != null)
                    AddOverlay(r, revealMat);
            }
        }

        private static void AddOverlay(Renderer r, Material overlay)
        {
            var mats = r.materials;
            // avoid duplicates
            for (int j = 0; j < mats.Length; j++)
                if (mats[j] == overlay) return;

            var newMats = new Material[mats.Length + 1];
            for (int j = 0; j < mats.Length; j++) newMats[j] = mats[j];
            newMats[newMats.Length - 1] = overlay;
            r.materials = newMats;
        }
    }
}
