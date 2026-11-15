using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public SkyboxChanger skyboxChanger;
    public PlayerInput playerInput;
    
    public GameObject winMenuContainer;
    
    private GameObject _currentMenu;
    
    private void Awake()
    {
        _currentMenu = winMenuContainer;
    }
    
    public void OpenWinMenu()
    {
        skyboxChanger.SetTime(true);
        skyboxChanger.inWinMenu = true;
        playerInput.enabled = false;
        winMenuContainer.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
           
        _currentMenu = winMenuContainer;
    }
    
    public void QuitGame()
    {
        Application.Quit();
    }
}
