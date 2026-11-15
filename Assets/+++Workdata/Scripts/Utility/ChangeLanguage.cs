using UnityEngine;

public class ChangeLanguage : MonoBehaviour
{
    private DialogueController dialogueController;
    
    public void Awake()
    {
        dialogueController = GetComponent<DialogueController>();
        
        dialogueController.SetLanguage(PlayerPrefs.GetInt("language"));
    }
}
