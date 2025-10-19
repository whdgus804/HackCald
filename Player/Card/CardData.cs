
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "New PlayerCardData", menuName = "Custom/Player Card")]
public class CardData : ScriptableObject
{
    /// <summary>
    /// 카드 고유 번호
    /// </summary>
    public int cardID = -1;
    /// <summary>
    /// 카드 이미지
    /// </summary>
    public Sprite cardSPrite;
    /// <summary>
    /// 카드 데미지
    /// </summary>
    public int damage;
    /// <summary>
    /// 카드 사용mp
    /// </summary>
    public int mP = 0;

    public enum CardType
    {
        Attack, //공격
        Magic,  //마법
        Assistance, //지원
        React   //대응
    }
    /// <summary>
    /// 카드의 타입
    /// </summary>
    public CardType cardType;
    /// <summary>
    /// 공격 범위
    /// </summary>
    public List<Vector2Int> attackRange;
}
