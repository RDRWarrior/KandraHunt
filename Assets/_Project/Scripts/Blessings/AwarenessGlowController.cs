using System.Collections;
using UnityEngine;

namespace CosmereHunt.Blessings
{
    public class AwarenessGlowController : MonoBehaviour
    {
        public string inquisitorTag = "Inquisitor";
        public Material inquisitorGlowMaterial;
        public float refreshSeconds = 0.5f;

        private IKandraModifiers mods;
        private Coroutine loop;

        private void OnEnable()
        {
            BlessingController.OnBlessingChosen += HandleBlessingChosen;
        }

        private void OnDisable()
        {
            BlessingController.OnBlessingChosen -= HandleBlessingChosen;

            if (loop != null) StopCoroutine(loop);
            loop = null;
        }

        private void Start()
        {
            // If blessing was already chosen before this enabled, handle immediately.
            mods = GetComponent<IKandraModifiers>();
            if (mods != null && mods.AwarenessTrackInquisitors)
                Begin();
        }

        private void HandleBlessingChosen(GameObject owner, BlessingSO blessing)
        {
            if (owner != gameObject) return;

            mods = GetComponent<IKandraModifiers>();
            if (mods != null && mods.AwarenessTrackInquisitors)
                Begin();
        }

        private void Begin()
        {
            if (loop != null) return; // already running
            loop = StartCoroutine(RefreshLoop());
        }


        private IEnumerator RefreshLoop()
        {
            while (true)
            {
                ApplyGlowToAllInquisitors();
                yield return new WaitForSeconds(refreshSeconds);
            }
        }

        private void ApplyGlowToAllInquisitors()
        {
            if (inquisitorGlowMaterial == null)
            {
                Debug.LogWarning("[AwarenessGlow] No glow material assigned.");
                return;
            }

            var objs = GameObject.FindGameObjectsWithTag(inquisitorTag);

            for (int i = 0; i < objs.Length; i++)
            {
                var o = objs[i];
                if (o == null) continue;

                var outline = o.GetComponent<CosmereHunt.Visual.OutlineStateController>();
                if (outline == null)
                {
                    // Optional: auto-add so you don't forget on prefabs
                    outline = o.AddComponent<CosmereHunt.Visual.OutlineStateController>();
                }

                // Make sure the OutlineStateController has the right material
                outline.awarenessMat = inquisitorGlowMaterial;

                // Request awareness outline ON
                outline.SetAwareness(true);
            }
        }

        private void OnDestroy()
        {
            ClearAwarenessFromAllInquisitors();
        }

        private void ClearAwarenessFromAllInquisitors()
        {
            var objs = GameObject.FindGameObjectsWithTag(inquisitorTag);
            for (int i = 0; i < objs.Length; i++)
            {
                var outline = objs[i].GetComponent<CosmereHunt.Visual.OutlineStateController>();
                if (outline != null)
                    outline.SetAwareness(false);
            }
        }

    }
}
