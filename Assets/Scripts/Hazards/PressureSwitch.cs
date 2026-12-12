using UnityEngine;
using VaultEscape.Core;

namespace VaultEscape.Hazards
{
    /// <summary>
    /// Floor pressure pad that unlocks linked SlidingGateHazard instances when stepped on by the player.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class PressureSwitch : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private SlidingGateHazard[] linkedGates;
        [SerializeField] private Transform buttonCap;
        [SerializeField] private float pressedOffsetY = -0.06f;

        private bool _isActivated;

        private void Awake()
        {
            Collider triggerCollider = GetComponent<Collider>();
            triggerCollider.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_isActivated || other == null || !other.CompareTag(playerTag))
            {
                return;
            }

            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
            {
                return;
            }

            ActivateSwitch();
        }

        /// <summary>
        /// Assigns the gates controlled by this pressure switch.
        /// </summary>
        public void SetLinkedGates(SlidingGateHazard[] gates)
        {
            linkedGates = gates;
        }

        private void ActivateSwitch()
        {
            _isActivated = true;

            if (buttonCap != null)
            {
                Vector3 pos = buttonCap.localPosition;
                buttonCap.localPosition = new Vector3(pos.x, pos.y + pressedOffsetY, pos.z);
            }

            if (linkedGates == null)
            {
                return;
            }

            for (int i = 0; i < linkedGates.Length; i++)
            {
                if (linkedGates[i] != null)
                {
                    linkedGates[i].Unlock();
                }
            }
        }
    }
}
