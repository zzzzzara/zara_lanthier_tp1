
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject menuPanel;
    public GameObject controlsPanel;
    public string mainMenuScene = "";
    public bool lockCursorInGame = true;

    bool paused;

    public bool IsPaused
    {
        get { return paused; }
    }

    void Start()
    {
        Resume();
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (!paused)
            {
                Pause();
            }
            else if (controlsPanel.activeSelf)
            {
                HideControls();
            }
            else
            {
                Resume();
            }
        }
    }

    void EnableAllButtons()
    {
        foreach (Transform child in menuPanel.transform)
        {
            child.gameObject.SetActive(true);
        }
    }

    public void Pause()
    {
        paused = true;
        pausePanel.SetActive(true);
        menuPanel.SetActive(true);
        EnableAllButtons();
        controlsPanel.SetActive(false);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        paused = false;
        pausePanel.SetActive(false);
        controlsPanel.SetActive(false);
        menuPanel.SetActive(true);
        Time.timeScale = 1f;

        if (lockCursorInGame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void ShowControls()
    {
        menuPanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    public void HideControls()
    {
        controlsPanel.SetActive(false);
        menuPanel.SetActive(true);
        EnableAllButtons();
    }

    public void Quit()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}
