using UnityEngine;
using TMPro;
using System.Collections;

public class MessageTrigger : MonoBehaviour
{
    [Header("Message")]
    [TextArea]
    public string message = "🎤 HÉT HẾT MÌNH VÀO MIC!";
    public float showTime = 3f;
    public bool showOnlyOnce = true;

    [Header("UI")]
    public GameObject messagePanel;
    public TMP_Text messageText;

    private bool hasShown = false;
    private Coroutine hideCoroutine;

    private void Start()
    {
        if (messagePanel != null)
            messagePanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (showOnlyOnce && hasShown) return;

        ShowMessage();
        hasShown = true;
    }

    private void ShowMessage()
    {
        if (messagePanel == null || messageText == null) return;

        messageText.text = message;
        messagePanel.SetActive(true);

        if (hideCoroutine != null)
            StopCoroutine(hideCoroutine);

        hideCoroutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(showTime);

        if (messagePanel != null)
            messagePanel.SetActive(false);
    }
}