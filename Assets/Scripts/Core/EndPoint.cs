using UnityEngine;

namespace VaultEscape.Core
{
    /// <summary>
    /// Rotating emerald extraction pad that triggers level completion when the player enters.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class EndPoint : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private float rotationSpeed = 65f;
        [SerializeField] private Transform visualRoot;

        private void Awake()
        {
            Collider triggerCollider = GetComponent<Collider>();
            triggerCollider.isTrigger = true;

            if (visualRoot == null)
            {
                visualRoot = transform;
            }
        }

        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
            {
                return;
            }

            visualRoot.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other == null || !other.CompareTag(playerTag))
            {
                return;
            }

            if (GameManager.Instance != null
                && GameManager.Instance.IsPlaying
                && GameManager.Instance.RemainingTime > 0f)
            {
                GameManager.Instance.Win();
            }
        }
    }
}
