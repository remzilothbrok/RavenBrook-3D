using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    public float CurrentTime { get; private set; } = 6f; // 0 - 24 saat formatýnda baþlat (sabah 6)
    public int CurrentHour => Mathf.FloorToInt(CurrentTime); // Saat hesaplama
    public float dayDurationInSeconds = 300f; // 1 oyun günü = 5 dakika (300 saniye)

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void Update()
    {
        // Zamaný güncelle (0-24 arasýnda dönecek þekilde)
        CurrentTime += (24f / dayDurationInSeconds) * Time.deltaTime;
        if (CurrentTime >= 24f)
        {
            CurrentTime = 0f; // Yeni güne geç
        }
    }
}
