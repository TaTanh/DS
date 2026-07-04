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
        // Tự động tìm checkpoint đầu tiên làm checkpoint mặc định nếu chưa có
        if (currentCheckpoint == null)
        {
            GameObject[] checkpoints = GameObject.FindGameObjectsWithTag("Checkpoint");
            if (checkpoints.Length > 0)
            {
                Transform closest = checkpoints[0].transform;
                float minDist = Vector3.Distance(transform.position, closest.position);
                for (int i = 1; i < checkpoints.Length; i++)
                {
                    float dist = Vector3.Distance(transform.position, checkpoints[i].transform.position);
                    if (dist < minDist)
                    {
                        minDist = dist;
                        closest = checkpoints[i].transform;
                    }
                }
                currentCheckpoint = closest;
                Debug.Log("[PlayerRespawn] Automatically assigned default checkpoint: " + currentCheckpoint.name);
            }
        }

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
                if (camCtrl != null && closestCheckpoint.parent != null)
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

            // Chơi âm thanh respawn nếu có
            if (respawnSound != null && SoundManager.instance != null)
                SoundManager.instance.PlaySound(respawnSound);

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
            // Tải lại Level 1 (start of the game) làm safety fallback
            UnityEngine.SceneManagement.SceneManager.LoadScene("Level 1");
            return;
        }

        // Lưu thông tin vị trí checkpoint và đặt flag để teleport khi reload scene
        PlayerPrefs.SetInt("ShouldLoadSave", 1);
        PlayerPrefs.SetFloat("SavedCheckpointX", currentCheckpoint.position.x);
        PlayerPrefs.SetFloat("SavedCheckpointY", currentCheckpoint.position.y);
        PlayerPrefs.SetFloat("SavedCheckpointZ", currentCheckpoint.position.z);
        PlayerPrefs.Save();

        // Tải lại scene hiện tại để tự động reset mọi bẫy và quái vật về trạng thái ban đầu
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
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