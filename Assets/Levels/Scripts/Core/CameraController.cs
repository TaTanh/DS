using UnityEngine;

public class CameraController : MonoBehaviour
{
    public enum CameraMode { RoomBased, VerticalFollow, WaypointFollow }

    [Header("Camera Mode")]
    [SerializeField] private CameraMode mode = CameraMode.RoomBased;

    //Room camera
    [SerializeField] private float speed;
    private float currentPosX;
    private float currentPosY;           // Target Y position
    private Vector3 velocity = Vector3.zero;

    private float yOffset = 0f;          // Y offset relative to the room transform to keep camera height correct

    //Follow player
    [SerializeField] private Transform player;
    [SerializeField] private float aheadDistance;
    [SerializeField] private float cameraSpeed;
    private float lookAhead;

    [Header("Vertical Follow Settings")]
    [SerializeField] private Vector2 minBounds;
    [SerializeField] private Vector2 maxBounds;
    [SerializeField] private float smoothTime = 0.8f;
    private Vector2 currentVelocity;

    [Header("Vertical Follow Smoothness & Deadzone")]
    [SerializeField] private float verticalDeadzone = 1.5f;
    [SerializeField] private float maxSpeed = 15f;
    private float cameraReferenceY;

    [Header("Vertical Follow Waypoints")]
    [SerializeField] private Vector2[] verticalFollowWaypoints = new Vector2[]
    {
        new Vector2(-10.0f, -4.0f),
        new Vector2(0.0f, 1.0f),
        new Vector2(8.0f, 5.0f),
        new Vector2(-3.0f, 9.0f),
        new Vector2(-8.0f, 11.0f),
        new Vector2(4.0f, 14.0f),
        new Vector2(6.0f, 18.0f),
        new Vector2(12.0f, 21.0f),
        new Vector2(15.0f, 24.0f),
        new Vector2(8.6f, 26.0f)
    };

    private void Start()
    {
        // Initialise targets to wherever the camera already is so it doesn't
        // drift on scene load before any Door is triggered.
        currentPosX = transform.position.x;
        currentPosY = transform.position.y;

        // Auto-find player if not assigned
        if (player == null)
        {
            GameObject playerGO = GameObject.FindWithTag("Player");
            if (playerGO != null)
                player = playerGO.transform;
        }

        // Calculate Y offset based on the closest Room in the scene
        Room[] rooms = FindObjectsByType<Room>(FindObjectsSortMode.None);
        if (rooms.Length > 0)
        {
            Room startingRoom = null;
            float minDistance = float.MaxValue;
            foreach (Room room in rooms)
            {
                float dist = Vector2.Distance(room.transform.position, transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    startingRoom = room;
                }
            }
            if (startingRoom != null)
            {
                yOffset = transform.position.y - startingRoom.transform.position.y;
            }
        }

        if (player != null)
        {
            cameraReferenceY = player.position.y;
        }
        else
        {
            cameraReferenceY = transform.position.y;
        }
    }

