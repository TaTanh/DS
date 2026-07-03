using UnityEngine;

public class Door : MonoBehaviour
{
    // ─── Direction Enum ───────────────────────────────────────────────────────
    // Declare explicitly which direction this door transitions toward.
    // Left/Right: horizontal room slides (Level 1–3 behaviour, unchanged).
    // Up/Down   : vertical room slides for Jump King-style climbing & falling.
    public enum DoorDirection { Left, Right, Up, Down }

    [Header("Door Settings")]
    [Tooltip("Which direction does crossing this door move the camera?\n" +
             "Up   → player jumped into the room above  (nextRoom)\n" +
             "Down → player fell into the room below    (nextRoom)\n" +
             "Left / Right → existing horizontal logic")]
    [SerializeField] private DoorDirection direction = DoorDirection.Right;

    [Header("Room References")]
    [SerializeField] private Transform previousRoom;
    [SerializeField] private Transform nextRoom;
    [SerializeField] private CameraController cam;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        if (cam == null) return; // End-of-level doors have cam = null and shouldn't trigger camera slide

        switch (direction)
        {
            // ── Horizontal (original behaviour — do NOT change) ───────────────
            case DoorDirection.Right:
                // Player crosses door moving rightward → go to nextRoom
                if (collision.transform.position.x < transform.position.x)
                    cam.MoveToNewRoom(nextRoom);
                else
                    cam.MoveToNewRoom(previousRoom);
                break;

            case DoorDirection.Left:
                // Player crosses door moving leftward → go to nextRoom
                if (collision.transform.position.x > transform.position.x)
                    cam.MoveToNewRoom(nextRoom);
                else
                    cam.MoveToNewRoom(previousRoom);
                break;

            // ── Vertical (new — supports Jump King climbing & falling) ─────────
            case DoorDirection.Up:
                // Door at the TOP of a room.
                // Player position BELOW the door  → they just jumped UP  → nextRoom (room above)
                // Player position ABOVE the door  → they fell back down  → previousRoom (room below)
                if (collision.transform.position.y < transform.position.y)
                    cam.MoveToNewRoom(nextRoom);
                else
                    cam.MoveToNewRoom(previousRoom);
                break;

            case DoorDirection.Down:
                // Door at the BOTTOM of a room.
                // Player position ABOVE the door  → they are falling DOWN → nextRoom (room below)
                // Player position BELOW the door  → they jumped back up   → previousRoom (room above)
                if (collision.transform.position.y > transform.position.y)
                    cam.MoveToNewRoom(nextRoom);
                else
                    cam.MoveToNewRoom(previousRoom);
                break;
        }
    }
}