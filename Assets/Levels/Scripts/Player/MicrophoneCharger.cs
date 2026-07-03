using UnityEngine;

/// <summary>
/// Quản lý việc đọc mic và tính toán charge level từ âm lượng tiếng hét.
/// Đã được refactor sang dạng Bridge/Dummy để giữ tương thích với ScreamMeterUI.cs
/// mà không cần ghi âm mic thực tế.
/// </summary>
public class MicrophoneCharger : MonoBehaviour
{
    [Header("Mic Settings")]
    [Tooltip("Số giây ghi âm trong buffer (không cần đổi)")]
    [SerializeField] private int micBufferSeconds = 1;

    [Header("Charge Settings")]
    [Tooltip("Ngưỡng âm lượng tối thiểu để bắt đầu tính charge (0-1)")]
    [SerializeField] private float minLoudnessThreshold = 0.05f;

    [Tooltip("Tốc độ tăng charge khi hét (charge/giây)")]
    [SerializeField] private float chargeSpeed = 1.2f;

    [Tooltip("Tốc độ giảm charge khi không hét (charge/giây)")]
    [SerializeField] private float drainSpeed = 0.4f;

    [Tooltip("Charge tối đa (1 = 100%)")]
    [SerializeField] private float maxCharge = 1f;

    // ── Public state ──────────────────────────────────────────────
    /// <summary>Charge hiện tại, từ 0 đến maxCharge.</summary>
    public float ChargeLevel { get; private set; }

    /// <summary>Mic đang được mở hay không.</summary>
    public bool IsCharging { get; private set; }

    /// <summary>Loudness thô của mic frame hiện tại (0-1).</summary>
    public float CurrentLoudness { get; private set; }

    /// <summary>Tên microphone đang active.</summary>
    public string MicDevice => string.Empty; // Không sử dụng mic thực tế

    // ── Private ───────────────────────────────────────────────────
    private PlayerMovement playerMovement;

    // ─────────────────────────────────────────────────────────────

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }

    /// <summary>Stub method để giữ tương thích.</summary>
    public void StartCharging()
    {
        IsCharging = true;
        ChargeLevel = 0f;
    }

    /// <summary>Stub method để giữ tương thích.</summary>
    public float StopChargingAndGetLevel()
    {
        IsCharging = false;
        return ChargeLevel;
    }

    private void Update()
    {
        if (playerMovement == null) return;

        IsCharging = playerMovement.IsCharging();
        if (IsCharging)
        {
            ChargeLevel = playerMovement.GetChargeLevel();
            // Thiết lập CurrentLoudness sao cho targetVisual của ScreamMeterUI trùng khớp với ChargeLevel
            // targetVisual = Mathf.Clamp01((currentLoudness - loudnessThreshold) / (maxLoudnessScale - loudnessThreshold));
            // Với loudnessThreshold = 0.02f và maxLoudnessScale = 0.25f (xác định trong ScreamMeterUI.cs)
            float loudnessThreshold = 0.02f;
            float maxLoudnessScale = 0.25f;
            CurrentLoudness = ChargeLevel * (maxLoudnessScale - loudnessThreshold) + loudnessThreshold;
        }
        else
        {
            ChargeLevel = 0f;
            CurrentLoudness = 0f;
        }
    }
}