    private void Update()
    {
        if (mode == CameraMode.WaypointFollow)
        {
            if (player != null)
            {
                float playerY = player.position.y;

                // Teleport/Respawn Guard: large jumps snap referenceY instantly
                if (Mathf.Abs(playerY - cameraReferenceY) > 12f)
                {
                    cameraReferenceY = playerY;
                }
                else
                {
                    // Detect grounding
                    bool isPlayerGrounded = false;
                    PlayerMovement pm = player.GetComponent<PlayerMovement>();
                    if (pm != null)
                    {
                        isPlayerGrounded = pm.IsGrounded;
                    }
                    else
                    {
                        // Fallback proxy
                        var rb = player.GetComponent<Rigidbody2D>();
                        if (rb != null)
                        {
                            isPlayerGrounded = Mathf.Abs(rb.linearVelocity.y) < 0.05f;
                        }
                    }

                    if (isPlayerGrounded)
                    {
                        // Only update if difference exceeds deadzone
                        if (Mathf.Abs(playerY - cameraReferenceY) > verticalDeadzone)
                        {
                            cameraReferenceY = playerY;
                        }
                    }
                    else
                    {
                        // Airborne/Falling scroll: slide referenceY to prevent player going off-screen
                        if (playerY < cameraReferenceY - verticalDeadzone)
                        {
                            cameraReferenceY = playerY + verticalDeadzone;
                        }
                        else if (playerY > cameraReferenceY + 5f)
                        {
                            cameraReferenceY = playerY - 5f;
                        }
                    }
                }

                Vector2 pathPos = EvaluatePathPosition(cameraReferenceY);
                float targetX = Mathf.Clamp(pathPos.x, minBounds.x, maxBounds.x);
                float targetY = Mathf.Clamp(pathPos.y, minBounds.y, maxBounds.y);

                float newX = Mathf.SmoothDamp(transform.position.x, targetX, ref currentVelocity.x, smoothTime, maxSpeed);
                float newY = Mathf.SmoothDamp(transform.position.y, targetY, ref currentVelocity.y, smoothTime, maxSpeed);

                transform.position = new Vector3(newX, newY, transform.position.z);
            }
        }
        else if (mode == CameraMode.VerticalFollow)
        {
            if (player != null)
            {
                float targetX = Mathf.Clamp(player.position.x, minBounds.x, maxBounds.x);
                float targetY = Mathf.Clamp(player.position.y, minBounds.y, maxBounds.y);

                float newX = Mathf.SmoothDamp(transform.position.x, targetX, ref currentVelocity.x, smoothTime, maxSpeed);
                float newY = Mathf.SmoothDamp(transform.position.y, targetY, ref currentVelocity.y, smoothTime, maxSpeed);

                transform.position = new Vector3(newX, newY, transform.position.z);
            }
        }
        else
        {
            // Room camera — snap to target position instantly
            transform.position = new Vector3(currentPosX, currentPosY, transform.position.z);
        }
    }

    public Vector2 EvaluatePathPosition(float playerY)
    {
        if (verticalFollowWaypoints == null || verticalFollowWaypoints.Length == 0)
        {
            return player != null ? (Vector2)player.position : Vector2.zero;
        }

        int n = verticalFollowWaypoints.Length;
        float minY = verticalFollowWaypoints[0].y;
        float maxY = verticalFollowWaypoints[n - 1].y;

        if (playerY <= minY)
        {
            return verticalFollowWaypoints[0];
        }
        if (playerY >= maxY)
        {
            return verticalFollowWaypoints[n - 1];
        }

        for (int i = 0; i < n - 1; i++)
        {
            Vector2 wpA = verticalFollowWaypoints[i];
            Vector2 wpB = verticalFollowWaypoints[i + 1];

            if (playerY >= wpA.y && playerY <= wpB.y)
            {
                float denom = wpB.y - wpA.y;
                float t = denom > 0.0001f ? (playerY - wpA.y) / denom : 0f;
                float targetX = Mathf.Lerp(wpA.x, wpB.x, t);
                float targetY = playerY;
                return new Vector2(targetX, targetY);
            }
        }

        return verticalFollowWaypoints[0];
    }

    private void OnDrawGizmos()
    {
        if (verticalFollowWaypoints == null || verticalFollowWaypoints.Length == 0) return;

        Gizmos.color = Color.cyan;
        for (int i = 0; i < verticalFollowWaypoints.Length; i++)
        {
            Vector3 pos = new Vector3(verticalFollowWaypoints[i].x, verticalFollowWaypoints[i].y, 0);
            Gizmos.DrawSphere(pos, 0.3f);

#if UNITY_EDITOR
            UnityEditor.Handles.Label(pos + Vector3.up * 0.4f, i.ToString());
#endif

            if (i < verticalFollowWaypoints.Length - 1)
            {
                Vector3 nextPos = new Vector3(verticalFollowWaypoints[i + 1].x, verticalFollowWaypoints[i + 1].y, 0);
                Gizmos.DrawLine(pos, nextPos);
            }
        }
    }

    /// <summary>
    /// Slide the camera to center on a new room transform.
    /// Supports both horizontal (Left/Right) and vertical (Up/Down) transitions.
    /// </summary>
    public void MoveToNewRoom(Transform _newRoom)
    {
        if (_newRoom == null) return;
        currentPosX = _newRoom.position.x;
        currentPosY = _newRoom.position.y + yOffset;
    }

    public void SetCameraMode(CameraMode newMode)
    {
        mode = newMode;
    }
}