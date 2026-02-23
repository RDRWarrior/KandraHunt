using UnityEngine;
using CosmereHunt.Core;
using CosmereHunt.Input;

namespace CosmereHunt.Combat
{
    [RequireComponent(typeof(LineRenderer))]
    public class InquisitorCombatController : MonoBehaviour
    {
        [Header("Coin Settings")]
        public float range = 16f;
        public float stunSeconds = 1.6f;
        public float cooldownSeconds = 2f;

        [Header("Aim Visuals")]
        public bool showAim = true;
        public float aimMarkerScale = 0.15f;

        [Header("Debug")]
        public bool debugLogs = true;

        private int coinsRemaining;
        private float cooldownTimer;
        private Camera cam;

        private LineRenderer line;
        private Transform aimMarker;

        private bool isHunter;
        private Collider[] myColliders;

        public int CoinsRemaining => coinsRemaining;

        [Header("Physics")]
        public LayerMask hitMask = ~0;

        private void Awake()
        {
            line = GetComponent<LineRenderer>();

            // Known-good line setup (rendering)
            line.enabled = false;
            line.positionCount = 2;
            line.useWorldSpace = true;

            line.startWidth = 0.03f;
            line.endWidth = 0.03f;

            line.numCapVertices = 4;
            line.numCornerVertices = 4;

            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;

            line.sortingLayerName = "Default";
            line.sortingOrder = 100;

            // Blue/cyan
            line.startColor = Color.cyan;
            line.endColor = Color.cyan;

            // Ensure we have a material (URP-first, fallback to Sprites)
            if (line.sharedMaterial == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
                if (shader == null) shader = Shader.Find("Sprites/Default");
                if (shader != null)
                {
                    var mat = new Material(shader);
                    mat.color = Color.cyan;
                    line.sharedMaterial = mat;
                }
            }
        }

        private void Start()
        {
            // Role gate
            var sm = ScenarioManager.Instance;
            isHunter =
                sm != null &&
                sm.SelectedLocalRole != null &&
                sm.SelectedLocalRole.teamType == TeamType.Hunter;

            if (!isHunter)
            {
                enabled = false;
                return;
            }

            // Camera: always prefer the player rig camera
            cam = GetComponentInChildren<Camera>(true);
            if (cam == null) cam = Camera.main;

            if (sm == null || sm.CurrentMatchConfig == null)
            {
                Debug.LogError("[InquisitorCombatController] Missing ScenarioManager or MatchConfig.");
                enabled = false;
                return;
            }

            coinsRemaining = sm.CurrentMatchConfig.coinsPerHunter;
            myColliders = GetComponentsInChildren<Collider>(true);

            // Create aim marker only for hunters
            CreateAimMarker();

            if (debugLogs)
                Debug.Log($"[InquisitorCombatController] Hunter ready. Coins={coinsRemaining}. cam={(cam ? cam.name : "NULL")}");
        }

        private void Update()
        {
            if (MatchStateController.Instance != null && MatchStateController.Instance.matchEnded)
                return;

            if (cooldownTimer > 0f)
                cooldownTimer -= Time.deltaTime;

            bool canFire = (cooldownTimer <= 0f && coinsRemaining > 0);

            // HOLD: aim feedback
            if (PlayerInputMap.CoinHeld())
            {
                DrawAimLine();
            }
            else
            {
                if (line != null) line.enabled = false;
                if (aimMarker != null) aimMarker.gameObject.SetActive(false);
            }

            // RELEASE: fire attempt
            if (PlayerInputMap.CoinReleased())
            {
                if (!canFire)
                {
                    if (debugLogs) Debug.Log($"[Coin] Cannot fire (cooldown={cooldownTimer:F2}, coins={coinsRemaining})");
                    return;
                }

                if (debugLogs) Debug.Log("[Coin] E released -> attempting fire");
                TryCoinPush();
            }
        }

        private void CreateAimMarker()
        {
            var markerObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            markerObj.name = "CoinAimMarker";
            markerObj.transform.SetParent(null);
            markerObj.transform.localScale = Vector3.one * aimMarkerScale;

            // Non-interactive
            var col = markerObj.GetComponent<Collider>();
            if (col != null) Destroy(col);

            // Visible material
            var r = markerObj.GetComponent<Renderer>();
            if (r != null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
                if (shader == null) shader = Shader.Find("Sprites/Default");
                if (shader != null)
                {
                    var mat = new Material(shader);
                    mat.color = Color.cyan;
                    r.material = mat;
                }
            }

            aimMarker = markerObj.transform;
            aimMarker.gameObject.SetActive(false);
        }

        private void DrawAimLine()
        {
            if (!showAim) return;

            if (cam == null) cam = GetComponentInChildren<Camera>(true);
            if (cam == null || line == null) return;

            line.enabled = true;

            Vector3 origin = cam.transform.position + cam.transform.forward * 0.1f;
            Vector3 dir = cam.transform.forward;

            Vector3 end = origin + dir * range;

            if (Physics.Raycast(origin, dir, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                end = hit.point;

                if (aimMarker != null)
                {
                    aimMarker.gameObject.SetActive(true);
                    aimMarker.position = end;
                }
            }
            else
            {
                if (aimMarker != null) aimMarker.gameObject.SetActive(false);
            }

            line.SetPosition(0, origin);
            line.SetPosition(1, end);
        }

        private void TryCoinPush()
        {
            if (cam == null) cam = GetComponentInChildren<Camera>(true);
            if (cam == null) return;

            Vector3 origin = cam.transform.position + cam.transform.forward * 0.1f;
            Vector3 dir = cam.transform.forward;

            if (Physics.Raycast(origin, dir, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                // Ignore self-hits (prevents self-stun)
                if (myColliders != null)
                {
                    for (int i = 0; i < myColliders.Length; i++)
                        if (hit.collider == myColliders[i])
                            return;
                }

                var receiver = hit.collider.GetComponentInParent<IHitReceiver>();
                if (receiver != null)
                {
                    receiver.OnCoinHit(stunSeconds);

                    coinsRemaining--;
                    cooldownTimer = cooldownSeconds;

                    if (debugLogs)
                        Debug.Log($"[Coin] Hit {hit.collider.name} -> stun {stunSeconds}s. Coins left={coinsRemaining}");
                }
                else
                {
                    if (debugLogs)
                        Debug.Log($"[Coin] Ray hit {hit.collider.name}, but no IHitReceiver found.");
                }
            }
            else
            {
                if (debugLogs)
                    Debug.Log("[Coin] No hit (out of range / no LOS).");
            }
        }
    }
}
