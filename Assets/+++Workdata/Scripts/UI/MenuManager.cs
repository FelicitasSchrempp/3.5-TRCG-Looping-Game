using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public SkyboxChanger skyboxChanger;
    public PlayerInput playerInput;
    public PlayerController playerController;
    
    public GameObject winMenuContainer;
    public GameObject DEWinMenuContainer;
    
    private GameObject _currentMenu;
    private void Awake()
    {
        _currentMenu = winMenuContainer;
    }
    
    public void OpenWinMenu()
    {
        if (skyboxChanger.inTransition) return;
        
        skyboxChanger.SetTime(true);
        skyboxChanger.inWinMenu = true;
        playerInput.enabled = false;
        playerController.StopGravity();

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
