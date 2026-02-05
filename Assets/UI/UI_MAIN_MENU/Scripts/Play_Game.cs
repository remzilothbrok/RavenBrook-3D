using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Play_Game : MonoBehaviour
{
    public void Play_Game_Load()
    {
        SceneManager.LoadSceneAsync(2);
    }
    public void Quit_Game()
    {
        Application.Quit();
    }
}
