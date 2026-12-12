using UnityEngine;
using VaultEscape.Core;

namespace VaultEscape.Hazards
{
    /// <summary>
    /// Cyan glowing forcefield barrier that toggles its collider and visual state on a timer.
    /// </summary>
    public class PhaseBarrierHazard : MonoBehaviour
    {
        [Header("Timing")]
        [SerializeField] private float onDuration = 1.6f;
        [SerializeField] private float offDuration = 1.4f;
        [SerializeField] private float cycleOffset;
        [SerializeField] private bool startActive = true;

        [Header("References")]
        [SerializeField] private Collider barrierCollider;
        [SerializeField] private Renderer barrierRenderer;

        private float _elapsedTime;
        private bool _isActive;

        private void Awake()
        {
            if (barrierCollider == null)
            {
                barrierCollider = GetComponent<Collider>();
            }

            if (barrierRenderer == null)
            {
                barrierRenderer = GetComponentInChildren<Renderer>();
            }

            SetBarrierActive(startActive);
        }

        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
            {
                return;
            }

            _elapsedTime += Time.deltaTime;
            float safeOn = Mathf.Max(0.1f, onDuration);
            float safeOff = Mathf.Max(0.1f, offDuration);
            float totalCycle = safeOn + safeOff;
            float offset = startActive ? cycleOffset : cycleOffset + safeOn;
            float t = Mathf.Repeat(_elapsedTime + offset, totalCycle);

            bool shouldBeActive = t < safeOn;
            if (shouldBeActive != _isActive)
            {
                SetBarrierActive(shouldBeActive);
            }
        }

        private void SetBarrierActive(bool active)
        {
            _isActive = active;

            if (barrierCollider != null)
            {
                barrierCollider.enabled = active;
            }

            if (barrierRenderer != null)
            {
                barrierRenderer.enabled = active;
            }
        }
    }
}
