using UnityEngine;
using VaultEscape.Core;

namespace VaultEscape.Hazards
{
    /// <summary>
    /// Spinning dual-blade crimson energy sweeper that rotates only while gameplay is active.
    /// </summary>
    public class SweeperHazard : MonoBehaviour
    {
        [SerializeField] private float rotationSpeed = 95f;
        [SerializeField] private Vector3 rotationAxis = Vector3.up;
        [SerializeField] private bool clockwise = true;
        [SerializeField] private Transform rotorTransform;

        private void Awake()
        {
            if (rotorTransform == null)
            {
                rotorTransform = transform;
            }
        }

        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
            {
                return;
            }

            float direction = clockwise ? 1f : -1f;
            Vector3 normalizedAxis = rotationAxis.sqrMagnitude > 0f ? rotationAxis.normalized : Vector3.up;
            rotorTransform.Rotate(normalizedAxis, rotationSpeed * direction * Time.deltaTime, Space.Self);
        }
    }
}
