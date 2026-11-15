using TMPro;
using UnityEngine;

public class SetText : MonoBehaviour
{
   public TMP_Text deutschText;
   public TMP_Text englishText;

   public void SetDeutsch()
   {
       englishText.enabled = false;
       deutschText.enabled = true;
   }

   public void SetEnglish()
   {
       englishText.enabled = true;
       deutschText.enabled = false;
   }
}
