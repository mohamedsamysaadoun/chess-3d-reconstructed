using UnityEngine;

namespace EivaaChess.Game
{
    /// <summary>
    /// Camera Controller — manages the 3D camera with orbit, zoom, and 2D/3D toggle.
    ///
    /// Decomposed from MainScript's camera-related fields and methods:
    /// - camObj*, camParent*, CAM_MODE enum
    /// - bCamCanRotate, bCamIsEasing, bCamLocked
    /// - camDistance, camParentRotation
    /// - ApplyFullscreenNext, CamBlurInOut
    /// - igCamBtns* (in-game camera buttons)
    ///
    /// Original camera constants:
    /// CAM_Y_DEFAULT = 40, CAM_Y_MIN = 20, CAM_Y_MAX = 70
    /// CAM_DIST_DEFAULT = 19, CAM_DIST_MIN = 15, CAM_DIST_MAX = 45
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private new Camera camera;
        [SerializeField] private Transform cameraParentMainMenu;  // was camParentObjMainMenuTrans
        [SerializeField] private Transform cameraParentInGame;    // was camParentObjInGameTrans
        [SerializeField] private Transform cameraParentTop;       // was camParentObjTopTrans
        [SerializeField] private Transform cameraParentCustomA;   // was camParentObjCustmzATrans
        [SerializeField] private Transform cameraParentCustomB;   // was camParentObjCustmzBTrans

        [Header("Camera Constants (from original)")]
        private const float CAM_Y_DEFAULT = 40f;
        private const float CAM_Y_MIN = 20f;
        private const float CAM_Y_MAX = 70f;
        private const float CAM_DIST_DEFAULT = 19f;
        private const float CAM_DIST_MIN = 15f;
        private const float CAM_DIST_MAX = 45f;

        [Header("State")]
        [SerializeField] private CamMode cameraMode = CamMode.ThreeD;
        [SerializeField] private CamMode cameraPrevMode = CamMode.ThreeD;
        [SerializeField] private bool canRotate = true;
        [SerializeField] private bool isEasing = false;
        [SerializeField] private bool isLocked = false;
        [SerializeField] private float camDistance = CAM_DIST_DEFAULT;
        [SerializeField] private Quaternion camParentRotation;
        [SerializeField] private float camParentRotValueY = 0f;
        [SerializeField] private float camParentRotVelY = 0f;
        [SerializeField] private Vector3 camParentPosVel;
        [SerializeField] private Vector3 camLocalPosVel;
        [SerializeField] private Vector3 camLocalRotVel;
        [SerializeField] private float camBobAnimVal = 0f;

        [Header("Input (from MainScript)")]
        [SerializeField] private Vector2 inputValues;
        [SerializeField] private Vector2 inputToRotValue;
        [SerializeField] private Vector2 inputToRotTarget;
        [SerializeField] private Vector2 inputToRotVel;

        [Header("Sensitivity")]
        [SerializeField] private float rotateSensitivity = 0.5f;
        [SerializeField] private float zoomSensitivity = 2f;
        [SerializeField] private float smoothTime = 0.15f;

