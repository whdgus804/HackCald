using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SkillButton : MonoBehaviour,IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] SkillButtonUI SkillButtonUI;
    [SerializeField] string skillInfo;
    PlayerSkill playerSkill;
    public PlayerSkill.SkillCostType skillCostType;
    public PlayerSkill.SkillEfferct skillEfferct;
    private void Awake()
    {
        playerSkill =GameManager.Instance.TrunManager.playerCore.GetComponent<PlayerSkill>();
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        SkillButtonUI.OnSkillButton(skillInfo);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SkillButtonUI.ExitSkillButton();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        playerSkill.OnPlayerSkill(skillCostType, skillEfferct);
    }
}
