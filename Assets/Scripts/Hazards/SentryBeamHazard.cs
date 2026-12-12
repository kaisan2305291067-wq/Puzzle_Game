using UnityEngine;
using VaultEscape.Core;

namespace VaultEscape.Hazards
{
    /// <summary>
    /// Magenta laser beam hazard that kills on contact and optionally blinks on a timer.
    /// </summary>
    public class SentryBeamHazard : MonoBehaviour
    {
        [Header("Blink Timing")]
        [SerializeField] private bool useBlink = true;
        [SerializeField] private float onDuration = 1.8f;
        [SerializeField] private float offDuration = 1.1f;
        [SerializeField] private float cycleOffset;

        [Header("References")]
        [SerializeField] private Collider beamCollider;
        [SerializeField] private Renderer beamRenderer;

        private float _elapsedTime;
        private bool _isBeamActive = true;

        private void Awake()
        {
            if (beamCollider == null)
            {
                beamCollider = GetComponent<Collider>();
            }

            if (beamRenderer == null)
            {
                beamRenderer = GetComponentInChildren<Renderer>();
            }

            SetBeamActive(true);
        }

        private void Update()
        {
            if (!useBlink || GameManager.Instance == null || !GameManager.Instance.IsPlaying)
            {
                return;
            }

            _elapsedTime += Time.deltaTime;
            float safeOn = Mathf.Max(0.1f, onDuration);
            float safeOff = Mathf.Max(0.1f, offDuration);
            float totalCycle = safeOn + safeOff;
            float t = Mathf.Repeat(_elapsedTime + cycleOffset, totalCycle);

            bool shouldBeActive = t < safeOn;
            if (shouldBeActive != _isBeamActive)
            {
                SetBeamActive(shouldBeActive);
            }
        }

        private void SetBeamActive(bool active)
        {
            _isBeamActive = active;

            if (beamCollider != null)
            {
                beamCollider.enabled = active;
            }

            if (beamRenderer != null)
            {
                beamRenderer.enabled = active;
            }
        }
    }
}