        private void Start()
        {
            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
                camera = Camera.main;
            }
            camParentRotation = cameraTransform.parent != null
                ? cameraTransform.parent.rotation
                : Quaternion.identity;
        }

        private void Update()
        {
            if (gameManager == null || gameManager.IsPaused)
                return;

            if (isLocked) return;

            // Handle camera input based on mode
            if (cameraMode == CamMode.ThreeD)
            {
                Handle3DRotation();
                HandleZoom();
            }
            else if (cameraMode == CamMode.TwoD)
            {
                // In 2D mode, no rotation, only fixed top-down view
            }

            // Apply smoothing
            ApplySmoothing();
        }

        /// <summary>
        /// Handle 3D camera rotation (drag to orbit).
        /// </summary>
        private void Handle3DRotation()
        {
            if (!canRotate) return;

            bool dragging = false;
            Vector2 delta = Vector2.zero;

            // Mouse drag
            if (Input.GetMouseButton(0) && Input.touchCount == 0)
            {
                // Only rotate if not clicking on a piece (input controller handles clicks)
                // For simplicity, rotate only with right mouse button or two-finger touch
                if (Input.GetMouseButton(1))
                {
                    dragging = true;
                    delta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
                }
            }

            // Two-finger touch
            if (Input.touchCount == 2)
            {
                Touch t1 = Input.GetTouch(0);
                Touch t2 = Input.GetTouch(1);
                if (t1.phase == TouchPhase.Moved || t2.phase == TouchPhase.Moved)
                {
                    dragging = true;
                    delta = (t1.deltaPosition + t2.deltaPosition) * 0.5f;
                }
            }

            if (dragging)
            {
                inputToRotTarget.x -= delta.y * rotateSensitivity;
                inputToRotTarget.y += delta.x * rotateSensitivity;
                inputToRotTarget.x = Mathf.Clamp(inputToRotTarget.x, -CAM_Y_MAX, -CAM_Y_MIN);
            }
        }

        /// <summary>
        /// Handle camera zoom (scroll wheel or pinch).
        /// </summary>
        private void HandleZoom()
        {
            float zoomDelta = Input.mouseScrollDelta.y * zoomSensitivity;

            if (Input.touchCount == 2)
            {
                Touch t1 = Input.GetTouch(0);
                Touch t2 = Input.GetTouch(1);
                if (t1.phase == TouchPhase.Moved || t2.phase == TouchPhase.Moved)
                {
                    float prevDist = ((t1.position - t1.deltaPosition) - (t2.position - t2.deltaPosition)).magnitude;
                    float currDist = (t1.position - t2.position).magnitude;
                    zoomDelta = (currDist - prevDist) * 0.05f * zoomSensitivity;
                }
            }

            camDistance = Mathf.Clamp(camDistance - zoomDelta, CAM_DIST_MIN, CAM_DIST_MAX);
        }

        /// <summary>
        /// Apply smoothing to camera movement.
        /// </summary>
        private void ApplySmoothing()
        {
            // Smooth rotation
            inputToRotValue = Vector2.SmoothDamp(
                inputToRotValue, inputToRotTarget, ref inputToRotVel, smoothTime);

            // Apply to camera parent
            if (cameraTransform != null && cameraTransform.parent != null)
            {
                cameraTransform.parent.rotation = Quaternion.Euler(
                    inputToRotValue.x, inputToRotValue.y, 0);
            }

            // Smooth zoom
            if (cameraTransform != null)
            {
                Vector3 targetLocalPos = new Vector3(0, 0, -camDistance);
                cameraTransform.localPosition = Vector3.SmoothDamp(
                    cameraTransform.localPosition, targetLocalPos, ref camLocalPosVel, smoothTime);
            }
        }

        /// <summary>
        /// Toggle between 2D and 3D camera modes.
        /// Original: igCam2D3DBtnText was the button label.
        /// </summary>
        public void Toggle2D3D()
        {
            cameraPrevMode = cameraMode;
            cameraMode = cameraMode == CamMode.ThreeD ? CamMode.TwoD : CamMode.ThreeD;

            if (cameraMode == CamMode.TwoD)
            {
                // Move to top-down view
                inputToRotTarget = new Vector2(-90, 0);  // Look straight down
                camDistance = CAM_DIST_DEFAULT;
            }
            else
            {
                // Return to 3D angle
                inputToRotTarget = new Vector2(-CAM_Y_DEFAULT, 0);
            }
        }

        /// <summary>
        /// Lock/unlock camera rotation.
        /// </summary>
        public void ToggleLock()
        {
            isLocked = !isLocked;
        }

        /// <summary>
        /// Switch camera parent for different screens (main menu, in-game, etc.).
        /// </summary>
        public void SetCameraParent(GamePanel screen)
        {
            Transform newParent = screen switch
            {
                GamePanel.MainMenu => cameraParentMainMenu,
                GamePanel.InGame => cameraParentInGame,
                GamePanel.Customize => cameraParentCustomA,
                _ => cameraParentInGame
            };

            if (newParent != null && cameraTransform != null)
            {
                cameraTransform.SetParent(newParent);
                cameraTransform.localPosition = Vector3.zero;
                cameraTransform.localRotation = Quaternion.identity;
            }
        }

        /// <summary>
        /// Smoothly ease camera to a target position (used for screen transitions).
        /// Original: bCamIsEasing flag.
        /// </summary>
        public void EaseToPosition(Vector3 targetPos, Quaternion targetRot, float duration = 0.5f)
        {
            StartCoroutine(EaseCoroutine(targetPos, targetRot, duration));
        }

        private System.Collections.IEnumerator EaseCoroutine(Vector3 targetPos, Quaternion targetRot, float duration)
        {
            isEasing = true;
            Vector3 startPos = cameraTransform.localPosition;
            Quaternion startRot = cameraTransform.localRotation;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float s = Mathf.SmoothStep(0, 1, t / duration);
                cameraTransform.localPosition = Vector3.Lerp(startPos, targetPos, s);
                cameraTransform.localRotation = Quaternion.Slerp(startRot, targetRot, s);
                yield return null;
            }
            isEasing = false;
        }

        public CamMode CameraMode => cameraMode;
        public bool IsLocked => isLocked;
    }
}
