using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using CosmereHunt.Blessings;

namespace CosmereHunt.Combat
{
    public class StunController : MonoBehaviour, IHitReceiver
    {
        private Coroutine stunRoutine;

        [Header("DEV")]
        public bool devAllowSelfStun = false;
        public KeyCode devSelfStunKey = KeyCode.P;
        public float devSelfStunSeconds = 1.6f;

        public void OnCoinHit(float stunSeconds)
        {
            // If this object is a Kandra and you later decide a blessing affects stun,
            // you can modify stunSeconds here via IKandraModifiers.
            // For now: no stun multiplier in blessings, so leave as-is.
            if (stunRoutine != null)
                StopCoroutine(stunRoutine);

            stunRoutine = StartCoroutine(Stun(stunSeconds));
        }

        private IEnumerator Stun(float seconds)
        {
            var mover = GetComponent<CosmereHunt.Core.TestFirstPersonController>();
            bool moverWasEnabled = mover != null && mover.enabled;

            var interactor = GetComponent<CosmereHunt.Interaction.PlayerInteractor>();
            bool interactorWasEnabled = interactor != null && interactor.enabled;

            if (interactor != null)
                interactor.ForceCancelInteraction();

            var agent = GetComponent<NavMeshAgent>();
            bool agentHad = agent != null;
            bool agentWasStopped = agentHad && agent.isStopped;

            if (mover != null) mover.enabled = false;
            if (interactor != null) interactor.enabled = false;
            if (agent != null) agent.isStopped = true;

            yield return new WaitForSeconds(seconds);

            if (mover != null && moverWasEnabled) mover.enabled = true;
            if (interactor != null && interactorWasEnabled) interactor.enabled = true;
            if (agent != null && !agentWasStopped) agent.isStopped = false;
        }

        private void Update()
        {
            if (!devAllowSelfStun) return;

            if (UnityEngine.Input.GetKeyDown(devSelfStunKey))
            {
                OnCoinHit(devSelfStunSeconds);
                Debug.Log("[DEV] Self-stun triggered.");
            }
        }
    }
}
