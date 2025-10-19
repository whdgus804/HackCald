using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SelectTrun : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public int index = -1;
    [SerializeField] GameObject images;
    [SerializeField] RectTransform playerIcon;
    [SerializeField] DraftManager draftManager;
    

    public void OnPointerEnter(PointerEventData eventData)
    {
        images.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        images.SetActive(false);
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        playerIcon.transform.position = transform.position;
        if (!draftManager.onPlayerTrun)
        {
            draftManager.onPlayerTrun = true;
        }
        draftManager. SlotIndx=index;
    }
}
