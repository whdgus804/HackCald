using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FieldUI : MonoBehaviour
{
    /// <summary>
    /// 그리드들을 관리하는 스크립트
    /// </summary>
    [SerializeField] GridManager gridManager;
    [SerializeField] PlayerJemUI jemUI;
    /// <summary>
    /// 정보를 표시할 ui
    /// </summary>
    [SerializeField] GameObject gridInfo;
    /// <summary>
    /// 슬롯 이미지 
    /// </summary>
    [SerializeField] Image slotImage;
    /// <summary>
    /// 그리드의 좌표값을 적을 텍스트
    /// </summary>
    [SerializeField] TextMeshProUGUI xpos;
    /// <summary>
    /// 그리드의 좌표값을 적을 텍스트
    /// </summary>
    [SerializeField] TextMeshProUGUI ypos;
    /// <summary>
    /// 해당 타일의 잼의 수량을 적을 텍스트
    /// </summary>
    [SerializeField] TextMeshProUGUI jemCount;

    [SerializeField] Sprite slotSprite;
    [SerializeField] Sprite cladSprite;
    [SerializeField] Sprite lunaSprite;

    CheckGridTile checkGridTile;

    private void OnEnable()
    {
        checkGridTile = GameManager.Instance.CheckGridTile;
        gridInfo.SetActive(false);
    }
    /// <summary>
    /// 그리드의 정보를 보여주는 함수
    /// </summary>
    /// <param name="enable"></param>
    /// <param name="gridPos"></param>
    public void ShowGridUI(bool enable,Vector2Int? gridPos)
    {
        if(gridManager == null)
        {
            Debug.LogWarning("그리드 매니저가 지정되지 않았습니다");
            return;
        }
        if(jemUI == null)
        {
            Debug.LogError("플레이어의 점수를 보여주는  ui가 지정되지 않았습니다");
            return;
        }
        
        if(enable && jemUI.gameObject.activeSelf)
        {
            jemUI.gameObject.SetActive(false);
        }
        //ui비/활성
        gridInfo.SetActive(enable);
        //만약 타일을 벗어났으면 ui끄기
        if (!enable)
        {

            jemUI.gameObject.SetActive(true);
            return;
        }
        //vector2int값에 값이 있으면
        if (gridPos.HasValue)
        {
            //변수 저장
            Vector2Int vector2Int = gridPos.Value;
            //텍스트 변경하기
            xpos.text = vector2Int.x.ToString();
            ypos.text = vector2Int.y.ToString();
            jemCount.text=gridManager.CheckGridJem(vector2Int).ToString();
            if(!checkGridTile.CheckOnPlayer(vector2Int) && !checkGridTile.CheckOnClad(vector2Int))
            {
                slotImage.sprite = slotSprite;
            }
            else
            {
                if (checkGridTile.CheckOnClad(vector2Int))
                {
                    slotImage.sprite= cladSprite;
                }else
                {
                    //플레이어 타입에 따른 스프라이트 
                    slotImage.sprite = lunaSprite;
                    //무슨 플레이어인지 확인
                }
            }
        }
        //만약 해당 슬롯에 플레이어 혹은 클래드가 있으면 slotImage에 해당 플레이어 아이콘/ 클래드 아이콘 넣기
    }
}
