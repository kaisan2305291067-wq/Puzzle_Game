using UnityEngine;
using VaultEscape.Core;

namespace VaultEscape.Hazards
{
    /// <summary>
    /// Gold sliding security gate that either oscillates between two points
    /// or remains closed until unlocked by a linked PressureSwitch.
    /// </summary>
    public class SlidingGateHazard : MonoBehaviour
    {
        [Header("Gate Mode")]
        [SerializeField] private bool requirePressureSwitch = true;

        [Header("Positions & Speed")]
        [SerializeField] private Transform gateTransform;
        [SerializeField] private Vector3 openLocalOffset = new Vector3(0f, 0f, 1.8f);
        [SerializeField] private float slideSpeed = 4.5f;
        [SerializeField] private float oscillateCycleDuration = 3.2f;
        [SerializeField] private float cycleOffset;

        private Vector3 _closedLocalPosition;
        private Vector3 _openLocalPosition;
        private float _elapsedTime;
        private bool _isUnlocked;

        private void Awake()
        {
            if (gateTransform == null)
            {
                gateTransform = transform;
            }

            _closedLocalPosition = gateTransform.localPosition;
            _openLocalPosition = _closedLocalPosition + openLocalOffset;
        }

        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
            {
                return;
            }

            if (requirePressureSwitch)
            {
                Vector3 target = _isUnlocked ? _openLocalPosition : _closedLocalPosition;
                gateTransform.localPosition = Vector3.MoveTowards(
                    gateTransform.localPosition,
                    target,
                    slideSpeed * Time.deltaTime);
            }
            else
            {
                _elapsedTime += Time.deltaTime;
                float safeDuration = Mathf.Max(0.2f, oscillateCycleDuration);
                float t = Mathf.PingPong((_elapsedTime + cycleOffset) / (safeDuration * 0.5f), 1f);
                float smoothed = Mathf.SmoothStep(0f, 1f, t);
                gateTransform.localPosition = Vector3.Lerp(_closedLocalPosition, _openLocalPosition, smoothed);
            }
        }

        /// <summary>
        /// Unlocks the gate so it slides open to allow the player through.
        /// </summary>
        public void Unlock()
        {
            _isUnlocked = true;
        }

        /// <summary>
        /// Configures whether this gate waits for a PressureSwitch or oscillates automatically.
        /// </summary>
        public void SetRequirePressureSwitch(bool required)
        {
            requirePressureSwitch = required;
        }
    }
}
