using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Quản lý hiển thị thanh máu của Player.
/// Tự động thiết lập màu sắc (Đỏ cho máu hiện tại, Đen mờ cho nền) để tránh bị lỗi hiển thị thành cục trắng.
/// </summary>
public class Healthbar : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private Image totalhealthBar;
    [SerializeField] private Image currenthealthBar;
    [SerializeField] private UnityEngine.UI.Text heartText;

    private void Start()
    {
        // Thiết lập màu sắc chuyên nghiệp để tránh hiển thị "cục trắng" mặc định của Unity UI
        if (currenthealthBar != null)
            currenthealthBar.color = new Color(0.9f, 0.15f, 0.2f, 1f); // Màu đỏ hồng tươi
        if (totalhealthBar != null)
            totalhealthBar.color = new Color(0.12f, 0.12f, 0.15f, 0.75f); // Nền xám đen mờ

        UpdateHealthbar();
    }

    private void Update()
    {
        UpdateHealthbar();
    }

    private void UpdateHealthbar()
    {
        if (playerHealth == null) return;

        if (totalhealthBar != null)
            totalhealthBar.fillAmount = playerHealth.maxHealth / 10f;
            
        if (currenthealthBar != null)
            currenthealthBar.fillAmount = playerHealth.currentHealth / 10f;

        if (heartText != null)
        {
            heartText.text = "❤ x " + Mathf.CeilToInt(playerHealth.currentHealth);
        }
    }
}