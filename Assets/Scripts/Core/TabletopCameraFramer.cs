using UnityEngine;

namespace VaultEscape.Core
{
    /// <summary>
    /// Automatically positions and angles a fixed top-down tabletop camera to frame the entire maze.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class TabletopCameraFramer : MonoBehaviour
    {
        private const float MinAspectRatio = 0.1f;
        private const float MinHalfFovDeg = 5f;
        private const float HalfFactor = 0.5f;

        [Header("Target")]
        [SerializeField] private Transform mazeRoot;
        [SerializeField] private Vector3 fallbackBoundsSize = new Vector3(14f, 2f, 14f);

        [Header("Framing")]
        [SerializeField, Range(35f, 89f)] private float pitchAngle = 64f;
        [SerializeField] private float yawAngle;
        [SerializeField, Min(1f)] private float paddingMultiplier = 1.15f;
        [SerializeField] private bool frameOnStart = true;

        private Camera _camera;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        private void Start()
        {
            if (frameOnStart)
            {
                FrameMaze();
            }
        }

        /// <summary>
        /// Assigns the maze root transform and immediately frames it.
        /// </summary>
        /// <param name="root">Parent transform containing the maze geometry.</param>
        public void SetMazeRootAndFrame(Transform root)
        {
            mazeRoot = root;
            FrameMaze();
        }

        /// <summary>
        /// Computes the maze bounds and positions the camera to frame the entire playfield.
        /// </summary>
        [ContextMenu("Frame Maze")]
        public void FrameMaze()
        {
            if (_camera == null)
            {
                _camera = GetComponent<Camera>();
            }

            Bounds bounds = CalculateMazeBounds();
            Quaternion rotation = Quaternion.Euler(pitchAngle, yawAngle, 0f);
            Vector3 forward = rotation * Vector3.forward;
            Vector3 right = rotation * Vector3.right;
            Vector3 up = rotation * Vector3.up;

            Vector3 extents = bounds.extents;
            float projectedHalfWidth =
                Mathf.Abs(right.x) * extents.x +
                Mathf.Abs(right.y) * extents.y +
                Mathf.Abs(right.z) * extents.z;

            float projectedHalfHeight =
                Mathf.Abs(up.x) * extents.x +
                Mathf.Abs(up.y) * extents.y +
                Mathf.Abs(up.z) * extents.z;

            float projectedHalfDepth =
                Mathf.Abs(forward.x) * extents.x +
                Mathf.Abs(forward.y) * extents.y +
                Mathf.Abs(forward.z) * extents.z;

            float aspect = Mathf.Max(MinAspectRatio, _camera.aspect);
            float distance;

            if (_camera.orthographic)
            {
                float requiredOrthoSize = Mathf.Max(projectedHalfHeight, projectedHalfWidth / aspect) * paddingMultiplier;
                _camera.orthographicSize = requiredOrthoSize;
                distance = projectedHalfDepth + 15f;
            }
            else
            {
                float halfVRad = Mathf.Max(MinHalfFovDeg, _camera.fieldOfView * HalfFactor) * Mathf.Deg2Rad;
                float tanV = Mathf.Tan(halfVRad);
                float tanH = tanV * aspect;

                float distV = (projectedHalfHeight * paddingMultiplier) / tanV;
                float distH = (projectedHalfWidth * paddingMultiplier) / tanH;
                distance = Mathf.Max(distV, distH) + projectedHalfDepth;
            }

            transform.rotation = rotation;
            transform.position = bounds.center - forward * distance;
        }

        private Bounds CalculateMazeBounds()
        {
            if (mazeRoot != null)
            {
                Renderer[] renderers = mazeRoot.GetComponentsInChildren<Renderer>();
                if (renderers.Length > 0)
                {
                    Bounds combined = renderers[0].bounds;
                    for (int i = 1; i < renderers.Length; i++)
                    {
                        combined.Encapsulate(renderers[i].bounds);
                    }
                    return combined;
                }
            }

            Vector3 center = mazeRoot != null ? mazeRoot.position : Vector3.zero;
            return new Bounds(center, fallbackBoundsSize);
        }
    }
}
