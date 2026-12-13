using System;
using UnityEngine;
using UnityEngine.Serialization;

public class MenuManager : MonoBehaviour
{
    public static Action OnPause;
    
    [FormerlySerializedAs("skyboxChanger")] public TimeManager timeManager;
    public PlayerInput playerInput;
    public PlayerController playerController;
    
    public GameObject winMenuContainer;
    public GameObject DEWinMenuContainer;
    
    public GameObject exitMenuContainer;
    public GameObject DEExitMenuContainer;
    
    private GameObject _currentMenu;

    private bool _inWin = false;
    private void Awake()
    {
        _currentMenu = winMenuContainer;
    }

    private void OnEnable()
    {
        OnPause += OpenExitMenu;
    }

    private void OnDisable()
    {
        OnPause -= OpenExitMenu;
    }

    public void Resume()
    {
        _currentMenu.SetActive(false);
        timeManager.SetTime(false);
        
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        playerInput.enabled = true;
        playerController.ResumeGravity();
    }
    
    public void OpenExitMenu()
    {
        if (_inWin) return;
        
        _currentMenu.SetActive(false);
        
        if (PlayerPrefs.GetInt("language") == 0)
        {
            _currentMenu = exitMenuContainer;
        }
        else
        {
            _currentMenu = DEExitMenuContainer;
        }
        
        _currentMenu.SetActive(true);
        
        timeManager.SetTime(true);
        
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        playerInput.enabled = false;
        playerController.StopGravity();
    }
    
    public void OpenWinMenu()
    {
        if (timeManager.inTransition) return;
        
        timeManager.SetTime(true);
        timeManager.inWinMenu = true;
        playerInput.enabled = false;
        playerController.StopGravity();
        
        _currentMenu.SetActive(false);
        exitMenuContainer.SetActive(false);
        DEExitMenuContainer.SetActive(false);

        if (PlayerPrefs.GetInt("language") == 0)
        {
            winMenuContainer.SetActive(true);
        }
        else
        {
            DEWinMenuContainer.SetActive(true);
        }
        
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        _inWin = true;
           
        _currentMenu = winMenuContainer;
    }
    
    public void QuitGame()
    {
        Application.Quit();
    }

    public void OpenLink(string link)
    {
        Application.OpenURL(link);
    }
}
