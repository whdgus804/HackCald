using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class SkillButtonUI : MonoBehaviour
{
    [SerializeField] GameObject imageObj;

    [SerializeField] TextMeshProUGUI textMeshProUGUI;

    public void OnSkillButton(string text)
    {
        if(imageObj == null)
        {
            Debug.LogWarning("UI가 지정되지 않았습니다");
            return;
        }
        imageObj.SetActive(true);
        textMeshProUGUI.text = text;
        
    }
    public void ExitSkillButton()
    {
        if (imageObj == null)
        {
            Debug.LogWarning("UI가 지정되지 않았습니다");
            return;
        }
        imageObj.SetActive(false);
    }
}
