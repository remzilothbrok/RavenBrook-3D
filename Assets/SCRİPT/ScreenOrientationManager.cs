using UnityEngine;

public class ScreenOrientationManager : MonoBehaviour
{
    private static ScreenOrientationManager instance;

    void Awake()
    {
        // Eðer baþka bir örnek varsa bu objeyi yok et
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Bu objeyi kaydet ve sahneler arasýnda yok etme
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // Ekran yönünü Landscape Left olarak sabitle
        Screen.orientation = ScreenOrientation.LandscapeLeft;
    }
}
