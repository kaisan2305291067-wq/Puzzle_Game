using UnityEngine;
using VaultEscape.Core;

namespace VaultEscape.Hazards
{
    /// <summary>
    /// Orange floor plasma piston/spikes that raise and lower on a configurable cycle.
    /// </summary>
    public class PlasmaPistonHazard : MonoBehaviour
    {
        private const float HalfCycle = 0.5f;

        [Header("Cycle Timing")]
        [SerializeField] private float cycleDuration = 2.4f;
        [SerializeField] private float cycleOffset;
        [SerializeField] private float raisedHoldFraction = 0.25f;

        [Header("Motion & References")]
        [SerializeField] private Transform pistonHead;
        [SerializeField] private Collider hazardCollider;
        [SerializeField] private float loweredY = -0.45f;
        [SerializeField] private float raisedY = 0.45f;
        [SerializeField] private float lethalHeightThreshold = 0.1f;

        private float _elapsedTime;
        private Vector3 _baseLocalPosition;

        private void Awake()
        {
            if (pistonHead == null)
            {
                pistonHead = transform;
            }

            _baseLocalPosition = pistonHead.localPosition;
            ApplyHeight(0f);
        }

        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
            {
                return;
            }

            _elapsedTime += Time.deltaTime;
            float safeDuration = Mathf.Max(0.1f, cycleDuration);
            float phase = Mathf.Repeat(_elapsedTime + cycleOffset, safeDuration) / safeDuration;

            float hold = Mathf.Clamp(raisedHoldFraction, 0f, 0.8f);
            float moveFraction = (1f - hold) * HalfCycle;
            float normalizedHeight;

            if (phase < moveFraction)
            {
                normalizedHeight = Mathf.SmoothStep(0f, 1f, phase / moveFraction);
            }
            else if (phase < moveFraction + hold)
            {
                normalizedHeight = 1f;
            }
            else
            {
                float downPhase = (phase - moveFraction - hold) / Mathf.Max(0.01f, moveFraction);
                normalizedHeight = Mathf.SmoothStep(1f, 0f, downPhase);
            }

            ApplyHeight(normalizedHeight);
        }

        private void ApplyHeight(float normalizedHeight)
        {
            float targetY = Mathf.Lerp(loweredY, raisedY, normalizedHeight);
            pistonHead.localPosition = new Vector3(_baseLocalPosition.x, targetY, _baseLocalPosition.z);

            if (hazardCollider != null)
            {
                hazardCollider.enabled = targetY >= lethalHeightThreshold;
            }
        }
    }
}
