using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JemCountUI : MonoBehaviour,IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] GameObject imageOBJ;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] PlayerJemUI playerJemUI;
    public void OnPointerEnter(PointerEventData eventData)
    {
        text.text = playerJemUI.JemCount.ToString(); ;
        imageOBJ.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        imageOBJ.SetActive(false);
    }
}
