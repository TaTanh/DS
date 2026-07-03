using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Scream Meter HUD — thanh ngang hiển thị mức độ charge mic khi nhảy.
/// Ẩn hoàn toàn khi không charge, hiện ra và nhấp nhô theo tiếng hét thực tế khi Space được nhấn.
///
/// Auto-find: playerMovement và microphoneCharger tự tìm qua FindFirstObjectByType nếu null.
/// UI refs cần wire trong Inspector hoặc tạo qua code (xem ScreamMeterBuilder.cs).
/// </summary>
public class ScreamMeterUI : MonoBehaviour
{
    // ── Inspector refs ─────────────────────────────────────────────────────────
    [Header("Player References (auto-found if null)")]
    [SerializeField] private PlayerMovement    playerMovement;
    [SerializeField] private MicrophoneCharger microphoneCharger;

    [Header("UI References")]
    [Tooltip("Image: Type=Filled, Method=Horizontal, Origin=Left")]
    [SerializeField] private Image fillImage;

    [Tooltip("RectTransform của toàn bộ thanh (dùng để shake)")]
    [SerializeField] private RectTransform barContainer;

    [Tooltip("RectTransform của box MIC bên trái (dùng để pulse)")]
    [SerializeField] private RectTransform micIcon;

    [Tooltip("CanvasGroup trên root để fade in/out")]
    [SerializeField] private CanvasGroup canvasGroup;

    [Tooltip("Text hiển thị % charge tích luỹ (tuỳ chọn, có thể null)")]
    [SerializeField] private Text percentLabel;

    // ── Tuning ─────────────────────────────────────────────────────────────────
    [Header("Animation")]
    [SerializeField] private float warningThreshold = 0.8f;
    [SerializeField] private float shakeIntensity   = 5f;
    [SerializeField] private float shakeFrequency   = 20f;
    [SerializeField] private float fadeSpeed        = 10f;
    [SerializeField] private float iconPulseScale   = 0.12f;
    [SerializeField] private float iconPulseSpeed   = 6f;

    [Header("Microphone Normalization")]
    [Tooltip("Ngưỡng RMS tối đa tương ứng với 100% chiều dài thanh")]
    [SerializeField] private float maxLoudnessScale = 0.25f;

    // ── Runtime ────────────────────────────────────────────────────────────────
    private Vector2 barOrigin;
    private float   time;
    private float   visualLoudness;

    // Gradient được hard-code từ code — không phụ thuộc Inspector
    private static readonly Color ColEmpty   = new Color(0.20f, 0.75f, 0.25f, 1f); // green
    private static readonly Color ColMid     = new Color(1.00f, 0.82f, 0.05f, 1f); // yellow
    private static readonly Color ColHigh    = new Color(1.00f, 0.40f, 0.00f, 1f); // orange
    private static readonly Color ColFull    = new Color(0.95f, 0.10f, 0.10f, 1f); // red

    // ──────────────────────────────────────────────────────────────────────────

    private void Awake()
    {
        // Cache bar origin for shake reset
        if (barContainer != null)
            barOrigin = barContainer.anchoredPosition;

        // Start hidden
        if (canvasGroup != null)
            canvasGroup.alpha = 0f;

        // Đảm bảo Image hoạt động ở chế độ Filled mượt mà bằng cách gán sprite trắng được tạo runtime
        if (fillImage != null)
        {
            Texture2D whiteTex = new Texture2D(2, 2);
            for (int y = 0; y < whiteTex.height; y++)
            {
                for (int x = 0; x < whiteTex.width; x++)
                {
                    whiteTex.SetPixel(x, y, Color.white);
                }
            }
            whiteTex.Apply();
            Sprite whiteSprite = Sprite.Create(whiteTex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f));

            fillImage.sprite = whiteSprite;
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
            fillImage.fillAmount = 0f;
        }

