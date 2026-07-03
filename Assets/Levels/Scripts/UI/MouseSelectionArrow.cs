using UnityEngine;

public class MouseSelectionArrow : MonoBehaviour
{
    [SerializeField] private RectTransform arrow;
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;

    private void Awake()
    {
        // Ẩn mũi tên lúc mới bật menu
        if (arrow != null)
            arrow.gameObject.SetActive(false);
    }

    // Hàm gọi khi chuột lướt vào nút
    public void SetTarget(RectTransform target)
    {
        if (arrow != null)
        {
            arrow.gameObject.SetActive(true);
            // Cập nhật vị trí Y của mũi tên theo vị trí Y của nút
            arrow.position = new Vector3(arrow.position.x, target.position.y, arrow.position.z);
        }

        // Phát âm thanh hover
        if (hoverSound != null && SoundManager.instance != null)
            SoundManager.instance.PlaySound(hoverSound);
    }

    // Hàm gọi khi chuột đi ra khỏi nút
    public void HideArrow()
    {
        if (arrow != null)
            arrow.gameObject.SetActive(false);
    }

    // Hàm gọi khi click
    public void PlayClickSound()
    {
        if (clickSound != null && SoundManager.instance != null)
            SoundManager.instance.PlaySound(clickSound);
    }
}
