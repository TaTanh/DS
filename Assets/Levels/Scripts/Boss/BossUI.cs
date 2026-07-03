using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Thanh máu boss trên màn hình.
/// Gắn vào root GameObject của Canvas boss HP bar.
/// </summary>
public class BossUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Slider      hpSlider;
    [SerializeField] private Slider      easeSlider;    // thanh chạy chậm phía sau
    [SerializeField] private Image       hpFill;
    [SerializeField] private TMPro.TMP_Text bossNameText;
    [SerializeField] private TMPro.TMP_Text hpNumberText;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Phase markers (Image đặt tại % trên slider)")]
    [SerializeField] private RectTransform phase2Marker;  // 65%
    [SerializeField] private RectTransform phase3Marker;  // 30%

    [Header("HP Colors")]
    [SerializeField] private Color colorFull = new Color(0.20f, 0.85f, 0.30f);
    [SerializeField] private Color colorMid  = new Color(0.95f, 0.75f, 0.10f);
    [SerializeField] private Color colorLow  = new Color(0.90f, 0.20f, 0.15f);

    [Header("Settings")]
    [SerializeField] private float easeSpeed = 3f;
    [SerializeField] private float fadeSpeed = 2f;

    private float maxHP;

    // ─────────────────────────────────────────────────────
    private void Awake()
    {
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
    }

    private void Update()
    {
        // Ease slider chạy chậm hơn thanh chính — hiệu ứng "máu lag"
        if (easeSlider == null) return;
        if (Mathf.Abs(easeSlider.value - hpSlider.value) > 0.5f)
            easeSlider.value = Mathf.Lerp(easeSlider.value, hpSlider.value,
                                           easeSpeed * Time.deltaTime);
    }

    // ── Public API ───────────────────────────────────────

    public void Initialize(float max, string bossName)
    {
        maxHP = max;

        hpSlider.maxValue   = max;
        hpSlider.value      = max;
        if (easeSlider != null)
        {
            easeSlider.maxValue = max;
            easeSlider.value    = max;
        }

        if (bossNameText) bossNameText.text = bossName;
        RefreshText(max);
        RefreshColor(1f);
        PlacePhaseMarkers();

        StopAllCoroutines();
        StartCoroutine(FadeIn());
    }

    public void SetHP(float hp)
    {
        hp = Mathf.Clamp(hp, 0f, maxHP);
        hpSlider.value = hp;
        RefreshText(hp);
        RefreshColor(hp / maxHP);
    }

    public void Hide()
    {
        StopAllCoroutines();
        StartCoroutine(FadeOut());
    }

    public void FlashPhaseTransition()
    {
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    // ── Internal ─────────────────────────────────────────

    private void RefreshText(float hp)
    {
        if (hpNumberText)
            hpNumberText.text = $"{Mathf.CeilToInt(hp)} / {Mathf.CeilToInt(maxHP)}";
    }

    private void RefreshColor(float ratio)
    {
        if (hpFill == null) return;
        hpFill.color = ratio > 0.5f
            ? Color.Lerp(colorMid, colorFull, (ratio - 0.5f) * 2f)
            : Color.Lerp(colorLow, colorMid,   ratio         * 2f);
    }

    private void PlacePhaseMarkers()
    {
        PlaceMarker(phase2Marker, 0.65f);
        PlaceMarker(phase3Marker, 0.30f);
    }

    private void PlaceMarker(RectTransform marker, float ratio)
    {
        if (marker == null || hpSlider == null) return;
        float w = hpSlider.GetComponent<RectTransform>().rect.width;
        marker.anchoredPosition = new Vector2(
            w * ratio - w * 0.5f,
            marker.anchoredPosition.y);
    }

    private IEnumerator FadeIn()
    {
        while (canvasGroup.alpha < 1f)
        {
            canvasGroup.alpha += fadeSpeed * Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = 1f;
    }

    private IEnumerator FadeOut()
    {
        while (canvasGroup.alpha > 0f)
        {
            canvasGroup.alpha -= fadeSpeed * Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }

    private IEnumerator FlashRoutine()
    {
        for (int i = 0; i < 4; i++)
        {
            canvasGroup.alpha = 0.2f;
            yield return new WaitForSeconds(0.1f);
            canvasGroup.alpha = 1f;
            yield return new WaitForSeconds(0.1f);
        }
    }
}