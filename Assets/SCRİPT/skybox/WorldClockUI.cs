using UnityEngine;
using TMPro;
using DayNightSystem;

public class WorldClockUI : MonoBehaviour
{
    public TextMeshProUGUI clockText; // UI'deki saat yazýsý

    private void Start()
    {
        InvokeRepeating(nameof(UpdateClock), 0f, 1f); // Her saniye güncelle
    }

    private void UpdateClock()
    {
        if (TimeManager.Instance == null) return;

        int hour = TimeManager.Instance.CurrentHour;
        int minutes = Mathf.FloorToInt((TimeManager.Instance.CurrentTime * 60) % 60); // Dakika hesapla

        clockText.text = $"{hour:D2}:{minutes:D2}"; // 24 saat formatýnda göster
    }
}