        FindPlayerRefs();
    }

    private void Start()
    {
        FindPlayerRefs();
    }

    private void FindPlayerRefs()
    {
        if (playerMovement == null)
            playerMovement = FindFirstObjectByType<PlayerMovement>();

        if (microphoneCharger == null && playerMovement != null)
            microphoneCharger = playerMovement.GetComponent<MicrophoneCharger>();

        if (microphoneCharger == null)
            microphoneCharger = FindFirstObjectByType<MicrophoneCharger>();

        if (microphoneCharger == null)
            Debug.LogWarning("[ScreamMeterUI] Không tìm thấy MicrophoneCharger! " +
                             "Gắn script vào cùng GameObject với PlayerMovement.");
    }

    private void Update()
    {
        if (playerMovement == null) { FindPlayerRefs(); return; }

        // ── Trạng thái charge ────────────────────────────────────────────────
        bool isCharging = playerMovement.IsCharging();

        // ── Tính toán độ to mic hiện tại (Realtime Loudness) ─────────────────
        float currentLoudness = 0f;
        float chargeAccumulated = 0f;

        if (microphoneCharger != null)
        {
            currentLoudness = microphoneCharger.CurrentLoudness;
            chargeAccumulated = microphoneCharger.ChargeLevel; // Lực tích luỹ thực tế
        }
        else
        {
            chargeAccumulated = playerMovement.GetChargeLevel();
        }

        // Chuẩn hoá âm lượng thực tế để thanh co giãn nhịp nhàng (Realtime level meter)
        // Nếu im lặng dưới ngưỡng -> thanh về 0. Nếu to -> tăng lên theo dải.
        float loudnessThreshold = microphoneCharger != null ? 0.02f : 0.05f;
        float targetVisual = 0f;
        
        if (isCharging && currentLoudness > loudnessThreshold)
        {
            targetVisual = Mathf.Clamp01((currentLoudness - loudnessThreshold) / (maxLoudnessScale - loudnessThreshold));
        }

        // Làm mượt chuyển động của thanh để tránh giật cục do tín hiệu mic biến đổi nhanh
        visualLoudness = Mathf.Lerp(visualLoudness, targetVisual, Time.deltaTime * 15f);

        // ── Luôn giữ hiển thị 100% (Visible Always) ─────────────────────────
        if (canvasGroup != null)
        {
            canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, 1f, fadeSpeed * Time.deltaTime);
        }

        // ── Fill & màu gradient nhấp nhô theo tiếng hét thời gian thực ─────────
        if (fillImage != null)
        {
            fillImage.fillAmount = visualLoudness;
            fillImage.color      = EvaluateGradient(visualLoudness);
        }

        // ── Nhãn phần trăm hiển thị lực tích luỹ thực tế (0% - 100%) ───────────
        if (percentLabel != null)
        {
            percentLabel.text = Mathf.RoundToInt(chargeAccumulated * 100f) + "%";
        }

        // ── Shake khi lực tích luỹ > warningThreshold (Cảnh báo rung lắc) ──────
        time += Time.deltaTime;
        bool warning = isCharging && chargeAccumulated >= warningThreshold;

        if (barContainer != null)
        {
            if (warning)
            {
                float t      = (chargeAccumulated - warningThreshold) / Mathf.Max(0.001f, 1f - warningThreshold);
                float shakeX = Mathf.Sin(time * shakeFrequency * Mathf.PI * 2f) * shakeIntensity * t;
                float shakeY = Mathf.Cos(time * shakeFrequency * 1.3f  * Mathf.PI * 2f) * shakeIntensity * 0.4f * t;
                barContainer.anchoredPosition = barOrigin + new Vector2(shakeX, shakeY);
            }
            else
            {
                barContainer.anchoredPosition = Vector2.Lerp(
                    barContainer.anchoredPosition, barOrigin, Time.deltaTime * 20f);
            }
        }

        // ── Icon pulse khi trong vùng cảnh báo ─────────────────────────────────
        if (micIcon != null)
        {
            float pulse = warning
                ? 1f + Mathf.Abs(Mathf.Sin(time * iconPulseSpeed * Mathf.PI)) * iconPulseScale
                : 1f;
            micIcon.localScale = Vector3.one * pulse;
        }
    }

    // ── Gradient hard-coded: green → yellow → orange → red ───────────────────
    private static Color EvaluateGradient(float t)
    {
        t = Mathf.Clamp01(t);
        if (t < 0.4f)
            return Color.Lerp(ColEmpty, ColMid,  t / 0.4f);
        if (t < 0.7f)
            return Color.Lerp(ColMid,  ColHigh, (t - 0.4f) / 0.3f);
        return Color.Lerp(ColHigh, ColFull, (t - 0.7f) / 0.3f);
    }
}
