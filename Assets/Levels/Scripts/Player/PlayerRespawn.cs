using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    [SerializeField] private AudioClip checkpoint;
    [SerializeField] private AudioClip respawnSound;
    private Transform currentCheckpoint;
    private Health playerHealth;
    private UIManager uiManager;

    private void Awake()
    {
        playerHealth = GetComponent<Health>();
        uiManager = FindObjectOfType<UIManager>();
    }

    private void Start()
    {
        // BUG/FEATURE: Kiểm tra xem có yêu cầu load game từ Save không
        if (PlayerPrefs.GetInt("ShouldLoadSave", 0) == 1)
        {
            float x = PlayerPrefs.GetFloat("SavedCheckpointX", 0f);
            float y = PlayerPrefs.GetFloat("SavedCheckpointY", 0f);
            float z = PlayerPrefs.GetFloat("SavedCheckpointZ", 0f);
            Vector3 savedPos = new Vector3(x, y, z);

            // Teleport player tới vị trí checkpoint đã lưu
            transform.position = savedPos;

            // Tìm checkpoint object trong scene để gán làm active checkpoint hiện tại
            GameObject[] checkpoints = GameObject.FindGameObjectsWithTag("Checkpoint");
            Transform closestCheckpoint = null;
            float minDistance = float.MaxValue;

            foreach (var cp in checkpoints)
            {
                float dist = Vector3.Distance(cp.transform.position, savedPos);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    closestCheckpoint = cp.transform;
                }
            }

            if (closestCheckpoint != null && minDistance < 1.5f)
            {
                currentCheckpoint = closestCheckpoint;

                // Đồng bộ camera tới phòng chứa checkpoint này
                var camCtrl = Camera.main.GetComponent<CameraController>();
                if (camCtrl != null)
                {
                    camCtrl.MoveToNewRoom(closestCheckpoint.parent);
                    // Dịch chuyển camera tức thời (không slide) khi mới load scene
                    Camera.main.transform.position = new Vector3(
                        closestCheckpoint.parent.position.x,
                        closestCheckpoint.parent.position.y,
                        Camera.main.transform.position.z
                    );
                }

                // Trực tiếp kích hoạt trạng thái "appear" (đã active) của checkpoint
                var anim = closestCheckpoint.GetComponent<Animator>();
                if (anim != null)
                {
                    anim.Play("idle"); // Animator checkpoint có state idle/active mặc định
                }
                
                var col = closestCheckpoint.GetComponent<Collider2D>();
                if (col != null)
                {
                    col.enabled = false; // Tắt collider để tránh player kích hoạt lại
                }
            }

            // Tiêu thụ flag
            PlayerPrefs.SetInt("ShouldLoadSave", 0);
            PlayerPrefs.Save();
            Debug.Log("[SaveSystem] Loaded checkpoint at position: " + savedPos);
        }
    }

    public void CheckRespawn()
    {
        if (!playerHealth.CanRespawn)
        {
            uiManager.GameOver();
            return;
        }

        if (currentCheckpoint == null)
        {
            uiManager.GameOver();
            return;
        }

        playerHealth.Respawn();
        transform.position = currentCheckpoint.position;

        Camera.main.GetComponent<CameraController>().MoveToNewRoom(currentCheckpoint.parent);

        if (respawnSound != null)
            SoundManager.instance.PlaySound(respawnSound);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Checkpoint")
        {
            currentCheckpoint = collision.transform;
            SoundManager.instance.PlaySound(checkpoint);
            collision.GetComponent<Collider2D>().enabled = false;
            collision.GetComponent<Animator>().SetTrigger("appear");

            // Tự động lưu game khi chạm checkpoint
            SaveGame();
        }
    }

    private void SaveGame()
    {
        PlayerPrefs.SetInt("SaveExists", 1);
        PlayerPrefs.SetInt("SavedSceneIndex", UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        PlayerPrefs.SetFloat("SavedCheckpointX", currentCheckpoint.position.x);
        PlayerPrefs.SetFloat("SavedCheckpointY", currentCheckpoint.position.y);
        PlayerPrefs.SetFloat("SavedCheckpointZ", currentCheckpoint.position.z);
        
        if (playerHealth != null)
        {
            PlayerPrefs.SetFloat("SavedMaxHealth", playerHealth.maxHealth);
        }
        
        PlayerPrefs.Save();
        Debug.Log("[SaveSystem] Game saved successfully! SceneIndex=" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}