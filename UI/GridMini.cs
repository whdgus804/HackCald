using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GridMini : MonoBehaviour
{
    [SerializeField] Image playerIcon;
    [SerializeField] Image cladIcon;
    TrunManager trunManager;
    private void Awake()
    {
        trunManager = GameManager.Instance.TrunManager;
    }
    private void OnEnable()
    {
        playerIcon.transform.localPosition =
            new Vector2(trunManager.playerCore.gridPos.x * 100, trunManager.playerCore.gridPos.y * 100);
        cladIcon.transform.localPosition =
            new Vector2(trunManager.cladCore.gridPos.x*100,trunManager.cladCore.gridPos.y*100);
        switch (trunManager.cladCore.direction)
        {
            case DirectionManager.Direction.Front:
                cladIcon.transform.rotation = Quaternion.Euler(Vector3.zero);
                break;
            case DirectionManager.Direction.Right:

                cladIcon.transform.rotation = Quaternion.Euler(new Vector3(0,0,-90));
                break;
            case DirectionManager.Direction.Back:
                cladIcon.transform.rotation = Quaternion.Euler(new Vector3(0,0,180));
                break;
            case DirectionManager.Direction.Left:
                cladIcon.transform.rotation = Quaternion.Euler(new Vector3(0,0,90));
                break;
        }

    }
}
