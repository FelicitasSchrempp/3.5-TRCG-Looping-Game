using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SetNewLanguage : MonoBehaviour
{
    public int languageIndex;

    private void Awake()
    {
        PlayerPrefs.SetInt("language", 0);
    }
    
    public void SetNewLanguageIndex()
    {
        PlayerPrefs.SetInt("language", languageIndex);
    }
    
}
