using System.Collections;
using UnityEngine;

namespace CosmereHunt.Combat
{
    /// Tells OutlineStateController to show "Reveal" outline for X seconds.
    /// (Actual material is owned by OutlineStateController.)
    public class KandraRevealVisual : MonoBehaviour
    {
        private CosmereHunt.Visual.OutlineStateController outline;
        private Coroutine routine;

        private void Awake()
        {
            outline = GetComponent<CosmereHunt.Visual.OutlineStateController>();
            if (outline == null)
                outline = gameObject.AddComponent<CosmereHunt.Visual.OutlineStateController>();
        }

        public void RevealForSeconds(float seconds)
        {
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(RevealRoutine(seconds));
        }

        private IEnumerator RevealRoutine(float seconds)
        {
            outline.SetReveal(true);
            yield return new WaitForSeconds(seconds);
            outline.SetReveal(false);
            routine = null;
        }
    }
}
