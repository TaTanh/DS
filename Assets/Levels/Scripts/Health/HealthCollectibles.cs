using UnityEngine;

public class HealthCollectible : MonoBehaviour
{
    [SerializeField] private float healthValue;
    [SerializeField] private AudioClip pickupSound;

    private string uniqueId;

    private void Start()
    {
        // Tạo một ID duy nhất dựa trên tên scene, tên object và vị trí của vật phẩm
        uniqueId = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + "_" + gameObject.name + "_" + transform.position.ToString();
        
        if (Health.IsCollectibleCollected(uniqueId))
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            SoundManager.instance.PlaySound(pickupSound);
            collision.GetComponent<Health>().AddHealth(healthValue);
            Health.MarkCollectibleCollected(uniqueId);

            // Track collectible pickup for end-game stats
            if (GameStatsManager.Instance != null)
                GameStatsManager.Instance.RegisterCollectible();

            gameObject.SetActive(false);
        }
    }
}