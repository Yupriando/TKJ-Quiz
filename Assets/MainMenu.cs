using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void ExitButton() {
        Application.Quit();
        Debug.Log("Game closed");
    }
    public void Level1() {
        SceneManager.LoadScene("Kuis");
    }

    public void Level2() {
        SceneManager.LoadScene("kuis2");
    }

    public void Level3() {
        SceneManager.LoadScene("kuis3");
    }

    public void Level4() {
        SceneManager.LoadScene("kuis4");
    }

    public void Back() {
        SceneManager.LoadScene("LevelSelection");
    }

    public void Main() {
        SceneManager.LoadScene("MainMenu");
    }

    public void Select() {
        SceneManager.LoadScene("LevelSelection");
    }
}
