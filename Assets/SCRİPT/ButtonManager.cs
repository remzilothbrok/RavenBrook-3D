using UnityEngine;
using UnityEngine.UI;

public class ButtonManager : MonoBehaviour
{
    public GameObject enterCarButton;
    public GameObject exitCarButton;

    void Start()
    {
        enterCarButton.SetActive(false);
        exitCarButton.SetActive(false);
    }

    public void ShowEnterButton(bool show)
    {
        enterCarButton.SetActive(show);
    }

    public void ShowExitButton(bool show)
    {
        exitCarButton.SetActive(show);
    }
}
