using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ActionSequenceUI : MonoBehaviour
{
    public Button enableButton;
    public List<Image> cladActions;
    [SerializeField] GameObject uiObj;
    [SerializeField] List<RectTransform> playerIconPos;
    [SerializeField] RectTransform playerIcon;
    [SerializeField] Sprite openSprite;
    [SerializeField] Sprite closeSprite;
    TrunManager trunManager;
    Image buttonImage;
    CladCore cladCore;
    private void Awake()
    {
        cladCore =FindAnyObjectByType<CladCore>();
        buttonImage = enableButton.gameObject.GetComponent<Image>();
        trunManager = GameManager.Instance.TrunManager;
    }
    private void Start()
    {
        uiObj.SetActive(false);
    }
    public void EnableButton()
    {
        if (!uiObj.activeSelf)
        {
            buttonImage.sprite= closeSprite;
            OpenACUI();
        }
        else
        {
            buttonImage.sprite= openSprite;
            uiObj.SetActive(false);
        }
    }
    void OpenACUI()
    {
        if(trunManager.playerTrun > 0)
        {
            playerIcon.position = playerIconPos[trunManager.playerTrun].position;
        }
        else
        {
            playerIcon.position = Vector3.zero;
        }

        
        uiObj.SetActive(true);
    }
    
}
