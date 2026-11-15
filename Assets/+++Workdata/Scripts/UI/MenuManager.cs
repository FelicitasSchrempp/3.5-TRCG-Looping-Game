using System;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public static Action OnPause;
    
    public SkyboxChanger skyboxChanger;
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
        skyboxChanger.SetTime(false);
        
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
        
        skyboxChanger.SetTime(true);
        
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        playerInput.enabled = false;
        playerController.StopGravity();
    }
    
    public void OpenWinMenu()
    {
        if (skyboxChanger.inTransition) return;
        
        skyboxChanger.SetTime(true);
        skyboxChanger.inWinMenu = true;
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
