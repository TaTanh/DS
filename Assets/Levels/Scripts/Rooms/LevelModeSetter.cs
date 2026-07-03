using UnityEngine;

public class LevelModeSetter : MonoBehaviour
{
    [SerializeField] private bool isBossLevel;
    [SerializeField] private CameraController.CameraMode cameraMode = CameraController.CameraMode.RoomBased;
    [SerializeField] private float fixedDeathY = 15f;

    private void Start()
    {
        Health playerHealth = FindFirstObjectByType<Health>();

        if (playerHealth != null)
            playerHealth.SetBossLevel(isBossLevel);

        CameraController cam = FindFirstObjectByType<CameraController>();
        if (cam != null)
        {
            cam.SetCameraMode(cameraMode);
        }

        HighJumpDeath hjd = FindFirstObjectByType<HighJumpDeath>();
        if (hjd != null)
        {
            hjd.SetFixedDeathY(fixedDeathY);
        }
    }
}